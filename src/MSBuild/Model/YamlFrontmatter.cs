using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using YamlDotNet.Serialization;

namespace PxtlCa.XmlCommentMarkDownGenerator.MSBuild.Model {
    /// <summary>
    /// The options to be deserialized from the front matter found at the start
    /// of an md merge doc.
    /// </summary>
    public class YamlFrontmatter {
        [YamlMember(Alias = nameof(UnexpectedTagAction), ApplyNamingConventions = true)]
        public string UnexpectedTagAction { get; set; }

        [YamlMember(Alias = nameof(MergeSequence), ApplyNamingConventions = true)]
        public int MergeSequence { get; set; }

        //[YamlMember(Alias = nameof(AssemblyNames), ApplyNamingConventions = false)]
        //public string AssemblyNames { get; set; }

        [YamlIgnore]
        public UnexpectedTagActionEnum UnexpectedTagActionAsEnum {
            get {
                if (Enum.TryParse<UnexpectedTagActionEnum>(UnexpectedTagAction, true,
                        out UnexpectedTagActionEnum result)) {
                    return result;
                } else {
                    return UnexpectedTagActionEnum.Error;
                }
            }
        }

        //[YamlMember(Alias = "Namespaces", ApplyNamingConventions = false)]
        //public string Namespaces { get; set; }

        /// <summary>
        /// Path relative to output dir to place the file that was constructed
        /// from this base doc.
        /// </summary>
        [YamlMember(Alias = nameof(OutputFilePath), ApplyNamingConventions = true)]
        public string OutputFilePath { get; set; }
    }
}
