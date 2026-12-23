using System.Collections;
using Microsoft.Build.Framework;

namespace PxtlCa.XmlCommentMarkDownGenerator.MSBuild.Tests;

/// <summary>
/// A minimal recording <see cref="IBuildEngine"/> so <see cref="GenerateMarkdown"/>
/// can be executed outside of a real MSBuild process.
/// </summary>
public class TestBuildEngine : IBuildEngine {
    public List<BuildErrorEventArgs> Errors { get; } = [];
    public List<BuildWarningEventArgs> Warnings { get; } = [];
    public List<BuildMessageEventArgs> Messages { get; } = [];

    public bool ContinueOnError => false;
    public int LineNumberOfTaskNode => 0;
    public int ColumnNumberOfTaskNode => 0;
    public string ProjectFileOfTaskNode => null;

    public void LogErrorEvent(BuildErrorEventArgs e) => Errors.Add(e);
    public void LogWarningEvent(BuildWarningEventArgs e) => Warnings.Add(e);
    public void LogMessageEvent(BuildMessageEventArgs e) => Messages.Add(e);
    public void LogCustomEvent(CustomBuildEventArgs e) { }

    public bool BuildProjectFile(string projectFile, string[] targets, IDictionary globalProperties, IDictionary targetProperties)
        => throw new NotSupportedException();
}
