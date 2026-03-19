using Phyros.Configuration.Infrastructure.Mssql.DataContext;
using Phyros.Configuration.Models.ConfigurationSettings;
using Phyros.ConfigurationSettings.Infrastructure;
using Phyros.OrganizationalUnits;
using AutoMapper;
using Microsoft.EntityFrameworkCore;

namespace Phyros.Configuration.Infrastructure.Mssql;

public class DefaultConfigurationSettingRepository : IConfigurationSettingRepository, IConfigurationSettingKeyRepository
{
	private readonly IDbContextFactory<ConfigurationDbContext> _dbContextFactory;
	private readonly IMapper _mapper;

	public DefaultConfigurationSettingRepository(IDbContextFactory<ConfigurationDbContext> dbContextFactory,
																							IMapper mapper)
	{
		_dbContextFactory = dbContextFactory;
		_mapper = mapper;
	}

	public async Task Write(ConfigurationSetting configurationSetting)
	{
		await using var context = await _dbContextFactory.CreateDbContextAsync();

		var entry = await context
			.ConfigurationSettings
			.FirstOrDefaultAsync(x => x.OrganizationalUnit == configurationSetting.OrganizationalUnit.ToString() && 
													 x.Key == configurationSetting.Key);

		if (entry is null)
		{
			var data = _mapper.Map<ConfigurationSettingDataModel>(configurationSetting);
			await context.AddAsync(data);
		}
		else
		{
			entry.Value = configurationSetting.Value;
			entry.ValueType = configurationSetting.ValueType;
			entry.Locked = configurationSetting.Locked;
		}

		await context.SaveChangesAsync();
	}

	public async Task<ConfigurationSetting?> Read(OrganizationalUnit organizationalUnit, string key)
	{
		var fullyQualifiedOrganizationalUnitNodes = organizationalUnit.GetFullyQualifiedNodes().ToList();

		await using var context = await _dbContextFactory.CreateDbContextAsync();
		var data = await context.ConfigurationSettings
			.Where(x => x.Key == key && fullyQualifiedOrganizationalUnitNodes.Contains(x.OrganizationalUnit))
			.AsNoTracking()
			.OrderByDescending(x => x.OrganizationalUnit.Length).ToListAsync();
		if (data.Any(x => x.Locked))
		{
			return _mapper.Map<ConfigurationSetting>(data.LastOrDefault(x => x.Locked));
		}
		return _mapper.Map<ConfigurationSetting>(data.FirstOrDefault());
	}

	public async Task<bool> Remove(OrganizationalUnit organizationalUnit, string key)
	{
		await using var context = await _dbContextFactory.CreateDbContextAsync();
		var data = await context.ConfigurationSettings
			.SingleOrDefaultAsync(x => x.Key == key && x.OrganizationalUnit == organizationalUnit.ToString());
		if (data == null) return false;
		context.Remove(data);
		await context.SaveChangesAsync();
		return true;
	}

	public async Task<bool> CheckForKeyExistence(string key)
	{
		await using var context = await _dbContextFactory.CreateDbContextAsync();
		return await context.ConfigurationSettings.AnyAsync(x => x.Key == key);
	}

	public async Task<IEnumerable<string>> GetAllKeys()
	{
		await using var context = await _dbContextFactory.CreateDbContextAsync();
		return await context.ConfigurationSettings.Select(x => x.Key)
																							.Distinct()
																							.ToListAsync();
	}
}
