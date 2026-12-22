using System.Xml.Linq;

namespace PxtlCa.XmlCommentMarkDownGenerator.Testing.Lib;

/// <summary>
/// Reads the public-package version from its single source of truth
/// (Version.props at the repo root).
/// </summary>
public static class VersionProps {
    public static string ReadVersion(string repoRoot) {
        var path = Path.Combine(repoRoot, "Version.props");
        var version = XDocument.Load(path).Descendants().FirstOrDefault(e => e.Name.LocalName == "Version")?.Value;
        if (string.IsNullOrWhiteSpace(version)) {
            throw new FileNotFoundException($"Version not found in {path}");
        }
        return version;
    }
}
