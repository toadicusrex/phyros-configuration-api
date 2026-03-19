using Phyros.Configuration.Api.ExceptionHandling;
using Phyros.Configuration.Api.MappingProfiles;
using Phyros.Configuration.Api.Swagger;
using Phyros.Configuration.ApplicationCore;
using Phyros.Configuration.Infrastructure.Mssql.DataContext;
using Phyros.Configuration.Infrastructure.Mssql.FeatureToggleDataStore.DataContext;
using AutoMapper;
using JsonSubTypes;
using Microsoft.EntityFrameworkCore;
using Microsoft.OpenApi.Models;
using Newtonsoft.Json;
using Newtonsoft.Json.Converters;
using SimpleInjector;
using SimpleInjector.Lifestyles;

var builder = WebApplication.CreateBuilder(args);
var logWriter = builder.Services.AddPhyrosLogger(builder.Configuration.GetSection("PhyrosLogging").Get<LoggingConfiguration>()!);

var container = new Container();
// Add services to the container.

builder.Services.AddControllers()
 .AddNewtonsoftJson(options =>
 {
	 options.SerializerSettings.NullValueHandling = NullValueHandling.Ignore;
	 options.SerializerSettings.Converters.Add(new StringEnumConverter());
 });

builder.Services.Configure<RouteOptions>(options =>
{
	options.LowercaseUrls = true;
});

// Learn more about configuring Swagger/OpenAPI at https://aka.ms/aspnetcore/swashbuckle
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddDateOnlyTimeOnlyStringConverters();
builder.Services.AddSwaggerGen(c =>
{
	var xmlFile = $"{System.Reflection.Assembly.GetExecutingAssembly().GetName().Name}.xml";
	var xmlPath = Path.Combine(AppContext.BaseDirectory, xmlFile);
	c.IncludeXmlComments(xmlPath);

	c.SwaggerDoc("v1",
						 new OpenApiInfo
						 {
							 Title = "Phyros.Configuration.Api",
							 Version = "v1"
						 }
					);
	c.UseAllOfToExtendReferenceSchemas();
	c.UseAllOfForInheritance();
	c.UseOneOfForPolymorphism();

	c.SchemaFilter<EnumSchemaFilter>();
});

builder.Services.AddExceptionHandler<GlobalExceptionHandler>();

builder.Services.AddSimpleInjector(container, options =>
{
	options
		 .AddAspNetCore()
		 .AddControllerActivation();
});

builder.Services.AddDbContextFactory<ConfigurationDbContext>(options => options.UseSqlServer(builder.Configuration.GetConnectionString("ConfigurationDatabase")));
builder.Services.AddDbContextFactory<FeatureToggleDataContext>(options => options.UseSqlServer(builder.Configuration.GetConnectionString("ConfigurationDatabase")));

builder.Services.StartServiceBusConfiguration(configuration => { }, builder.Configuration.GetConnectionString("ServiceBusConnectionString")!);

ApplicationComposition.Compose(builder.Configuration, container, (container) =>
{

}, new Profile[]
{
	new ConfigurationProfile(),
	new FeatureToggleProfile()
});

var app = builder.Build();


// Configure the HTTP request pipeline.
if (app.Environment.IsDevelopment())
{

}

app.Services.UseSimpleInjector(container);

app.UseExceptionHandler(opt => { }); // works in conjunction with GlobalExceptionHandler

app.UseSwagger();
app.UseSwaggerUI();

app.UseHttpsRedirection();

// host Blazor WebAssembly App
app.UseBlazorFrameworkFiles();
app.UseStaticFiles();
app.UseRouting();
app.MapFallbackToFile("index.html");

app.UseAuthorization();

app.MapControllers();

container.Verify();

await using (AsyncScopedLifestyle.BeginScope(container))
{
	try
	{
		logWriter.Information("Configuration Service starting.");

		if (builder.Environment.EnvironmentName != "FunctionalTests") // FunctionalTests use InMemory provider and cannot call Database.Migrate()
		{
			logWriter.Information("Updating configuration database tables.");
			var configurationDataContextFactory = container.GetInstance<IDbContextFactory<ConfigurationDbContext>>();
			configurationDataContextFactory.CreateDbContext().Database.Migrate();

			logWriter.Information("Updating feature toggle database tables.");
			var featureToggleDataContextFactory = container.GetInstance<IDbContextFactory<FeatureToggleDataContext>>();
			featureToggleDataContextFactory.CreateDbContext().Database.Migrate();
		}

		logWriter.Information("Configuration Service started.");

		app.Run();
	}
	catch (Exception ex)
	{
		logWriter.Log(LogEntry.Fatal("Failed to start the service.", ex));
	}
}

// allow test projects to use the Program class
namespace Phyros.Configuration.Api
{
	public partial class Program { }
}
