using System.Diagnostics;
using System.IO.Compression;
using System.Linq;
using System.Xml.Linq;
using PxtlCa.XmlCommentMarkDownGenerator.Testing.Lib;
using Xunit;

namespace PxtlCa.XmlCommentMarkDownGenerator.MSBuild.Tests;

/// <summary>
/// End-to-end tests of the NuGet package: pack the MSBuild project,
/// then build a consumer project that references the package and
/// verify the generated markdown lands in the consumer's docs folder.
/// </summary>
public class PackageIntegrationTests {
    static readonly string MsBuildProjectRelPath = "src/MSBuild/MSBuild.csproj";

    [Fact]
    public void NuGetPackage_GeneratesMarkdownForConsumerProject() {
        var repoRoot = FindRepoRoot();
        using var temp = new TempDirectory();
        var feedDir = Path.Combine(temp.Path, "feed");
        var nugetCache = Path.Combine(temp.Path, "nuget-cache");
        var consumerDir = Path.Combine(temp.Path, "consumer");
        var docsDir = Path.Combine(temp.Path, "docs");
        Directory.CreateDirectory(feedDir);
        Directory.CreateDirectory(nugetCache);
        Directory.CreateDirectory(consumerDir);

        var (packCode, packOutput) = RunDotnet(repoRoot, $"pack {MsBuildProjectRelPath} -c Release -o {feedDir}");
        Assert.True(packCode == 0, $"dotnet pack failed ({packCode}):\n{packOutput}");

        var nupkg = Directory.GetFiles(feedDir, "*.nupkg").Single();
        var version = VersionProps.ReadVersion(repoRoot);

        WriteConsumerProject(consumerDir, feedDir, version);

        var (buildCode, buildOutput) = RunDotnet(consumerDir, "build", new Dictionary<string, string> {
            ["NUGET_PACKAGES"] = nugetCache
        });
        Assert.True(buildCode == 0, $"consumer build failed ({buildCode}):\n{buildOutput}");

        var mdPath = Path.Combine(docsDir, "Consumer.md");
        Assert.True(File.Exists(mdPath), $"expected markdown at {mdPath}; build output:\n{buildOutput}");
        var md = File.ReadAllText(mdPath);
        Assert.Contains("# Consumer #", md);
        // The renderer strips the leading namespace when it matches the assembly name
        // (T:Consumer.Class1 -> Type Class1), so the heading is unqualified here.
        Assert.Contains("## Type Class1", md);
        Assert.Contains("A demo class.", md);
        Assert.Contains("|x: |The input.|", md);
        Assert.Contains("**Returns**: Always 42.", md);
    }

    [Fact]
    public void NuGetPackage_TargetDocumentDirPath_RootedUserValue_IsUsed() {
        var repoRoot = FindRepoRoot();
        using var temp = new TempDirectory();
        var feedDir = Path.Combine(temp.Path, "feed");
        var nugetCache = Path.Combine(temp.Path, "nuget-cache");
        var consumerDir = Path.Combine(temp.Path, "consumer");
        var userDocsDir = Path.Combine(temp.Path, "user-docs");
        var solutionDir = Path.Combine(temp.Path, "sol");
        Directory.CreateDirectory(feedDir);
        Directory.CreateDirectory(nugetCache);
        Directory.CreateDirectory(consumerDir);

        var (packCode, packOutput) = RunDotnet(repoRoot, $"pack {MsBuildProjectRelPath} -c Release -o {feedDir}");
        Assert.True(packCode == 0, $"dotnet pack failed ({packCode}):\n{packOutput}");

        var version = VersionProps.ReadVersion(repoRoot);
        WriteConsumerProject(consumerDir, feedDir, version,
            $"    <TargetDocumentDirPath>{userDocsDir}</TargetDocumentDirPath>\n");

        // SolutionDir is also set: a rooted user value must beat both the
        // $(SolutionDir) and project-parent defaults.
        var (buildCode, buildOutput) = RunDotnet(consumerDir, $"build -p:SolutionDir=\"{solutionDir}/\"", new Dictionary<string, string> {
            ["NUGET_PACKAGES"] = nugetCache
        });
        Assert.True(buildCode == 0, $"consumer build failed ({buildCode}):\n{buildOutput}");

        var mdPath = Path.Combine(userDocsDir, "Consumer.md");
        Assert.True(File.Exists(mdPath), $"expected markdown at {mdPath}; build output:\n{buildOutput}");
        Assert.Contains("# Consumer #", File.ReadAllText(mdPath));
    }

