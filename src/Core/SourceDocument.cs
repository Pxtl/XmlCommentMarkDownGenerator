using System;
using System.IO;
using System.Linq;
using System.Text;
using System.Text.RegularExpressions;
using YamlDotNet.Serialization;
using YamlDotNet.Serialization.NamingConventions;

namespace PxtlCa.XmlCommentMarkDownGenerator {
    /// <summary>
    /// A markdown header document: an optional YAML frontmatter block plus a
    /// markdown body.
    /// </summary>
    public class SourceDocument {
        /// <summary>
        /// The parsed YAML frontmatter, or null when the file has none.
        /// </summary>
        public YamlFrontmatter Frontmatter { get; set; }

        /// <summary>
        /// The path the document was loaded from, or a bare file name for
        /// synthetic (dummy) documents.
        /// </summary>
        public string FileName { get; set; }

        /// <summary>
        /// The markdown body that follows the frontmatter.
        /// </summary>
        public string Body { get; set; }

        /// <summary>
        /// Path of the output file for this document, relative to the target
        /// document directory.  Defaults to the document file name with a .md
        /// extension.
        /// </summary>
        public string RelativeOutputPath {
            get {
                return this.Frontmatter?.OutputFilePath
                    ?? $"{Path.GetFileNameWithoutExtension(this.FileName)}.md";
            }
        }

        /// <summary>
        /// The merge sequence for this document, used to order documents that
        /// target the same output file.
        /// </summary>
        public string MergeSequence {
            get {
                return (this.Frontmatter == null)
                    ? Path.GetFileName(this.RelativeOutputPath)
                    : Convert.ToString(this.Frontmatter.MergeSequence);
            }
        }

        /// <summary>
        /// The namespace filter for this document, or null when no namespace
        /// filtering applies.
        /// </summary>
        public IEnumerable<string> NamespaceFilter {
            get {
                var list = this.Frontmatter?.NamespaceList;
                return list == null || list.Count == 0 ? null : list;
            }
        }

        /// <summary>
        /// Load a markdown file, splitting its YAML frontmatter (if any) from
        /// its body.
        /// </summary>
        public static SourceDocument Load(string fileName) {
            GetFileSections(fileName, out string frontmatterString, out string body);
            return new SourceDocument() {
                Frontmatter = ReadFrontmatterFromString(frontmatterString),
                FileName = fileName,
                Body = body
            };
        }

        /// <summary>
        /// Split a markdown file into its frontmatter and body.
        /// </summary>
        /// <param name="filePath">the path to the file</param>
        /// <param name="frontmatterString">the frontmatter found.  Empty string when the file has no frontmatter.</param>
        /// <param name="body">the body of the source document</param>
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

        /// <summary>
        /// Parse a frontmatter string into a <see cref="YamlFrontmatter"/>.
        /// Returns null when the string is empty (no frontmatter was present).
        /// </summary>
        public static YamlFrontmatter ReadFrontmatterFromString(string frontMatter) {
            //Yaml frontmatter may or may not include its closing --- line.
            //The YamlDotNet deserializer treats a second --- as a new
            //document and throws, so strip it before deserializing.
            var lines = frontMatter.Replace("\r\n", "\n").Split('\n');
            for (var i = 1; i < lines.Length; i++) {
                if (lines[i].Trim() == "---") {
                    lines = lines.Take(i).ToArray();
                    break;
                }
            }
            var stripped = string.Join("\n", lines);

            //HACK: Yaml deserializer considers a simple ---\r\n to *not* be a valid YAML doc.
            //we want to consider that a valid YAML doc.
            if (EmptyFrontMatterRegex.IsMatch(stripped)) {
                return new YamlFrontmatter();
            }

            var input = new StringReader(stripped);
            var deserializer = new DeserializerBuilder()
                .WithNamingConvention(HyphenatedNamingConvention.Instance)
                .IgnoreUnmatchedProperties()
                .Build();
            return deserializer.Deserialize<YamlFrontmatter>(input);
        }
    }
}
