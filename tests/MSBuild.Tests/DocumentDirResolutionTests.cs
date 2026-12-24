using Xunit;

namespace PxtlCa.XmlCommentMarkDownGenerator.MSBuild.Tests;

/// <summary>
/// Unit tests for the document-directory resolution logic that the
/// GenerateMarkdown task uses to turn the raw SourceDocumentDirPath /
/// TargetDocumentDirPath MSBuild properties into concrete directories.
/// </summary>
public class DocumentDirResolutionTests {
    [Fact]
    public void ResolveDocumentDir_EmptyUserValue_ReturnsDefault() {
        var projectDir = Path.Combine(Path.GetTempPath(), "proj");
        var defaultDir = Path.Combine(Path.GetTempPath(), "default");

        Assert.Equal(Path.GetFullPath(defaultDir), GenerateMarkdown.ResolveDocumentDir("", projectDir, defaultDir));
        Assert.Equal(Path.GetFullPath(defaultDir), GenerateMarkdown.ResolveDocumentDir(null, projectDir, defaultDir));
    }

    [Fact]
    public void ResolveDocumentDir_RootedUserValue_UsedAsIs() {
        var projectDir = Path.Combine(Path.GetTempPath(), "proj");
        var defaultDir = Path.Combine(Path.GetTempPath(), "default");
        var rooted = Path.Combine(Path.GetTempPath(), "user", "docs");

        Assert.Equal(Path.GetFullPath(rooted), GenerateMarkdown.ResolveDocumentDir(rooted, projectDir, defaultDir));
    }

    [Fact]
    public void ResolveDocumentDir_RelativeUserValue_ResolvesAgainstProjectDirectory() {
        var projectDir = Path.Combine(Path.GetTempPath(), "proj");
        var defaultDir = Path.Combine(Path.GetTempPath(), "default");

        Assert.Equal(
            Path.GetFullPath(Path.Combine(projectDir, "custom-docs")),
            GenerateMarkdown.ResolveDocumentDir("custom-docs", projectDir, defaultDir));
    }

    [Fact]
    public void GetDefaultTargetDocumentDir_SolutionDirSet_UsesSolutionDocs() {
        var projectDir = Path.Combine(Path.GetTempPath(), "proj");
        // MSBuild sets SolutionDir with a trailing slash when building from a solution.
        var solutionDir = Path.Combine(Path.GetTempPath(), "sol") + Path.DirectorySeparatorChar;

        Assert.Equal(
            Path.GetFullPath(Path.Combine(solutionDir, "docs")),
            GenerateMarkdown.GetDefaultTargetDocumentDir(projectDir, solutionDir));
    }

    [Fact]
    public void GetDefaultTargetDocumentDir_SolutionDirUnset_UsesProjectParentDocs() {
        var projectDir = Path.Combine(Path.GetTempPath(), "proj");
        var expected = Path.GetFullPath(Path.Combine(projectDir, "..", "docs"));

        Assert.Equal(expected, GenerateMarkdown.GetDefaultTargetDocumentDir(projectDir, null));
        Assert.Equal(expected, GenerateMarkdown.GetDefaultTargetDocumentDir(projectDir, ""));
        // MSBuild's sentinel for "not building from a solution".
        Assert.Equal(expected, GenerateMarkdown.GetDefaultTargetDocumentDir(projectDir, "*Undefined*"));
    }
}