    [Fact]
    public void NuGetPackage_TargetDocumentDirPath_RelativeUserValue_ResolvesAgainstProjectDirectory() {
        var repoRoot = FindRepoRoot();
        using var temp = new TempDirectory();
        var feedDir = Path.Combine(temp.Path, "feed");
        var nugetCache = Path.Combine(temp.Path, "nuget-cache");
        var consumerDir = Path.Combine(temp.Path, "consumer");
        Directory.CreateDirectory(feedDir);
        Directory.CreateDirectory(nugetCache);
        Directory.CreateDirectory(consumerDir);

        var (packCode, packOutput) = RunDotnet(repoRoot, $"pack {MsBuildProjectRelPath} -c Release -o {feedDir}");
        Assert.True(packCode == 0, $"dotnet pack failed ({packCode}):\n{packOutput}");

        var version = VersionProps.ReadVersion(repoRoot);
        WriteConsumerProject(consumerDir, feedDir, version,
            "    <TargetDocumentDirPath>custom-docs</TargetDocumentDirPath>\n");

        var (buildCode, buildOutput) = RunDotnet(consumerDir, "build", new Dictionary<string, string> {
            ["NUGET_PACKAGES"] = nugetCache
        });
        Assert.True(buildCode == 0, $"consumer build failed ({buildCode}):\n{buildOutput}");

        var mdPath = Path.Combine(consumerDir, "custom-docs", "Consumer.md");
        Assert.True(File.Exists(mdPath), $"expected markdown at {mdPath}; build output:\n{buildOutput}");
        Assert.Contains("# Consumer #", File.ReadAllText(mdPath));
    }

    [Fact]
    public void NuGetPackage_TargetDocumentDirPath_DefaultsToSolutionDirDocs() {
        var repoRoot = FindRepoRoot();
        using var temp = new TempDirectory();
        var feedDir = Path.Combine(temp.Path, "feed");
        var nugetCache = Path.Combine(temp.Path, "nuget-cache");
        var consumerDir = Path.Combine(temp.Path, "consumer");
        var solutionDir = Path.Combine(temp.Path, "sol");
        Directory.CreateDirectory(feedDir);
        Directory.CreateDirectory(nugetCache);
        Directory.CreateDirectory(consumerDir);

        var (packCode, packOutput) = RunDotnet(repoRoot, $"pack {MsBuildProjectRelPath} -c Release -o {feedDir}");
        Assert.True(packCode == 0, $"dotnet pack failed ({packCode}):\n{packOutput}");

        var version = VersionProps.ReadVersion(repoRoot);
        WriteConsumerProject(consumerDir, feedDir, version);

        // Mimic MSBuild, which sets SolutionDir with a trailing slash when
        // building from a solution.
        var (buildCode, buildOutput) = RunDotnet(consumerDir, $"build -p:SolutionDir=\"{solutionDir}/\"", new Dictionary<string, string> {
            ["NUGET_PACKAGES"] = nugetCache
        });
        Assert.True(buildCode == 0, $"consumer build failed ({buildCode}):\n{buildOutput}");

        var mdPath = Path.Combine(solutionDir, "docs", "Consumer.md");
        Assert.True(File.Exists(mdPath), $"expected markdown at {mdPath}; build output:\n{buildOutput}");
        // The project-parent default must not be used when SolutionDir is defined.
        Assert.False(File.Exists(Path.Combine(temp.Path, "docs", "Consumer.md")));
    }

