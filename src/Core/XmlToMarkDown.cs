using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text.RegularExpressions;
using System.Xml;
using System.Xml.Linq;

namespace PxtlCa.XmlCommentMarkDownGenerator {
    public static class XmlToMarkdown {
        public static string ToMarkDown(this string s) {
            return s.ToMarkDown(new ConversionContext {
                UnexpectedTagAction = UnexpectedTagActionEnum.Error,
                WarningLogger = new TextWriterWarningLogger(Console.Error)
            });
        }

        public static string ToMarkDown(this string s, ConversionContext context) {
            var xdoc = ParsePreservingWhitespace(s);
            return xdoc
                .ToMarkDown(context)
                .RemoveRedundantLineBreaks();
        }

        public static string ToMarkDown(this Stream s) {
            var xdoc = ParsePreservingWhitespace(s);
            return xdoc
                .ToMarkDown(new ConversionContext { UnexpectedTagAction = UnexpectedTagActionEnum.Error, WarningLogger = new TextWriterWarningLogger(Console.Error) })
                .RemoveRedundantLineBreaks();
        }

        /// <summary>
        /// Parses XML with <see cref="LoadOptions.PreserveWhitespace"/>: whitespace-only text
        /// nodes are kept so the HTML-style whitespace collapsing in <see cref="ToMarkDown"/>
        /// runs instead of the parser silently dropping them.
        /// </summary>
        public static XDocument ParsePreservingWhitespace(string xml) {
            return XDocument.Parse(xml, LoadOptions.PreserveWhitespace);
        }

        /// <summary>
        /// Stream overload of <see cref="ParsePreservingWhitespace(string)"/>.
        /// </summary>
        public static XDocument ParsePreservingWhitespace(Stream xml) {
            return XDocument.Load(xml, LoadOptions.PreserveWhitespace);
        }

        /// <summary>
        /// Read an xml documentation file, optionally filter its members by
        /// namespace, and convert it to markdown.
        /// </summary>
        public static string ToMarkDown(string xmlPath, ConversionContext context, IEnumerable<string> namespaces = null) {
            var xml = File.ReadAllText(xmlPath);
            var doc = ParsePreservingWhitespace(xml);
            FilterMembersByNamespace(doc, namespaces);
            return doc.Root.ToMarkDown(context);
        }

        /// <summary>
        /// Remove <c>member</c> elements whose namespace is not in
        /// <paramref name="namespaces"/>.  A null or empty list leaves the
        /// document unchanged.
        /// </summary>
        public static void FilterMembersByNamespace(XDocument doc, IEnumerable<string> namespaces) {
            if (namespaces == null) {
                return;
            }
            var set = new HashSet<string>(namespaces, StringComparer.Ordinal);
            if (set.Count == 0) {
                return;
            }
            foreach (var member in doc.Descendants("member").ToList()) {
                var name = member.Attribute("name")?.Value;
                if (name == null || set.Contains(GetMemberNamespace(name))) {
                    continue;
                }
                member.Remove();
            }
        }

        /// <summary>
        /// The namespace portion of an xml documentation member name
        /// (eg. "M:NS.Type.M(int)" -&gt; "NS").  Members with no namespace
        /// return the empty string.
        /// </summary>
        public static string GetMemberNamespace(string xmlDocMemberName) {
            var body = xmlDocMemberName;
            var colon = body.IndexOf(':');
            if (colon >= 0) {
                body = body.Substring(colon + 1);
            }
            var dot = body.IndexOf('.');
            return dot >= 0 ? body.Substring(0, dot) : string.Empty;
        }

        private static Dictionary<string, string> _MemberNamePrefixDict = new Dictionary<string, string>(StringComparer.OrdinalIgnoreCase) {
            ["F:"] = "Field",
            ["P:"] = "Property",
            ["T:"] = "Type",
            ["E:"] = "Event",
            ["M:"] = "Method",
        };

