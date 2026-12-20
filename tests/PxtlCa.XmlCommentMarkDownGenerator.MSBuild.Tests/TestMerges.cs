using System.Xml;
using Microsoft.Build.Framework;
using Microsoft.Build.Utilities;
using PxtlCa.XmlCommentMarkDownGenerator;
using PxtlCa.XmlCommentMarkDownGenerator.Tests.Util;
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
            SourceDocumentDirPath = new TaskItem(inputDocs),
            TargetDocumentDirPath = new TaskItem(outputDocs),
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
            SourceDocumentDirPath = new TaskItem(inputDocs),
            TargetDocumentDirPath = new TaskItem(outputDocs),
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
            SourceDocumentDirPath = new TaskItem(inputDocs),
            TargetDocumentDirPath = new TaskItem(outputDocs),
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
    public void ExecuteInvalidUnexpectedTagAction_LogsError() {
        using var tempDir = new TempDirectory();
        var inputDocs = Path.Combine(tempDir.Path, "InputDocs");
        PrepareDirectory(inputDocs);
        var outputDocs = Path.Combine(tempDir.Path, "OutputDocs");
        PrepareDirectory(outputDocs);
        var buildEngine = new TestBuildEngine();

        var xmlFileName = Path.Combine(tempDir.Path, "DefaultMerge.xml");
        File.WriteAllText(xmlFileName, Helper.GetRegressionTestXml());

        var task = new GenerateMarkdown {
            BuildEngine = buildEngine,
            SourceDocumentDirPath = new TaskItem(inputDocs),
            TargetDocumentDirPath = new TaskItem(outputDocs),
            InputXml = new ITaskItem[] { new TaskItem(xmlFileName) },
            UnexpectedTagAction = "bogus"
        };

        var succeeded = task.Execute();

        Assert.False(succeeded);
        Assert.Contains(
            buildEngine.Errors.Select(e => e.Message),
            e => e.Contains(nameof(GenerateMarkdown.UnexpectedTagAction)));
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