    [Fact]
    public void NuGetPackage_SourceDocumentDirPath_UserValue_IsUsed() {
        var repoRoot = FindRepoRoot();
        using var temp = new TempDirectory();
        var feedDir = Path.Combine(temp.Path, "feed");
        var nugetCache = Path.Combine(temp.Path, "nuget-cache");
        var consumerDir = Path.Combine(temp.Path, "consumer");
        var headersDir = Path.Combine(temp.Path, "headers");
        var docsDir = Path.Combine(temp.Path, "docs");
        Directory.CreateDirectory(feedDir);
        Directory.CreateDirectory(nugetCache);
        Directory.CreateDirectory(consumerDir);
        Directory.CreateDirectory(headersDir);

        var (packCode, packOutput) = RunDotnet(repoRoot, $"pack {MsBuildProjectRelPath} -c Release -o {feedDir}");
        Assert.True(packCode == 0, $"dotnet pack failed ({packCode}):\n{packOutput}");

        var version = VersionProps.ReadVersion(repoRoot);
        File.WriteAllText(Path.Combine(headersDir, "Consumer.md"), "My header line.\n");
        WriteConsumerProject(consumerDir, feedDir, version,
            $"    <SourceDocumentDirPath>{headersDir}</SourceDocumentDirPath>\n");

        var (buildCode, buildOutput) = RunDotnet(consumerDir, "build", new Dictionary<string, string> {
            ["NUGET_PACKAGES"] = nugetCache
        });
        Assert.True(buildCode == 0, $"consumer build failed ({buildCode}):\n{buildOutput}");

        var mdPath = Path.Combine(docsDir, "Consumer.md");
        Assert.True(File.Exists(mdPath), $"expected markdown at {mdPath}; build output:\n{buildOutput}");
        var md = File.ReadAllText(mdPath);
        Assert.Contains("My header line.", md);
        Assert.Contains("# Consumer #", md);
    }

    [Fact]
    public void NuGetPackage_Namespaces_Property_FiltersMembers() {
        var repoRoot = FindRepoRoot();
        using var temp = new TempDirectory();
        var feedDir = Path.Combine(temp.Path, "feed");
        var nugetCache = Path.Combine(temp.Path, "nuget-cache");
        var consumerDir = Path.Combine(temp.Path, "consumer");
        var docsDir = Path.Combine(temp.Path, "docs");
        Directory.CreateDirectory(feedDir);
        Directory.CreateDirectory(nugetCache);
        Directory.CreateDirectory(consumerDir);

        var (packCode, packOutput) = RunDotnet(repoRoot, $"pack {MsBuildProjectRelPath} -c Release -o {feedDir}");
        Assert.True(packCode == 0, $"dotnet pack failed ({packCode}):\n{packOutput}");

        var version = VersionProps.ReadVersion(repoRoot);
        WriteConsumerProject(consumerDir, feedDir, version,
            "    <Namespaces>NonMatching</Namespaces>\n");

        var (buildCode, buildOutput) = RunDotnet(consumerDir, "build", new Dictionary<string, string> {
            ["NUGET_PACKAGES"] = nugetCache
        });
        Assert.True(buildCode == 0, $"consumer build failed ({buildCode}):\n{buildOutput}");

        var mdPath = Path.Combine(docsDir, "Consumer.md");
        Assert.True(File.Exists(mdPath), $"expected markdown at {mdPath}; build output:\n{buildOutput}");
        var md = File.ReadAllText(mdPath);
        // The assembly heading is still written; members outside the listed namespaces are filtered out.
        Assert.Contains("# Consumer #", md);
        Assert.DoesNotContain("## Type Class1", md);
    }

