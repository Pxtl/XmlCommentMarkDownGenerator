using System.Diagnostics;
using System.IO.Compression;
using System.Linq;
using System.Xml.Linq;
using PxtlCa.XmlCommentMarkDownGenerator.Testing.Lib;
using Xunit;

namespace PxtlCa.XmlCommentMarkDownGenerator.Cli.Tests;

/// <summary>
/// Verifies the CLI packs as the `xmldocdowner` dotnet tool: DotnetTool
/// package type, xmldocdowner command name, net10.0 tool layout.
/// </summary>
public class ToolPackageTests {
    static readonly string CliProjectRelPath = "src/PxtlCa.XmlCommentMarkDownGenerator.Cli/PxtlCa.XmlCommentMarkDownGenerator.Cli.csproj";

    [Fact]
    public void Cli_Pack_ProducesXmldocdownerToolPackage() {
        var repoRoot = FindRepoRoot();
        using var temp = new TempDirectory();
        var outDir = Path.Combine(temp.Path, "pack");
        Directory.CreateDirectory(outDir);

        var (code, output) = RunDotnet(repoRoot, $"pack {CliProjectRelPath} -c Release -o {outDir}");
        Assert.True(code == 0, $"dotnet pack failed ({code}):\n{output}");

        var version = VersionProps.ReadVersion(repoRoot);
        var nupkgPath = Path.Combine(outDir, $"xmldocdowner.{version}.nupkg");
        Assert.True(File.Exists(nupkgPath), $"expected {nupkgPath}");

        using var zip = ZipFile.OpenRead(nupkgPath);
        var entries = zip.Entries.Select(e => e.FullName.Replace('\\', '/')).ToList();

        // A tool package must declare the DotnetTool package type...
        var nuspecDoc = XDocument.Parse(ReadEntry(zip, "xmldocdowner.nuspec"));
        var packageTypes = nuspecDoc.Descendants()
            .Where(e => e.Name.LocalName == "packageType")
            .Select(e => (string)e.Attribute("name"))
            .ToList();
        Assert.Contains("DotnetTool", packageTypes);

        // ...and its net10.0 tool directory must register the xmldocdowner
        // command against the CLI entry point.
        var settings = XDocument.Parse(ReadEntry(zip, "tools/net10.0/any/DotnetToolSettings.xml"));
        var command = settings.Descendants().Single(e => e.Name.LocalName == "Command");
        Assert.Equal("xmldocdowner", (string)command.Attribute("Name"));
        Assert.Equal("PxtlCa.XmlCommentMarkDownGenerator.Cli.dll", (string)command.Attribute("EntryPoint"));
        Assert.Contains("tools/net10.0/any/PxtlCa.XmlCommentMarkDownGenerator.Cli.dll", entries);
    }

    static string ReadEntry(ZipArchive zip, string name) {
        using var stream = zip.GetEntry(name)!.Open();
        using var reader = new StreamReader(stream);
        return reader.ReadToEnd();
    }

    static string FindRepoRoot() {
        var dir = new DirectoryInfo(AppContext.BaseDirectory);
        while (dir != null && !File.Exists(Path.Combine(dir.FullName, "XmlCommentMarkDownGenerator.slnx"))) {
            dir = dir.Parent;
        }
        Assert.True(dir != null, "could not find repo root (XmlCommentMarkDownGenerator.slnx) above " + AppContext.BaseDirectory);
        return dir.FullName;
    }

    static (int ExitCode, string Output) RunDotnet(string workingDir, string args) {
        var startInfo = new ProcessStartInfo("dotnet", args) {
            WorkingDirectory = workingDir,
            RedirectStandardOutput = true,
            RedirectStandardError = true,
        };
        using var p = Process.Start(startInfo);
        var stdoutTask = p.StandardOutput.ReadToEndAsync();
        var stderrTask = p.StandardError.ReadToEndAsync();
        var exited = p.WaitForExit(TimeSpan.FromMinutes(10));
        Assert.True(exited, $"dotnet {args} did not exit within 10 minutes");
        return (p.ExitCode, stdoutTask.Result + stderrTask.Result);
    }
}
