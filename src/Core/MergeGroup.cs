using System.Collections.Generic;

namespace PxtlCa.XmlCommentMarkDownGenerator {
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
}
