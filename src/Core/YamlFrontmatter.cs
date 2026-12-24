using System;
using System.Collections.Generic;
using System.Linq;
using YamlDotNet.Serialization;

namespace PxtlCa.XmlCommentMarkDownGenerator {
    /// <summary>
    /// The options to be deserialized from the frontmatter found at the start
    /// of a markdown header document.
    /// </summary>
    public class YamlFrontmatter {
        [YamlMember(Alias = nameof(UnexpectedTagAction), ApplyNamingConventions = true)]
        public string UnexpectedTagAction { get; set; }

        [YamlMember(Alias = nameof(MergeSequence), ApplyNamingConventions = true)]
        public int MergeSequence { get; set; }

        /// <summary>
        /// Comma-separated list of assembly names (input xml file names without
        /// extension).  When non-empty, this header document applies only to
        /// input xml files whose name is in the list.
        /// </summary>
        [YamlMember(Alias = nameof(AssemblyNames), ApplyNamingConventions = true)]
        public string AssemblyNames { get; set; }

        /// <summary>
        /// Comma-separated list of namespaces.  When non-empty, only members
        /// from the listed namespaces are included in the generated markdown.
        /// </summary>
        [YamlMember(Alias = nameof(Namespaces), ApplyNamingConventions = true)]
        public string Namespaces { get; set; }

        /// <summary>
        /// The path of the output file for this header document, relative to
        /// the target document directory.
        /// </summary>
        [YamlMember(Alias = nameof(OutputFilePath), ApplyNamingConventions = true)]
        public string OutputFilePath { get; set; }

        /// <summary>
        /// The parsed <see cref="UnexpectedTagAction"/>, or null when the
        /// frontmatter did not specify one (in which case the caller's
        /// default applies).
        /// </summary>
        [YamlIgnore]
        public UnexpectedTagActionEnum? UnexpectedTagActionAsEnum {
            get {
                if (string.IsNullOrWhiteSpace(UnexpectedTagAction)) {
                    return null;
                }
                if (Enum.TryParse<UnexpectedTagActionEnum>(UnexpectedTagAction, true,
                        out UnexpectedTagActionEnum result)) {
                    return result;
                }
                throw new ArgumentException($"invalid {nameof(UnexpectedTagAction)} value: '{UnexpectedTagAction}'", nameof(UnexpectedTagAction));
            }
        }

        [YamlIgnore]
        public IReadOnlyList<string> AssemblyNameList {
            get { return SplitCsv(AssemblyNames); }
        }

        [YamlIgnore]
        public IReadOnlyList<string> NamespaceList {
            get { return SplitCsv(Namespaces); }
        }

        /// <summary>
        /// true when this header document applies to the given assembly name.
        /// An empty <see cref="AssemblyNames"/> applies to all assemblies.
        /// </summary>
        public bool MatchesAssemblyName(string assemblyName) {
            var names = AssemblyNameList;
            return names.Count == 0 || names.Contains(assemblyName);
        }

        /// <summary>
        /// Splits a comma-separated list value into trimmed, non-empty items.
        /// </summary>
        internal static List<string> SplitCsv(string value) {
            return (value ?? string.Empty)
                .Split(',')
                .Select(s => s.Trim())
                .Where(s => s.Length > 0)
                .ToList();
        }
    }
}
