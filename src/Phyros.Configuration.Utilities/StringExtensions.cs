using Semver;

namespace Phyros.Configuration.Utilities;

public static class StringExtensions
{
	public static Semver.SemVersion GetSemanticVersion(this string versionString)
	{
		return SemVersion.Parse(versionString, SemVersionStyles.Any);
	}
}