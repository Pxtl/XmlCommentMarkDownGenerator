using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using Microsoft.Build.Framework;
using Microsoft.Build.Utilities;
using System.IO;
using System.Xml.Linq;
using System.Xml;
using YamlDotNet.Serialization;
using YamlDotNet.Serialization.NamingConventions;
using PxtlCa.XmlCommentMarkDownGenerator.MSBuild.Model;
using System.Text.RegularExpressions;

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
        /// DocumentationPath is the top level directory in which 
        /// generated markdown files are created.
        /// </summary>
        [Required]
        public ITaskItem TargetDocumentDirPath { get; set; }

        /// <summary>
        /// SourceDocumentDirPath is the top level directory in which to search
        /// for markdown header files.
        /// </summary>
        [Required]
        public ITaskItem SourceDocumentDirPath { get; set; }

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

        private UnexpectedTagActionEnum _unexpectedTagAction = UnexpectedTagActionEnum.Error;

        /// <summary>
        /// Runs the task as configured
        /// </summary>
        /// <returns>true if task has succeeded</returns>
        public override bool Execute() {
            if (InputXml.Length == 0) {
                Log.LogError($"{nameof(InputXml)} cannot be empty.");
                return false;
            }

            if (File.Exists(TargetDocumentDirPath.ItemSpec)) {
                Log.LogError($"{nameof(TargetDocumentDirPath)} must be a directory, not a file.");
                return false;
            }

            if (File.Exists(SourceDocumentDirPath.ItemSpec)) {
                Log.LogError($"{nameof(SourceDocumentDirPath)} must be a directory, not a file.");
                return false;
            }

            if (!Directory.Exists(SourceDocumentDirPath.ItemSpec)) {
                Log.LogError($"{nameof(SourceDocumentDirPath)} directory does not exist.");
                return false;
            }

            var markdownSourceDocuments = Directory.EnumerateFiles(SourceDocumentDirPath.ItemSpec, "*.md")
                .Select(f => GetSourceDocument(f))
                .ToList();

            //try for several sources of header data
            IEnumerable<TransformationInput> sourceDocumentsToExecute = null;
            //check for YAML-header files
            var sourceDocsWithYaml = markdownSourceDocuments.Where(doc =>
                doc.Frontmatter != null
            );
            if (sourceDocsWithYaml.Count() > 0) {
                sourceDocumentsToExecute = sourceDocsWithYaml.Select(src
                    => new TransformationInput() { SourceDocument = src, InputXml = InputXml }
                );
            }

            if (sourceDocumentsToExecute == null) {
                //try check Readme file
                var readmeSourceDocument = markdownSourceDocuments.SingleOrDefault(src =>
                    Path.GetFileName(src.FileName)
                        .Equals("README.md", StringComparison.OrdinalIgnoreCase)
                );
                if (readmeSourceDocument != null) {
                    sourceDocumentsToExecute = new[] {
                        new TransformationInput() { SourceDocument = readmeSourceDocument, InputXml = InputXml }
                    };
                }
            }

            if (sourceDocumentsToExecute == null) {
                //try check for filename match
                var matchedNameInputs = markdownSourceDocuments.Join(
                    InputXml,
                    src => Path.GetFileNameWithoutExtension(src.FileName),
                    xml => Path.GetFileNameWithoutExtension(xml.ItemSpec),
                    (src, xml) => new TransformationInput() { SourceDocument = src, InputXml = new[] { xml } }
                );
                if (matchedNameInputs.Count() > 0) {
                    sourceDocumentsToExecute = matchedNameInputs;
                }
            }

            if (sourceDocumentsToExecute == null) {
                //try create dummies source file, use matching name to xml file
                sourceDocumentsToExecute = InputXml.Select(xml => new TransformationInput() {
                    InputXml = new[] { xml },
                    SourceDocument = new SourceDocument() {
                        Body = string.Empty,
                        Frontmatter = null,
                        FileName = Path.GetFileNameWithoutExtension(xml.ItemSpec)
                    }
                });
            }

            try {
                GenerateFiles(sourceDocumentsToExecute);
                return true;
            } catch (Exception ex) {
                LoggedException = ex;
                Log.LogErrorFromException(ex);
            }
            return false;
        }

        /// <summary>
        /// Load a Markdown file and parse out its Yaml header if any, building a SourceDocument object
        /// </summary>
        /// <param name="fileName">A Markdown file with a PanDoc-style YAML header.</param>
        /// <returns>A SourceDocument object. Options is null </returns>
        public SourceDocument GetSourceDocument(string fileName) {
            GetFileSections(fileName, out string frontmatterString, out string body);
            return new SourceDocument() {
                Frontmatter = ReadFrontmatterFromString(frontmatterString),
                FileName = fileName,
                Body = body
            };
        }

        /// <summary>
        /// Use this to handle front matter in markdown files
        /// </summary>
        /// <param name="filePath">the path to the file</param>
        /// <param name="frontmatterString">the front matter found.  Empty string if missing or trivial.</param>
        /// <param name="body">the body of the source document</param>
        /// <returns>true if front matter indicator(s) are found</returns>
        public static void GetFileSections(string filePath, out string frontmatterString, out string body) {
            var lines = File.ReadLines(filePath);
            var firstLine = lines.FirstOrDefault() ?? string.Empty;
            var yamlLinesCount = 0;

            if (firstLine.StartsWith("---")) //yaml start
            {
                var yamlSB = new StringBuilder();
                yamlLinesCount = 1;
                foreach (var line in lines) {
                    if (line.StartsWith("---") && yamlLinesCount > 1) {
                        break;
                    }
                    yamlSB.AppendLine(line);
                    yamlLinesCount += 1;
                }

                frontmatterString = yamlSB.ToString();
            } else {
                frontmatterString = string.Empty;
            }
            body = String.Join(Environment.NewLine, lines.Skip(yamlLinesCount));
        }

        private static readonly Regex EmptyFrontMatterRegex
            = new Regex(@"^---\s*$");
        private YamlFrontmatter ReadFrontmatterFromString(string frontMatter) {
            //HACK: Yaml deserializer considers a simple ---\r\n\ to *not* be a valid YAML doc.
            //we want to consider that a valid YAML doc.
            if (EmptyFrontMatterRegex.IsMatch(frontMatter)) {
                return new YamlFrontmatter();
            }

            var input = new StringReader(frontMatter);
            var deserializer = new DeserializerBuilder()
                .WithNamingConvention(HyphenatedNamingConvention.Instance)
                .IgnoreUnmatchedProperties()
                .Build();
            var options = deserializer.Deserialize<YamlFrontmatter>(input);
            return options;
        }

        /// <summary>
        /// for testing.  
        /// sets the exception for throw outside the catch
        /// </summary>
        public Exception LoggedException { get; set; }

        private void GenerateFiles(IEnumerable<TransformationInput> inputs) {
            var groupedInputs = inputs.GroupBy(input => input.RelativeOutputPath, StringComparer.OrdinalIgnoreCase);

            foreach (var inputGroup in groupedInputs) {
                var relativeOutputPath = inputGroup.Key;
                var fullOutputPath = Path.Combine(TargetDocumentDirPath.ItemSpec, relativeOutputPath);
                Directory.CreateDirectory(Path.GetDirectoryName(fullOutputPath));

                var inputsForOutput = inputGroup.OrderBy(i => i.MergeSequence, CrudeNaturalSort.Instance);
                using (var sw = new StreamWriter(fullOutputPath)) {
                    foreach (var input in inputsForOutput) {
                        sw.WriteLine(input.SourceDocument.Body);
                        foreach (var inputXml in input.InputXml) {
                            var context = new ConversionContext() {
                                AssemblyName = Path.GetFileNameWithoutExtension(inputXml.ItemSpec),
                                UnexpectedTagAction = _unexpectedTagAction,
                                WarningLogger = new BuildMessageWarningLogger(Log)
                            };

                            using (var sr = new StreamReader(inputXml.ItemSpec)) {
                                var xml = sr.ReadToEnd();
                                var doc = XmlToMarkdown.ParsePreservingWhitespace(xml);
                                var md = doc.Root.ToMarkDown(context);
                                sw.WriteLine(md);
                            }
                        }
                    }
                }
            }
        }
    }
}
