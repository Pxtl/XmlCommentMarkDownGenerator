using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace PxtlCa.XmlCommentMarkDownGenerator {
    /// <summary>
    /// Helper internal class for the Node conversion
    /// </summary>
    public record class ConversionContext {
        /// <summary>
        /// Warning log writer.  Throws exceptions if null.
        /// </summary>
        public IWarningLogger WarningLogger { get; init; }
        /// <summary>
        /// The name of the assembly the current object is defined within.  Must
        /// be set before passing this context to the xml object's processor.
        /// </summary>
        public string AssemblyName { get; init; }
        /// <summary>
        /// What to do if an unexpected XML tag is found.
        /// </summary>
        public UnexpectedTagActionEnum UnexpectedTagAction { get; init; } = UnexpectedTagActionEnum.Error;
    }
}
