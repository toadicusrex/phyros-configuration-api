using Phyros.Configuration.Engines.Default.FeatureToggles;
using Phyros.FeatureToggles.Infrastructure;
using Phyros.FeatureToggles.Models;
using FluentAssertions;
using Moq;
using Xunit;

namespace Phyros.Configuration.Engines.Default.Tests.FeatureToggles;
public class FeatureToggleTreeFactoryTests
{
	[Fact]
	public async Task ConstructTree_should_build_the_tree()
	{
		//arrange
		var toggles = new List<FeatureToggle>()
		{
			new("Root", "", new SimpleFeatureToggleValueRule(true), true),
			new("Jupiter", "jupiter", new SimpleFeatureToggleValueRule(false), false),
			new("Great Spot","jupiter.greatspot", new SimpleFeatureToggleValueRule(true), true),
			new("Earth","earth", new SimpleFeatureToggleValueRule(true), true),
			new("UnitedStates","earth.unitedstates",new SimpleFeatureToggleValueRule(true), false),
			new("India","earth.india", new SimpleFeatureToggleValueRule(true), true),
			new("Philippines", "earth.philippines", new SimpleFeatureToggleValueRule(true), false),
			new("Utah", "earth.unitedstates.utah", new SimpleFeatureToggleValueRule(true), true),
			new("A Second Utah One", "earth.unitedstates.utah", new SimpleFeatureToggleValueRule(true), false)
		};
		var repositoryMock = new Mock<IFeatureToggleRepository>();
		repositoryMock.Setup(x => x.ReadAll("")).ReturnsAsync(toggles);

		// act
		var classUnderTest = new FeatureToggleTreeFactory(repositoryMock.Object);
		var tree = await classUnderTest.ConstructTree("");

		// assert
		
		tree.Toggles!["Root"].Should().NotBeNull();
		tree["jupiter"]!.Toggles!["Jupiter"].Should().NotBeNull();
		tree["jupiter"]!["greatspot"]!.Toggles!["Great Spot"].Should().NotBeNull();
		tree["earth"]!.Toggles!["Earth"].Should().NotBeNull();
		tree["earth"]!["unitedstates"]!.Toggles!["UnitedStates"].Should().NotBeNull();
		tree["earth"]!["india"]!.Toggles!["India"].Should().NotBeNull();
		tree["earth"]!["philippines"]!.Toggles!["Philippines"].Should().NotBeNull();
		tree["earth"]!["unitedstates"]!["utah"]!.Toggles!["Utah"].Should().NotBeNull();
		tree["earth"]!["unitedstates"]!["utah"]!.Toggles!["A Second Utah One"].Should().NotBeNull();
	}

	[Fact]
	public async Task ConstructTree_should_build_the_tree_pruned_to_a_specific_organizational_unit()
	{
		//arrange
		var toggles = new List<FeatureToggle>()
		{
			new("Root", "", new SimpleFeatureToggleValueRule(true), true),
			new("Earth","earth", new SimpleFeatureToggleValueRule(true), true),
			new("UnitedStates","earth.unitedstates",new SimpleFeatureToggleValueRule(true), false),
			new("India","earth.india", new SimpleFeatureToggleValueRule(true), true),
			new("Philippines", "earth.philippines", new SimpleFeatureToggleValueRule(true), false),
			new("Utah", "earth.unitedstates.utah", new SimpleFeatureToggleValueRule(true), true),
			new("A Second Utah One", "earth.unitedstates.utah", new SimpleFeatureToggleValueRule(true), false)
		};
		var repositoryMock = new Mock<IFeatureToggleRepository>();
		repositoryMock.Setup(x => x.ReadAll("earth")).ReturnsAsync(toggles);

		// act
		var classUnderTest = new FeatureToggleTreeFactory(repositoryMock.Object);
		var tree = await classUnderTest.ConstructTree("earth");

		// assert

		tree["earth"]!.Toggles!["Earth"].Should().NotBeNull();
		tree["earth"]!["unitedstates"]!.Toggles!["UnitedStates"].Should().NotBeNull();
		tree["earth"]!["india"]!.Toggles!["India"].Should().NotBeNull();
		tree["earth"]!["philippines"]!.Toggles!["Philippines"].Should().NotBeNull();
		tree["earth"]!["unitedstates"]!["utah"]!.Toggles!["Utah"].Should().NotBeNull();
		tree["earth"]!["unitedstates"]!["utah"]!.Toggles!["A Second Utah One"].Should().NotBeNull();
	}
}
