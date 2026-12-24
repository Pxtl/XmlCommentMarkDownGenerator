using System;
using System.IO;
using System.Linq;
using Microsoft.Build.Framework;
using Microsoft.Build.Utilities;

namespace PxtlCa.XmlCommentMarkDownGenerator.MSBuild {
    /// <summary>
    /// A task that generates and optionally merges markdown
    /// </summary>
    public class GenerateMarkdown : Task {
        /// <summary>
        /// The file(s) from which to generate markdown.  This should be in
        /// XmlDocumentation format.
        /// </summary>
        [Required]
        public ITaskItem[] InputXml { get; set; }

        /// <summary>
        /// The top level directory in which generated markdown files are
        /// created.  May be null or empty to use the default (a <c>docs</c>
        /// directory under <see cref="SolutionDir"/>, or under the project's
        /// parent directory).  Rooted values are used as-is; relative values
        /// are resolved against <see cref="MSBuildProjectDirectory"/>.
        /// </summary>
        public string TargetDocumentDirPath { get; set; }

        /// <summary>
        /// The top level directory in which to search for markdown header
        /// files.  May be null or empty to use the default
        /// (<see cref="MSBuildProjectDirectory"/>).  Rooted values are used
        /// as-is; relative values are resolved against
        /// <see cref="MSBuildProjectDirectory"/>.
        /// </summary>
        public string SourceDocumentDirPath { get; set; }

        /// <summary>
        /// The directory containing the project being built
        /// (<c>$(MSBuildProjectDirectory)</c>).  Used to resolve relative
        /// directory values and the default directories.
        /// </summary>
        [Required]
        public string MSBuildProjectDirectory { get; set; }

        /// <summary>
        /// The solution directory (<c>$(SolutionDir)</c>).  MSBuild sets
        /// this to the literal sentinel <c>*Undefined*</c> when not building
        /// from a solution; that sentinel and empty are treated as unset.
        /// </summary>
        public string SolutionDir { get; set; }

        /// <summary>
        /// Action to take when an unexpected tag is found.  One of
        /// <c>Accept</c>, <c>Warn</c>, or <c>Error</c> (case-insensitive).
        /// Defaults to <c>Error</c>.
        /// </summary>
        /// <remarks>
        /// Typed as a string rather than <see cref="UnexpectedTagActionEnum"/>
        /// because MSBuild resolves task parameter types via the host process;
        /// an enum defined in the task assembly cannot be resolved when the
        /// task assembly is loaded in its own assembly load context, which
        /// crashes MSBuild with a NullReferenceException.
        /// </remarks>
        /// <exception cref="ArgumentException">
        /// <paramref name="value"/> is not null, empty, or the name of a valid
        /// <see cref="UnexpectedTagActionEnum"/> member.
        /// </exception>
        public string UnexpectedTagAction {
            get => _unexpectedTagAction.ToString();
            set {
                if (string.IsNullOrWhiteSpace(value)) {
                    _unexpectedTagAction = UnexpectedTagActionEnum.Error;
                    return;
                }

                if (!Enum.TryParse<UnexpectedTagActionEnum>(value, true, out var parsed)) {
                    throw new ArgumentException(
                        $"'{value}' is not a valid value for {nameof(UnexpectedTagAction)}; must be one of 'Error', 'Warn', or 'Accept' (case-insensitive).",
                        nameof(UnexpectedTagAction));
                }

                _unexpectedTagAction = parsed;
            }
        }

        /// <summary>
        /// The namespaces to filter members by, when a header document's
        /// frontmatter does not specify its own namespaces.  Semicolon
        /// separated.  When empty, no namespace filtering is applied unless
        /// the frontmatter specifies namespaces.
        /// </summary>
        public ITaskItem[] Namespaces { get; set; }

        private UnexpectedTagActionEnum _unexpectedTagAction = UnexpectedTagActionEnum.Error;

        private const string UndefinedSolutionDir = "*Undefined*";

