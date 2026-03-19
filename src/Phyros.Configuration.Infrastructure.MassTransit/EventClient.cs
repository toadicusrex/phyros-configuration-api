using Phyros.FeatureToggles.Models;
using Phyros.OrganizationalUnits;
using MassTransit;
using Phyros.DomainEventModels.ConfigurationEvents.Configuration;
using Phyros.DomainEventModels.ConfigurationEvents.FeatureToggle;

namespace Phyros.ConfigurationEvents.Infrastructure.MassTransit;

public class DomainEventPublisher : IDomainEventPublisher
{
	private readonly IBusControl _busControl;

	public DomainEventPublisher(IBusControl busControl)
	{
		_busControl = busControl;
	}
	public Task PublishConfigurationChangedEvent(string key, OrganizationalUnit organizationalUnit)
	{
		return _busControl.Publish(new ConfigurationSettingChanged()
		{
			Key = key, OrganizationalUnit = organizationalUnit
		});
	}
	public Task PublishConfigurationDeletedEvent(string key, OrganizationalUnit organizationalUnit)
	{
		return _busControl.Publish(new ConfigurationSettingDeleted()
		{
			Key = key, OrganizationalUnit = organizationalUnit
		});
	}

	public Task PublishFeatureToggleChangedEvent(FeatureToggle toggle)
	{
		return _busControl.Publish(new FeatureToggleChanged()
		{
			OrganizationalUnit = toggle.OrganizationalUnit,
			Name = toggle.FeatureName,
			Enabled = ((SimpleFeatureToggleValueRule)toggle.ValueRule).Enabled,
			Locked = toggle.Locked
		});
	}

	public Task PublishFeatureToggleDeletedEvent(OrganizationalUnit organizationalUnit, string featureName)
	{
		return _busControl.Publish(new FeatureToggleDeleted()
		{
			OrganizationalUnit = organizationalUnit,
			Name = featureName
		});
	}

}
