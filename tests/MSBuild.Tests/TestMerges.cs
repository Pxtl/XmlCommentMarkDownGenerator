using System.Xml;
using Microsoft.Build.Framework;
using Microsoft.Build.Utilities;
using PxtlCa.XmlCommentMarkDownGenerator;
using PxtlCa.XmlCommentMarkDownGenerator.Testing.Lib;
using PxtlCa.XmlCommentMarkDownGenerator.Core.Tests.Util;
using Xunit;

namespace PxtlCa.XmlCommentMarkDownGenerator.MSBuild.Tests;

public class TestMerges {
    [Fact]
    public void ExecuteDefaultMerge() {
        var defaultMergeSearchText = "DefaultMergeSearchHeaderText";
        using var tempDir = new TempDirectory();
        var inputDocs = Path.Combine(tempDir.Path, "InputDocs");
        PrepareInputDocsDirectory(inputDocs, "Notes", $@"
---
---
## {defaultMergeSearchText}
".Trim());
        var outputDocs = Path.Combine(tempDir.Path, "OutputDocs");
        PrepareDirectory(outputDocs);
        var buildEngine = new TestBuildEngine();

        var xmlFileName = Path.Combine(tempDir.Path, "DefaultMerge.xml");
        File.WriteAllText(xmlFileName, Helper.GetRegressionTestXml());

        var task = new GenerateMarkdown {
            BuildEngine = buildEngine,
            SourceDocumentDirPath = inputDocs,
            TargetDocumentDirPath = outputDocs,
            MSBuildProjectDirectory = tempDir.Path,
            InputXml = new ITaskItem[] { new TaskItem(xmlFileName) }
        };

        task.Execute();
        if (null != task.LoggedException) {
            throw task.LoggedException;
        }

        var fileActuallyExists = Directory.EnumerateFiles(outputDocs)
            .Any(f => File.ReadAllText(f).Contains(defaultMergeSearchText));

        Assert.True(fileActuallyExists);
    }

    [Fact]
    public void HandleUnexpectedTag() {
        using var tempDir = new TempDirectory();
        var inputDocs = Path.Combine(tempDir.Path, "InputDocs");
        PrepareStandardInputDocsDirectory(inputDocs);
        var outputDocs = Path.Combine(tempDir.Path, "OutputDocs");
        PrepareDirectory(outputDocs);
        var buildEngine = new TestBuildEngine();

        var toAlter = Helper.GetRegressionTestXml();
        toAlter = toAlter.Replace("<returns>", "<returns><inheritdoc>X</inheritdoc>");

        var alteredPath = Path.Combine(tempDir.Path, "MSBuild_alteredWarning.xml");
        File.WriteAllText(alteredPath, toAlter);

        var task = new GenerateMarkdown {
            BuildEngine = buildEngine,
            SourceDocumentDirPath = inputDocs,
            TargetDocumentDirPath = outputDocs,
            MSBuildProjectDirectory = tempDir.Path,
            InputXml = new ITaskItem[] { new TaskItem(alteredPath) },
            UnexpectedTagAction = nameof(UnexpectedTagActionEnum.Accept)
        };

        task.Execute();
        if (null != task.LoggedException) {
            throw task.LoggedException;
        }
    }

    [Fact]
    public void ExpectedErrorUnexpectedTag() {
        using var tempDir = new TempDirectory();
        var inputDocs = Path.Combine(tempDir.Path, "InputDocs");
        PrepareStandardInputDocsDirectory(inputDocs);
        var outputDocs = Path.Combine(tempDir.Path, "OutputDocs");
        PrepareDirectory(outputDocs);
        var buildEngine = new TestBuildEngine();

        var toAlter = Helper.GetRegressionTestXml();
        toAlter = toAlter.Replace("<returns>", "<returns><inheritdoc>X</inheritdoc>");

        var alteredPath = Path.Combine(tempDir.Path, "MSBuild_alteredError.xml");
        File.WriteAllText(alteredPath, toAlter);

        var task = new GenerateMarkdown {
            BuildEngine = buildEngine,
            SourceDocumentDirPath = inputDocs,
            TargetDocumentDirPath = outputDocs,
            MSBuildProjectDirectory = tempDir.Path,
            InputXml = new ITaskItem[] { new TaskItem(alteredPath) },
            UnexpectedTagAction = nameof(UnexpectedTagActionEnum.Error)
        };

        var thrown = Record.Exception(() => {
            task.Execute();

            if (null != task.LoggedException) {
                throw task.LoggedException;
            }
        });

        Assert.IsType<XmlException>(thrown);
    }

    [Fact]
    public void UnexpectedTagActionSetter_InvalidValue_Throws() {
        var exception = Assert.Throws<ArgumentException>(() =>
            new GenerateMarkdown {
                UnexpectedTagAction = "bogus"
            });

        Assert.Equal(nameof(GenerateMarkdown.UnexpectedTagAction), exception.ParamName);
    }

    [Fact]
    public void AssemblyNames_Frontmatter_FiltersInputXmls() {
        using var tempDir = new TempDirectory();
        var inputDocs = Path.Combine(tempDir.Path, "InputDocs");
        PrepareInputDocsDirectory(inputDocs, "Notes", $@"
---
assembly-names:
  - Keep
---
## AssemblyNamesMergeMarker
".Trim());
        var outputDocs = Path.Combine(tempDir.Path, "OutputDocs");
        PrepareDirectory(outputDocs);

        var keepXml = Path.Combine(tempDir.Path, "Keep.xml");
        File.WriteAllText(keepXml, MakeMinimalXml("Keep", "NS.KeepType.KeepMethod", "Keep summary marker."));
        var dropXml = Path.Combine(tempDir.Path, "Drop.xml");
        File.WriteAllText(dropXml, MakeMinimalXml("Drop", "NS.DropType.DropMethod", "Drop summary marker."));

        var task = CreateTask(tempDir.Path, inputDocs, outputDocs, keepXml, dropXml);

        task.Execute();
        if (null != task.LoggedException) {
            throw task.LoggedException;
        }

        var allOutput = string.Join("\n", Directory.EnumerateFiles(outputDocs, "*", SearchOption.AllDirectories).Select(File.ReadAllText));
        Assert.Contains("AssemblyNamesMergeMarker", allOutput);
        Assert.Contains("Keep summary marker.", allOutput);
        Assert.DoesNotContain("Drop summary marker.", allOutput);
    }

    [Fact]
    public void OutputFilePath_Frontmatter_RenamesOutputFile() {
        using var tempDir = new TempDirectory();
        var inputDocs = Path.Combine(tempDir.Path, "InputDocs");
        PrepareInputDocsDirectory(inputDocs, "Notes", $@"
---
output-file-path: merged/api.md
---
## OutputFilePathMarker
".Trim());
        var outputDocs = Path.Combine(tempDir.Path, "OutputDocs");
        PrepareDirectory(outputDocs);

        var xmlPath = Path.Combine(tempDir.Path, "Api.xml");
        File.WriteAllText(xmlPath, MakeMinimalXml("Api", "NS.ApiType.ApiMethod", "Api summary marker."));

        var task = CreateTask(tempDir.Path, inputDocs, outputDocs, xmlPath);

        task.Execute();
        if (null != task.LoggedException) {
            throw task.LoggedException;
        }

        var mergedPath = Path.Combine(outputDocs, "merged", "api.md");
        Assert.True(File.Exists(mergedPath));
        var content = File.ReadAllText(mergedPath);
        Assert.Contains("OutputFilePathMarker", content);
        Assert.Contains("Api summary marker.", content);
    }

    [Fact]
    public void MergeSequence_OrdersHeaders_Naturally() {
        using var tempDir = new TempDirectory();
        var inputDocs = Path.Combine(tempDir.Path, "InputDocs");
        PrepareDirectory(inputDocs);
        File.WriteAllText(Path.Combine(inputDocs, "Second.md"), $@"
---
output-file-path: combined.md
merge-sequence: 2
---
## SecondMarker
".Trim());
        File.WriteAllText(Path.Combine(inputDocs, "First.md"), $@"
---
output-file-path: combined.md
merge-sequence: 1
---
## FirstMarker
".Trim());
        var outputDocs = Path.Combine(tempDir.Path, "OutputDocs");
        PrepareDirectory(outputDocs);

        var xmlPath = Path.Combine(tempDir.Path, "Api.xml");
        File.WriteAllText(xmlPath, MakeMinimalXml("Api", "NS.ApiType.ApiMethod", "Api summary marker."));

        var task = CreateTask(tempDir.Path, inputDocs, outputDocs, xmlPath);

        task.Execute();
        if (null != task.LoggedException) {
            throw task.LoggedException;
        }

        var content = File.ReadAllText(Path.Combine(outputDocs, "combined.md"));
        Assert.True(content.IndexOf("FirstMarker", StringComparison.Ordinal) < content.IndexOf("SecondMarker", StringComparison.Ordinal));
    }

    [Fact]
    public void Namespaces_Frontmatter_FiltersMembers() {
        using var tempDir = new TempDirectory();
        var inputDocs = Path.Combine(tempDir.Path, "InputDocs");
        PrepareInputDocsDirectory(inputDocs, "Notes", $@"
---
namespaces:
  - KeepNS
---
## NamespacesMarker
".Trim());
        var outputDocs = Path.Combine(tempDir.Path, "OutputDocs");
        PrepareDirectory(outputDocs);

        var xmlPath = Path.Combine(tempDir.Path, "Api.xml");
        // Members in two namespaces; only KeepNS should survive the frontmatter filter.
        File.WriteAllText(xmlPath, MakeMinimalXml("Api", "KeepNS.KeepType.KeepMethod", "Keep summary marker.", "DropNS.DropType.DropMethod", "Drop summary marker."));

        var task = CreateTask(tempDir.Path, inputDocs, outputDocs, xmlPath);

        task.Execute();
        if (null != task.LoggedException) {
            throw task.LoggedException;
        }

        var allOutput = string.Join("\n", Directory.EnumerateFiles(outputDocs, "*", SearchOption.AllDirectories).Select(File.ReadAllText));
        Assert.Contains("NamespacesMarker", allOutput);
        Assert.Contains("Keep summary marker.", allOutput);
        Assert.DoesNotContain("Drop summary marker.", allOutput);
    }

    [Fact]
    public void Namespaces_TaskProperty_FiltersMembers() {
        using var tempDir = new TempDirectory();
        var inputDocs = Path.Combine(tempDir.Path, "InputDocs");
        PrepareInputDocsDirectory(inputDocs, "Notes", $@"
---
---
".Trim());
        var outputDocs = Path.Combine(tempDir.Path, "OutputDocs");
        PrepareDirectory(outputDocs);

        var xmlPath = Path.Combine(tempDir.Path, "Api.xml");
        // Members in two namespaces; only KeepNS should survive the task-level filter.
        File.WriteAllText(xmlPath, MakeMinimalXml("Api", "KeepNS.KeepType.KeepMethod", "Keep summary marker.", "DropNS.DropType.DropMethod", "Drop summary marker."));

        var task = CreateTask(tempDir.Path, inputDocs, outputDocs, xmlPath);
        task.Namespaces = new ITaskItem[] { new TaskItem("KeepNS") };

        task.Execute();
        if (null != task.LoggedException) {
            throw task.LoggedException;
        }

        var allOutput = string.Join("\n", Directory.EnumerateFiles(outputDocs, "*", SearchOption.AllDirectories).Select(File.ReadAllText));
        Assert.Contains("Keep summary marker.", allOutput);
        Assert.DoesNotContain("Drop summary marker.", allOutput);
    }

    [Fact]
    public void UnexpectedTagAction_Frontmatter_OverridesTaskMode() {
        using var tempDir = new TempDirectory();
        var inputDocs = Path.Combine(tempDir.Path, "InputDocs");
        PrepareInputDocsDirectory(inputDocs, "Notes", $@"
---
unexpected-tag-action: error
---
## UnexpectedMarker
".Trim());
        var outputDocs = Path.Combine(tempDir.Path, "OutputDocs");
        PrepareDirectory(outputDocs);

        var xmlPath = Path.Combine(tempDir.Path, "Api.xml");
        File.WriteAllText(xmlPath, MakeMinimalXml("Api", "NS.ApiType.ApiMethod", "Api summary marker.", unexpectedTag: true));

        var task = CreateTask(tempDir.Path, inputDocs, outputDocs, xmlPath, UnexpectedTagActionEnum.Accept);

        var thrown = Record.Exception(() => {
            task.Execute();
            if (null != task.LoggedException) {
                throw task.LoggedException;
            }
        });
        Assert.IsType<XmlException>(thrown);
    }

    [Fact]
    public void FilenameMatch_NoFrontmatter_MergesMatchingName() {
        using var tempDir = new TempDirectory();
        var inputDocs = Path.Combine(tempDir.Path, "InputDocs");
        PrepareInputDocsDirectory(inputDocs, "Api", $@"
## FilenameMarker
");
        var outputDocs = Path.Combine(tempDir.Path, "OutputDocs");
        PrepareDirectory(outputDocs);

        var xmlPath = Path.Combine(tempDir.Path, "Api.xml");
        File.WriteAllText(xmlPath, MakeMinimalXml("Api", "NS.ApiType.ApiMethod", "Api summary marker."));

        var task = CreateTask(tempDir.Path, inputDocs, outputDocs, xmlPath);

        task.Execute();
        if (null != task.LoggedException) {
            throw task.LoggedException;
        }

        var content = File.ReadAllText(Path.Combine(outputDocs, "Api.md"));
        Assert.Contains("FilenameMarker", content);
        Assert.Contains("Api summary marker.", content);
    }

    [Fact]
    public void NoMatch_DummyOutputNamedAfterXml() {
        using var tempDir = new TempDirectory();
        var inputDocs = Path.Combine(tempDir.Path, "InputDocs");
        PrepareInputDocsDirectory(inputDocs, "Notes", $@"
## UnrelatedHeader
");
        var outputDocs = Path.Combine(tempDir.Path, "OutputDocs");
        PrepareDirectory(outputDocs);

        var xmlPath = Path.Combine(tempDir.Path, "Bar.xml");
        File.WriteAllText(xmlPath, MakeMinimalXml("Bar", "NS.BarType.BarMethod", "Bar summary marker."));

        var task = CreateTask(tempDir.Path, inputDocs, outputDocs, xmlPath);

        task.Execute();
        if (null != task.LoggedException) {
            throw task.LoggedException;
        }

        var content = File.ReadAllText(Path.Combine(outputDocs, "Bar.md"));
        Assert.Contains("Bar summary marker.", content);
        Assert.DoesNotContain("UnrelatedHeader", content);
    }

    static GenerateMarkdown CreateTask(string projectDir, string inputDocs, string outputDocs, params string[] xmlPaths) {
        return new GenerateMarkdown {
            BuildEngine = new TestBuildEngine(),
            SourceDocumentDirPath = inputDocs,
            TargetDocumentDirPath = outputDocs,
            MSBuildProjectDirectory = projectDir,
            InputXml = xmlPaths.Select(p => (ITaskItem)new TaskItem(p)).ToArray(),
        };
    }

    static GenerateMarkdown CreateTask(string projectDir, string inputDocs, string outputDocs, string xmlPath, UnexpectedTagActionEnum unexpectedTagAction) {
        var task = CreateTask(projectDir, inputDocs, outputDocs, xmlPath);
        task.UnexpectedTagAction = unexpectedTagAction.ToString();
        return task;
    }

    static string MakeMinimalXml(string assemblyName, string memberName, string summary, string secondMemberName = null, string secondSummary = null, bool unexpectedTag = false) {
        var firstReturns = unexpectedTag
            ? "            <returns><inheritdoc>X</inheritdoc>\n            </returns>\n"
            : "";
        var secondMember = null != secondMemberName
            ? $"""
        <member name="M:{secondMemberName}(System.Int32)">
            <summary>{secondSummary}</summary>
        </member>
        """
            : "";
        return $"""
<?xml version="1.0"?>
<doc>
    <assembly>
        <name>{assemblyName}</name>
    </assembly>
    <members>
        <member name="M:{memberName}(System.Int32)">
            <summary>{summary}</summary>
{firstReturns}        </member>{secondMember}
    </members>
</doc>
""";
    }

    private static void PrepareStandardInputDocsDirectory(string inputDocs) {
        PrepareInputDocsDirectory(inputDocs, "Notes", @"
---
---
## No Documentation Yet Authored
");
    }

    private static void PrepareInputDocsDirectory(string inputDocs, string mdDocFileNameSansExtension, string mdDocFileBody) {
        PrepareDirectory(inputDocs);
        File.WriteAllText(Path.Combine(inputDocs, $"{mdDocFileNameSansExtension}.md"), mdDocFileBody.Trim());
    }

    private static void PrepareDirectory(string directoryName) {
        if (Directory.Exists(directoryName)) {
            Directory.Delete(directoryName, true);
        }
        Directory.CreateDirectory(directoryName);
    }
}
