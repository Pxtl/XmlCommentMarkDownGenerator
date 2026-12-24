using System.Diagnostics;
using PxtlCa.XmlCommentMarkDownGenerator.Testing.Lib;
using Xunit;

namespace PxtlCa.XmlCommentMarkDownGenerator.MSBuild.Tests;

/// <summary>
/// Verifies how real MSBuild surfaces a task parameter setter that throws,
/// via a real <c>dotnet msbuild</c> invocation with a <c>UsingTask</c>
/// pointing at the built task assembly.
/// </summary>
public class MsBuildTaskHostTests {
    [Fact]
    public void InvalidUnexpectedTagAction_FailsBuild() {
        using var tempDir = new TempDirectory();
        var taskAssemblyPath = typeof(GenerateMarkdown).Assembly.Location;
        var projPath = Path.Combine(tempDir.Path, "Go.proj");
        File.WriteAllText(projPath, $@"
<Project>
  <UsingTask TaskName=""GenerateMarkdown"" AssemblyFile=""{taskAssemblyPath}"" />
  <Target Name=""Go"">
    <GenerateMarkdown
      InputXml=""{Path.Combine(tempDir.Path, "Go.xml")}""
      SourceDocumentDirPath=""{tempDir.Path}""
      TargetDocumentDirPath=""{Path.Combine(tempDir.Path, "Out")}""
      MSBuildProjectDirectory=""{tempDir.Path}""
      UnexpectedTagAction=""Bogus"" />
  </Target>
</Project>
".TrimStart());

        var (exitCode, output) = RunDotnet(tempDir.Path, $"msbuild {projPath} /t:Go");

        Assert.NotEqual(0, exitCode);
        Assert.Contains(nameof(GenerateMarkdown.UnexpectedTagAction), output);
        Assert.Contains("not a valid value", output);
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
        Assert.True(exited, userMessage: $"dotnet {args} did not exit within 10 minutes");
        return (p.ExitCode, stdoutTask.Result + stderrTask.Result);
    }
}
