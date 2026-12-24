using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;

namespace PxtlCa.XmlCommentMarkDownGenerator {
    /// <summary>
    /// A header document paired with the input xml files it applies to.
    /// </summary>
    public class MergeEntry {
        /// <summary>
        /// The markdown header document.
        /// </summary>
        public SourceDocument Header { get; set; }

        /// <summary>
        /// The input xml file paths this header applies to.
        /// </summary>
        public IReadOnlyList<string> XmlPaths { get; set; }
    }

    /// <summary>
    /// The header documents merged into a single output file, in merge order.
    /// </summary>
    public class MergeGroup {
        /// <summary>
        /// Path of the output file, relative to the target document directory.
        /// </summary>
        public string RelativeOutputPath { get; set; }

        /// <summary>
        /// The header documents merged into this output file, in order.
        /// </summary>
        public IReadOnlyList<MergeEntry> Entries { get; set; }
    }

    /// <summary>
    /// Plans and writes markdown merge output: markdown header documents
    /// merged with markdown generated from xml documentation files.
    /// </summary>
    public static class MarkdownMerger {
        /// <summary>
        /// Decide which header documents apply to which input xml files, and
        /// group the results by output file.
        /// </summary>
        /// <param name="sourceDocuments">the markdown header documents</param>
        /// <param name="inputXmlPaths">the input xml documentation file paths</param>
        /// <returns>merge groups, one per output file</returns>
        public static List<MergeGroup> Plan(
            IEnumerable<SourceDocument> sourceDocuments,
            IEnumerable<string> inputXmlPaths) {
            var docs = sourceDocuments.ToList();
            var xmls = inputXmlPaths.ToList();
            var entries = new List<MergeEntry>();

            //check for YAML-header files
            var sourceDocsWithYaml = docs.Where(doc => doc.Frontmatter != null).ToList();
            if (sourceDocsWithYaml.Count > 0) {
                foreach (var src in sourceDocsWithYaml) {
                    var matched = xmls
                        .Where(xml => src.Frontmatter.MatchesAssemblyName(Path.GetFileNameWithoutExtension(xml)))
                        .ToList();
                    if (matched.Count > 0) {
                        entries.Add(new MergeEntry { Header = src, XmlPaths = matched });
                    }
                }
            } else {
                //try check Readme file
                var readmeSourceDocument = docs.SingleOrDefault(src =>
                    string.Equals(Path.GetFileName(src.FileName), "README.md", StringComparison.OrdinalIgnoreCase)
                );
                if (readmeSourceDocument != null) {
                    entries.Add(new MergeEntry { Header = readmeSourceDocument, XmlPaths = xmls });
                } else {
                    //try check for filename match
                    var matchedNameInputs = docs.Join(
                        xmls,
                        src => Path.GetFileNameWithoutExtension(src.FileName),
                        xml => Path.GetFileNameWithoutExtension(xml),
                        (src, xml) => new MergeEntry { Header = src, XmlPaths = new[] { xml } }
                    ).ToList();
                    if (matchedNameInputs.Count > 0) {
                        entries = matchedNameInputs;
                    } else {
                        //try create dummy source files, use matching name to xml file
                        entries = xmls.Select(xml => new MergeEntry {
                            Header = new SourceDocument() {
                                Body = string.Empty,
                                Frontmatter = null,
                                FileName = Path.GetFileNameWithoutExtension(xml)
                            },
                            XmlPaths = new[] { xml }
                        }).ToList();
                    }
                }
            }

            return entries
                .GroupBy(entry => entry.Header.RelativeOutputPath, StringComparer.OrdinalIgnoreCase)
                .Select(group => new MergeGroup {
                    RelativeOutputPath = group.Key,
                    Entries = group
                        .OrderBy(entry => entry.Header.MergeSequence, CrudeNaturalSort.Instance)
                        .ToList()
                })
                .ToList();
        }

        /// <summary>
        /// Write one merge group's output file under
        /// <paramref name="targetDocumentDir"/>.
        /// </summary>
        public static void Write(
            MergeGroup group,
            string targetDocumentDir,
            IWarningLogger warningLogger,
            UnexpectedTagActionEnum defaultUnexpectedTagAction) {
            var fullOutputPath = Path.Combine(targetDocumentDir, group.RelativeOutputPath);
            Directory.CreateDirectory(Path.GetDirectoryName(fullOutputPath));

            using (var sw = new StreamWriter(fullOutputPath)) {
                foreach (var entry in group.Entries) {
                    sw.WriteLine(entry.Header.Body);
                    foreach (var xmlPath in entry.XmlPaths) {
                        var context = new ConversionContext() {
                            AssemblyName = Path.GetFileNameWithoutExtension(xmlPath),
                            UnexpectedTagAction = entry.Header.Frontmatter?.UnexpectedTagActionAsEnum ?? defaultUnexpectedTagAction,
                            WarningLogger = warningLogger
                        };
                        sw.WriteLine(XmlToMarkdown.RenderXmlFile(xmlPath, context, entry.Header.NamespaceFilter));
                    }
                }
            }
        }
    }
}
