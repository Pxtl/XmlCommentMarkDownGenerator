using System.Collections.Generic;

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
}
