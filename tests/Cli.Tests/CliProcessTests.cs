using System.Diagnostics;
using PxtlCa.XmlCommentMarkDownGenerator.Testing.Lib;
using Xunit;

namespace PxtlCa.XmlCommentMarkDownGenerator.Cli.Tests;

/// <summary>
/// Runs the built CLI as a child process to verify console in/out handling
/// (--cin/--cout). Regression target: the output writer used to be selected
/// from the input flag (ConsoleIn) instead of the output flag (ConsoleOut),
/// so --cout without --cin crashed (StreamWriter on a null path) and --cin
/// with a file output wrote the markdown to the console instead of the file.
/// </summary>
public class CliProcessTests {
    static readonly string DocXml = """
        <?xml version="1.0"?>
        <doc>
          <assembly>
            <name>GreetAsm</name>
          </assembly>
          <members>
            <member name="T:GreetAsm.Greeting">
              <summary>Says hello.</summary>
            </member>
          </members>
        </doc>
        """;

    [Fact]
    public void CinCout_WritesMarkdownToStdout() {
        using var tempDir = new TempDirectory();
        var (exitCode, stdout, _) = RunCli(tempDir.Path, new[] { "--cin", "--cout" }, DocXml);

        Assert.Equal(0, exitCode);
        Assert.Contains("## Type Greeting", stdout);
        Assert.Contains("Says hello.", stdout);
    }

    [Fact]
    public void CinFileOut_WritesMarkdownToFile_NotStdout() {
        using var tempDir = new TempDirectory();
        var outPath = Path.Combine(tempDir.Path, "out.md");
        var (exitCode, stdout, _) = RunCli(tempDir.Path, new[] { "--cin", $"--outputfile={outPath}" }, DocXml);

        Assert.Equal(0, exitCode);
        var md = File.ReadAllText(outPath);
        Assert.Contains("## Type Greeting", md);
        Assert.Contains("Says hello.", md);
        Assert.DoesNotContain("Greeting", stdout);
    }

    [Fact]
    public void FileInCout_WritesMarkdownToStdout() {
        using var tempDir = new TempDirectory();
        var inPath = Path.Combine(tempDir.Path, "in.xml");
        File.WriteAllText(inPath, DocXml);
        var (exitCode, stdout, stderr) = RunCli(tempDir.Path, new[] { $"--inputfile={inPath}", "--cout" }, null);

        Assert.Equal(0, exitCode);
        Assert.Contains("## Type Greeting", stdout);
        Assert.Contains("Says hello.", stdout);
        Assert.DoesNotContain("Exception", stderr);
    }

    [Fact]
    public void FileInFileOut_WritesMarkdownToFile() {
        using var tempDir = new TempDirectory();
        var inPath = Path.Combine(tempDir.Path, "in.xml");
        File.WriteAllText(inPath, DocXml);
        var outPath = Path.Combine(tempDir.Path, "out.md");
        var (exitCode, _, _) = RunCli(tempDir.Path, new[] { $"--inputfile={inPath}", $"--outputfile={outPath}" }, null);

        Assert.Equal(0, exitCode);
        var md = File.ReadAllText(outPath);
        Assert.Contains("## Type Greeting", md);
    }

    [Fact]
    public void MergeMode_WritesMergedOutputToTargetDir() {
        using var tempDir = new TempDirectory();
        var srcDir = Path.Combine(tempDir.Path, "src");
        var outDir = Path.Combine(tempDir.Path, "out");
        Directory.CreateDirectory(srcDir);
        Directory.CreateDirectory(outDir);
        File.WriteAllText(Path.Combine(srcDir, "README.md"), "# API Docs\n\nHeader marker.\n");
        var xmlPath = Path.Combine(tempDir.Path, "GreetAsm.xml");
        File.WriteAllText(xmlPath, DocXml);

        var (exitCode, _, stderr) = RunCli(tempDir.Path, new[] { $"--sourcedir={srcDir}", $"--targetdir={outDir}", $"--inputfile={xmlPath}" }, null);

        Assert.Equal(0, exitCode);
        var md = File.ReadAllText(Path.Combine(outDir, "README.md"));
        Assert.Contains("Header marker.", md);
        Assert.Contains("## Type Greeting", md);
        Assert.DoesNotContain("Exception", stderr);
    }

    [Fact]
    public void YamlSchema_WritesJsonAndYaml() {
        using var tempDir = new TempDirectory();

        var (jsonExit, jsonOut, jsonErr) = RunCli(tempDir.Path, new[] { "--yamlschema" }, null);
        Assert.Equal(0, jsonExit);
        Assert.Contains("\"$schema\"", jsonOut);
        Assert.Contains("assembly-names", jsonOut);
        Assert.Contains("unexpected-tag-action", jsonOut);

        var (yamlExit, yamlOut, yamlErr) = RunCli(tempDir.Path, new[] { "--yamlschema", "--schemaformat=yaml" }, null);
        Assert.Equal(0, yamlExit);
        Assert.Contains("$schema:", yamlOut);
        Assert.Contains("assembly-names:", yamlOut);
        Assert.Contains("unexpected-tag-action:", yamlOut);
    }

    [Fact]
    public void YamlSchema_InvalidFormat_WritesError() {
        using var tempDir = new TempDirectory();

        var (exitCode, stdout, stderr) = RunCli(tempDir.Path, new[] { "--yamlschema", "--schemaformat=toml" }, null);

        Assert.Equal(0, exitCode);
        Assert.Contains("invalid --schemaformat", stderr);
    }

    static (int ExitCode, string StdOut, string StdErr) RunCli(string workingDir, string[] args, string stdin) {
        var cliDll = Path.Combine(AppContext.BaseDirectory, "xmldocdowner.dll");
        Assert.True(File.Exists(cliDll), $"CLI assembly not found at {cliDll}");
        var startInfo = new ProcessStartInfo("dotnet") {
            WorkingDirectory = workingDir,
            RedirectStandardOutput = true,
            RedirectStandardError = true,
            RedirectStandardInput = stdin != null,
        };
        startInfo.ArgumentList.Add(cliDll);
        foreach (var arg in args) {
            startInfo.ArgumentList.Add(arg);
        }
        using var p = Process.Start(startInfo);
        if (stdin != null) {
            p.StandardInput.Write(stdin);
            p.StandardInput.Close();
        }
        var stdoutTask = p.StandardOutput.ReadToEndAsync();
        var stderrTask = p.StandardError.ReadToEndAsync();
        Assert.True(p.WaitForExit(TimeSpan.FromMinutes(2)), "CLI did not exit within 2 minutes");
        return (p.ExitCode, stdoutTask.Result, stderrTask.Result);
    }
}
