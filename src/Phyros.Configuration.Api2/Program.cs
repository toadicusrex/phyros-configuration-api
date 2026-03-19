using Phyros.Configuration.Api.MappingProfiles;
using Phyros.Configuration.Engines;
using Phyros.Configuration.Engines.Default;
using Phyros.Configuration.Managers;
using Phyros.Configuration.Managers.Default;
using AutoMapper;
using FastEndpoints;
using FastEndpoints.Swagger;
using Microsoft.EntityFrameworkCore;

var builder = WebApplication.CreateBuilder(args);

var logWriter = builder.Services.AddPhyrosLogger(builder.Configuration.GetSection("PhyrosLogging").Get<LoggingConfiguration>()!);

builder.Services.AddFastEndpoints()
								.SwaggerDocument();

// Register EF Core
string configurationConnectionString = builder.Configuration.GetConnectionString("ConfigurationDatabase")!;

// Register AutoMapper
var config = new MapperConfiguration(cfg =>
{
	cfg.AddProfile<ConfigurationProfile>();
	cfg.AddProfile<FeatureToggleProfile>();
});

builder.Services.AddSingleton(config);
builder.Services.AddSingleton<AutoMapper.IMapper>(sp => config.CreateMapper());


var app = builder.Build();

app.UseHttpsRedirection();

app.UseFastEndpoints();
app.UseSwaggerGen();

app.Run();

// allow test projects to use the Program class
namespace Phyros.Configuration.Api
{
	public partial class Program { }
}