    [Fact]
    public void NuGetPackage_ContainsExpectedLayout() {
        var repoRoot = FindRepoRoot();
        using var temp = new TempDirectory();
        var feedDir = Path.Combine(temp.Path, "feed");
        Directory.CreateDirectory(feedDir);

        var (packCode, packOutput) = RunDotnet(repoRoot, $"pack {MsBuildProjectRelPath} -c Release -o {feedDir}");
        Assert.True(packCode == 0, $"dotnet pack failed ({packCode}):\n{packOutput}");

        var nupkg = Directory.GetFiles(feedDir, "*.nupkg").Single();
        using var zip = ZipFile.OpenRead(nupkg);
        // Normalize separators and collapse the double slash that PackagePath="tools\" produces.
        var entries = zip.Entries.Select(e => e.FullName.Replace('\\', '/').Replace("//", "/")).ToList();
        var nuspecEntry = zip.Entries.Single(e => e.Name.EndsWith(".nuspec"));
        using var nuspecStream = nuspecEntry.Open();
        using var nuspecReader = new StreamReader(nuspecStream);
        var nuspec = nuspecReader.ReadToEnd();

        Assert.Contains("build/PxtlCa.XmlCommentMarkDownGenerator.targets", entries);
        Assert.Contains("tools/PxtlCa.XmlCommentMarkDownGenerator.MSBuild.dll", entries);
        Assert.Contains("tools/PxtlCa.XmlCommentMarkDownGenerator.Core.dll", entries);
        Assert.Contains("tools/YamlDotNet.dll", entries);

        // The task must be self-contained: no package dependency on the private Core package
        // (Core.dll is bundled under tools/ instead).
        Assert.DoesNotContain("PxtlCa.XmlCommentMarkDownGenerator.Core", nuspec);
    }

    /// <summary>
    /// Writes a consumer project that references the package under test, with an
    /// optional extra property inside its top-level PropertyGroup.
    /// </summary>
    static void WriteConsumerProject(string consumerDir, string feedDir, string version, string propertyOverride = "") {
        File.WriteAllText(Path.Combine(consumerDir, "NuGet.config"), $@"<?xml version=""1.0"" encoding=""utf-8""?>
<configuration>
  <packageSources>
    <!-- Hermetic source list: the package under test from the local feed; its declared
         dependencies (Microsoft.Build.*, YamlDotNet) from nuget.org. -->
    <clear />
    <add key=""localfeed"" value=""{feedDir}"" />
    <add key=""nuget.org"" value=""https://api.nuget.org/v3/index.json"" />
  </packageSources>
</configuration>
");
        File.WriteAllText(Path.Combine(consumerDir, "Consumer.csproj"), $@"<Project Sdk=""Microsoft.NET.Sdk"">
  <PropertyGroup>
    <TargetFramework>net10.0</TargetFramework>
    <GenerateDocumentationFile>true</GenerateDocumentationFile>
{propertyOverride}  </PropertyGroup>
  <ItemGroup>
    <PackageReference Include=""PxtlCa.XmlCommentMarkDownGenerator"" Version=""{version}"" />
  </ItemGroup>
</Project>
");
        File.WriteAllText(Path.Combine(consumerDir, "Class1.cs"), @"namespace Consumer;

/// <summary>
/// A demo class.
/// </summary>
public class Class1 {
    /// <summary>
    /// Does a thing.
    /// </summary>
    /// <param name=""x"">The input.</param>
    /// <returns>Always 42.</returns>
    public int DoThing(int x) {
        return 42;
    }
}
");
    }

    static string FindRepoRoot() {
        var dir = new DirectoryInfo(AppContext.BaseDirectory);
        while (dir != null && !File.Exists(Path.Combine(dir.FullName, "xmldocdowner.slnx"))) {
            dir = dir.Parent;
        }
        Assert.True(dir != null, "could not find repo root (xmldocdowner.slnx) above " + AppContext.BaseDirectory);
        return dir.FullName;
    }


    static (int ExitCode, string Output) RunDotnet(string workingDir, string args, IDictionary<string, string> env = null) {
        var startInfo = new ProcessStartInfo("dotnet", args) {
            WorkingDirectory = workingDir,
            RedirectStandardOutput = true,
            RedirectStandardError = true,
        };
        if (env != null) {
            foreach (var pair in env) {
                startInfo.Environment[pair.Key] = pair.Value;
            }
        }
        using var p = Process.Start(startInfo);
        var stdoutTask = p.StandardOutput.ReadToEndAsync();
        var stderrTask = p.StandardError.ReadToEndAsync();
        var exited = p.WaitForExit(TimeSpan.FromMinutes(10));
        Assert.True(exited, $"dotnet {args} did not exit within 10 minutes");
        return (p.ExitCode, stdoutTask.Result + stderrTask.Result);
    }
}
