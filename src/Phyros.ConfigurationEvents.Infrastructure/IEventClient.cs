using Phyros.FeatureToggles.Models;
using Phyros.OrganizationalUnits;

namespace Phyros.ConfigurationEvents.Infrastructure;
public interface IDomainEventPublisher
{
	Task PublishConfigurationChangedEvent(string key, OrganizationalUnit organizationalUnit);
	Task PublishConfigurationDeletedEvent(string key, OrganizationalUnit organizationalUnit);
	Task PublishFeatureToggleChangedEvent(FeatureToggle featureToggle);
	Task PublishFeatureToggleDeletedEvent(OrganizationalUnit organizationalUnit, string featureName);
}
