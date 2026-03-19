using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Phyros.Configuration.Infrastructure.Mssql.DataContext;
using Phyros.Configuration.Models.ConfigurationSettings;
using Phyros.ConfigurationSettings.Infrastructure;
using Phyros.OrganizationalUnits;
using AutoMapper;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Internal;
using Microsoft.EntityFrameworkCore.Metadata.Internal;
using Newtonsoft.Json;

namespace Phyros.Configuration.Infrastructure.Mssql;
public class ConfigurationSettingGroupRepository : IConfigurationSettingGroupRepository
{
	private readonly IDbContextFactory<ConfigurationDbContext> _dbContextFactory;
	private readonly IMapper _mapper;

	public ConfigurationSettingGroupRepository(IDbContextFactory<ConfigurationDbContext> dbContextFactory, IMapper mapper)
	{
		_dbContextFactory = dbContextFactory;
		_mapper = mapper;
	}
	public async Task<IEnumerable<string>> GetSettingGroup(string groupName)
	{
		await using var context = await _dbContextFactory.CreateDbContextAsync();
		var entry = await context
		.ConfigurationSettingsGroups
		.FirstOrDefaultAsync(x => x.GroupName == groupName);

		return entry is null ? Array.Empty<string>() : JsonConvert.DeserializeObject<IEnumerable<string>>(entry.KeysAsJson)!;
	}

	public async Task<bool> RemoveSettingGroup(string groupName)
	{
		await using var context = await _dbContextFactory.CreateDbContextAsync();
		var data = await context.ConfigurationSettingsGroups
			.SingleOrDefaultAsync(x => x.GroupName == groupName);
		if (data is null) return false;
		context.Remove(data);
		await context.SaveChangesAsync();
		return true;
	}

	public async Task SaveGroup(string groupName, List<string> keys)
	{
		await using var context = await _dbContextFactory.CreateDbContextAsync();

		var entry = await context
			.ConfigurationSettingsGroups
			.FirstOrDefaultAsync(x => x.GroupName == groupName);

		if (entry is null)
		{
			entry = new ConfigurationSettingGroupDataModel()
			{
				GroupName = groupName
			};
			context.Add(entry);
		}
		entry.KeysAsJson = JsonConvert.SerializeObject(keys);
		
		await context.SaveChangesAsync();
	}
}