        /// <summary>
        /// Resolves a user-provided document directory.  Empty values return
        /// <paramref name="defaultDir"/>; rooted values are returned as-is;
        /// relative values are resolved against
        /// <paramref name="projectDirectory"/>.
        /// </summary>
        public static string ResolveDocumentDir(string userValue, string projectDirectory, string defaultDir) {
            if (string.IsNullOrWhiteSpace(userValue)) {
                return Path.GetFullPath(defaultDir);
            }

            var resolved = Path.IsPathRooted(userValue) ? userValue : Path.Combine(projectDirectory, userValue);
            return Path.GetFullPath(resolved);
        }

        /// <summary>
        /// The default target document directory: a <c>docs</c> directory
        /// under <paramref name="solutionDir"/> when it is set (and is not
        /// MSBuild's <c>*Undefined*</c> sentinel), otherwise a <c>docs</c>
        /// directory under the parent of <paramref name="projectDirectory"/>.
        /// </summary>
        public static string GetDefaultTargetDocumentDir(string projectDirectory, string solutionDir) {
            var docsRoot = string.IsNullOrWhiteSpace(solutionDir) || solutionDir == UndefinedSolutionDir
                ? Path.GetFullPath(Path.Combine(projectDirectory, ".."))
                : solutionDir;
            return Path.GetFullPath(Path.Combine(docsRoot, "docs"));
        }

        /// <summary>
        /// Runs the task as configured
        /// </summary>
        /// <returns>true if task has succeeded</returns>
        public override bool Execute() {
            if (InputXml.Length == 0) {
                Log.LogError($"{nameof(InputXml)} cannot be empty.");
                return false;
            }

            var sourceDocumentDir = ResolveDocumentDir(SourceDocumentDirPath, MSBuildProjectDirectory, MSBuildProjectDirectory);
            var targetDocumentDir = ResolveDocumentDir(
                TargetDocumentDirPath,
                MSBuildProjectDirectory,
                GetDefaultTargetDocumentDir(MSBuildProjectDirectory, SolutionDir));

            if (File.Exists(targetDocumentDir)) {
                Log.LogError($"{nameof(TargetDocumentDirPath)} must be a directory, not a file.");
                return false;
            }

            if (File.Exists(sourceDocumentDir)) {
                Log.LogError($"{nameof(SourceDocumentDirPath)} must be a directory, not a file.");
                return false;
            }

            if (!Directory.Exists(sourceDocumentDir)) {
                Log.LogError($"{nameof(SourceDocumentDirPath)} directory does not exist.");
                return false;
            }

            var markdownSourceDocuments = Directory.EnumerateFiles(sourceDocumentDir, "*.md")
                .Select(f => SourceDocument.Load(f))
                .ToList();
            var inputXmlPaths = InputXml.Select(item => item.ItemSpec).ToList();
            var defaultNamespaces = Namespaces == null
                ? null
                : Namespaces
                    .Select(item => item.ItemSpec)
                    .Where(item => !string.IsNullOrWhiteSpace(item))
                    .ToList();
            try {
                var warningLogger = new BuildMessageWarningLogger(Log);
                foreach (var group in MarkdownMerger.Plan(markdownSourceDocuments, inputXmlPaths)) {
                    MarkdownMerger.Write(group, targetDocumentDir, warningLogger, _unexpectedTagAction, defaultNamespaces);
                }
                return true;
            } catch (Exception ex) {
                LoggedException = ex;
                Log.LogErrorFromException(ex);
            }
            return false;
        }

        /// <summary>
        /// Load a markdown source document.  See <see cref="SourceDocument.Load"/>.
        /// </summary>
        public SourceDocument GetSourceDocument(string fileName) {
            return SourceDocument.Load(fileName);
        }

        /// <summary>
        /// Split a markdown file into its frontmatter and body.  See
        /// <see cref="SourceDocument.GetFileSections"/>.
        /// </summary>
        public static void GetFileSections(string filePath, out string frontmatterString, out string body) {
            SourceDocument.GetFileSections(filePath, out frontmatterString, out body);
        }

        /// <summary>
        /// for testing.  
        /// sets the exception for throw outside the catch
        /// </summary>
        public Exception LoggedException { get; set; }
    }
}
