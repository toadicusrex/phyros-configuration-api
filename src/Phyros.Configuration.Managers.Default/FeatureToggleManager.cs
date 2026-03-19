using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Phyros.Configuration.Engines.FeatureToggles;
using Phyros.Configuration.Infrastructure;
using Phyros.Configuration.Infrastructure.Mssql.ClientDb.FeatureToggles;
using Phyros.ConfigurationEvents.Infrastructure;
using Phyros.FeatureToggles.Infrastructure;
using Phyros.FeatureToggles.Models;
using Phyros.OrganizationalUnits;
using Phyros.Tenancy.Infrastructure;
using MassTransit.Internals;
using static System.Runtime.InteropServices.JavaScript.JSType;
using String = System.String;

namespace Phyros.Configuration.Managers.Default;
public class FeatureToggleManager : IFeatureToggleManager
{
	private readonly IFeatureToggleRepository _repository;
	private readonly IFeatureToggleTreeFactory _treeFactory;
	private readonly IDomainEventPublisher _eventPublisher;
	private readonly IClientDatabaseFeatureToggleRepository _clientDatabaseFeatureToggleRepository;
	private readonly ITenancyRepository _tenancyRepository;

	public FeatureToggleManager(IFeatureToggleRepository repository, IFeatureToggleTreeFactory treeFactory, IDomainEventPublisher eventPublisher, IClientDatabaseFeatureToggleRepository clientDatabaseFeatureToggleRepository, ITenancyRepository tenancyRepository)
	{
		_repository = repository;
		_treeFactory = treeFactory;
		_eventPublisher = eventPublisher;
		_clientDatabaseFeatureToggleRepository = clientDatabaseFeatureToggleRepository;
		_tenancyRepository = tenancyRepository;
	}

	public async Task<bool> RemoveFeatureToggle(OrganizationalUnit organizationalUnit, string featureName)
	{
		var removed = await _repository.RemoveFeatureToggle(organizationalUnit, featureName);
		if (removed)
		{
			await _eventPublisher.PublishFeatureToggleDeletedEvent(organizationalUnit, featureName);
		}
		return removed;
	}

	public Task<FeatureToggle?> GetFeatureToggleValue(OrganizationalUnit organizationalUnit, string featureName)
	{
		return _repository.Read(organizationalUnit, featureName);
	}

	public async Task SetToggle(FeatureToggle changedToggle)
	{
		_repository.Write(changedToggle);
		await _eventPublisher.PublishFeatureToggleChangedEvent(changedToggle);
	}

	public Task<FeatureToggle?> GetValue(OrganizationalUnit organizationalUnit, string featureName)
	{
		return _repository.Read(organizationalUnit, featureName);
	}
	public Task<FeatureToggleTreeNode> GetTree(OrganizationalUnit organizationalUnit)
	{
		return _treeFactory.ConstructTree(organizationalUnit);
	}

	public async Task<IEnumerable<string>> MigrateClientFeatureToggles(string originalOrganizationalUnit, string targetOrganizationalUnit)
	{
		var results = new List<string>();
		var featureToggles = await _clientDatabaseFeatureToggleRepository.ReadAllFeatureToggles(originalOrganizationalUnit);
		foreach (var toggle in featureToggles)
		{
			var existingValue = await _repository.Read(originalOrganizationalUnit, toggle.FeatureName);
			if (existingValue is null || ((SimpleFeatureToggleValueRule)existingValue.ValueRule).Enabled != toggle.Enabled)
			{
				await _repository.Write(new FeatureToggle(toggle.FeatureName, targetOrganizationalUnit, new SimpleFeatureToggleValueRule(toggle.Enabled), false));
				results.Add($"Added {targetOrganizationalUnit}:{toggle.FeatureName} with value {toggle.Enabled}.");
			}
		}
		return results;
	}

	public async Task<IEnumerable<string>> MigrateAllClientFeatureToggles()
	{
		var results = new List<string>();
		var clients = await _tenancyRepository.GetTenantsByStatusAsync(true);
		foreach (var client in clients)
		{
			try
			{
				var featureToggles = await _clientDatabaseFeatureToggleRepository.ReadAllFeatureToggles(client.TenantName);
				foreach (var toggle in featureToggles)
				{

					var existingValue = await _repository.Read(client.TenantName, toggle.FeatureName);
					if (existingValue is null || ((SimpleFeatureToggleValueRule)existingValue.ValueRule).Enabled != toggle.Enabled)
					{
						_repository.Write(new FeatureToggle(toggle.FeatureName, client.TenantName, new SimpleFeatureToggleValueRule(toggle.Enabled), false));
						results.Add($"Added {client.TenantName}:{toggle.FeatureName} with value {toggle.Enabled}.");
					}
				}
			}
			catch (Exception ex)
			{
				results.Add($"Error retrieving client feature toggles for organizationalUnit '{client.TenantName}'. {ex.Message}");
			}
		}
		return results;
	}
}