        /// <summary>
        /// Write out the given XML Node as Markdown. Recursive function used internally.
        /// </summary>
        /// <param name="node">The xml node to write out.</param>
        /// <param name="ConversionContext">The Conversion Context that will be passed around and manipulated over the course of the translation.</param>
        /// <returns>The converted markdown text.</returns>
        public static string ToMarkDown(this XNode node, ConversionContext context) {
            if (node is XDocument) {
                node = ((XDocument)node).Root;
            }

            string name;
            if (node.NodeType == XmlNodeType.Element) {
                var el = (XElement)node;
                name = el.Name.LocalName;
                if (name == "member") {
                    string expandedName = null;
                    if (!_MemberNamePrefixDict.TryGetValue(el.Attribute("name").Value.Substring(0, 2), out expandedName)) {
                        expandedName = "none";
                    }
                    name = expandedName.ToLowerInvariant();
                }
                if (name == "see") {
                    var anchor = el.Attribute("cref") != null && el.Attribute("cref").Value.StartsWith("!:#");
                    name = anchor ? "seeAnchor" : "seePage";
                }
                //treat first param/typeparam separately to add table headers.
                //When a table of either kind precedes it, open the new table on
                //a blank line so the tables do not merge into one malformed table.
                if (name == "param" || name == "typeparam") {
                    var prevSiblingName = node
                        .ElementsBeforeSelf()
                        .LastOrDefault()
                        ?.Name
                        ?.LocalName;
                    if (prevSiblingName != name) {
                        name = (prevSiblingName == "param" || prevSiblingName == "typeparam")
                            ? "firstparamAfterTable"
                            : "firstparam";
                    }
                }

                try {
                    var vals = TagRenderer.Dict[name].ValueExtractor(el, context).ToArray();
                    return string.Format(TagRenderer.Dict[name].FormatString, args: vals);
                } catch (KeyNotFoundException ex) {
                    var lineInfo = (IXmlLineInfo)node;
                    switch (context.UnexpectedTagAction) {
                        case UnexpectedTagActionEnum.Error:
                            throw new XmlException($@"Unknown element type ""{name}""", ex, lineInfo.LineNumber, lineInfo.LinePosition);
                        case UnexpectedTagActionEnum.Warn:
                            context.WarningLogger.LogWarning($@"Unknown element type ""{name}"" on line {lineInfo.LineNumber}, pos {lineInfo.LinePosition}");
                            break;
                        case UnexpectedTagActionEnum.Accept:
                            //do nothing;
                            break;
                        default:
                            throw new InvalidOperationException($"Unexpected {nameof(UnexpectedTagActionEnum)}");
                    }
                }
            }


            if (node.NodeType == XmlNodeType.Text) {
                //XML/HTML-style whitespace collapsing, done at the XML level (before any
                //markdown is produced): runs of whitespace collapse to a single space, and
                //whitespace at block boundaries is dropped. Whitespace between inline
                //elements is kept as a single space. Markdown whitespace in the output
                //therefore only ever comes from explicit tags (br, para) and the structural
                //format strings.
                var value = ((XText)node).Value;
                var prev = node.PreviousNode;
                var next = node.NextNode;
                var prevAsBlock = prev == null ? IsBlockElement(node.Parent) : IsBlockElement(prev);
                var nextAsBlock = next == null ? IsBlockElement(node.Parent) : IsBlockElement(next);
                var collapsed = _WhitespaceRegex.Replace(value, " ");
                var content = collapsed.Trim();
                if (content.Length == 0) {
                    return prevAsBlock || nextAsBlock ? "" : " ";
                }
                var keepLeading = !prevAsBlock && collapsed[0] == ' ';
                var keepTrailing = !nextAsBlock && collapsed[collapsed.Length - 1] == ' ';
                return (keepLeading ? " " : "") + content + (keepTrailing ? " " : "");
            }

            return "";
        }

        /// <summary>
        /// Raw element names whose rendering carries its own line structure (block-level in
        /// HTML terms). Whitespace adjacent to these is dropped; anything else (c, see,
        /// paramref, typeparamref, br, and unknown tags) is inline and keeps a single space.
        /// </summary>
        static readonly HashSet<string> _BlockElementNames = new HashSet<string>(StringComparer.Ordinal) {
            "doc", "assembly", "members", "member", "name",
            "summary", "value", "remarks", "example", "para", "code",
            "exception", "returns", "param", "typeparam", "seealso",
        };

        static bool IsBlockElement(XNode node) {
            return node is XElement el && _BlockElementNames.Contains(el.Name.LocalName);
        }

        private static readonly Regex _PrefixReplacerRegex = new Regex(@"(^[A-Z]\:)");

        internal static string[] ExtractNameAndBodyFromMember(XElement node, ConversionContext context) {
            var newName = Regex.Replace(node.Attribute("name").Value, $@":{Regex.Escape(context.AssemblyName)}\.", ":"); //remove leading namespace if it matches the assembly name
            //TODO: do same for function parameters
            newName = _PrefixReplacerRegex.Replace(newName, match => _MemberNamePrefixDict[match.Value] + " "); //expand prefixes into more verbose words for member.
            return new[]
               {
                    newName,
                    node.Nodes().ToMarkDown(context)
                };
        }

        internal static string[] ExtractNameAndBody(string att, XElement node, ConversionContext context) {
            return new[]
               {
                    node.Attribute(att)?.Value,
                    node.Nodes().ToMarkDown(context)
                };
        }

        internal static string ToMarkDown(this IEnumerable<XNode> es, ConversionContext context) {
            return es.Aggregate("", (current, x) => current + x.ToMarkDown(context));
        }

        internal static string ToCodeBlock(this string s) {
            var lines = s.Split(new char[] { '\n' }, StringSplitOptions.RemoveEmptyEntries);
            var blank = lines[0].TakeWhile(x => x == ' ').Count() - 4;
            return string.Join("\n", lines.Select(x => new string(x.SkipWhile((y, i) => i < blank).ToArray()))).TrimEnd();
        }

        private static readonly Regex _WhitespaceRegex = new(@"\s+", RegexOptions.Compiled);

        /// <summary>
        /// Collapses runs of redundant blank lines produced by adjacent block format strings
        /// (e.g. summary's trailing newline run into remarks' leading one) to a single blank
        /// line. Safe for br ("  \n") and para ("\n\n") output: it only touches runs of three
        /// or more newlines.
        /// </summary>
        static string RemoveRedundantLineBreaks(this string s) {
            return Regex.Replace(s, @"\n\n\n+", "\n\n");
        }
    }
}
