using System;
using System.Collections.Generic;
using System.Linq;
using System.Reflection;
using System.Text;
using YamlDotNet.Serialization;
using YamlDotNet.Serialization.NamingConventions;

namespace PxtlCa.XmlCommentMarkDownGenerator {
    /// <summary>
    /// Generates the JSON/YAML schema for <see cref="YamlFrontmatter"/>,
    /// reflected from its <see cref="YamlMemberAttribute"/> properties.
    /// </summary>
    public static class YamlFrontmatterSchema {
        /// <summary>
        /// The schema as a JSON document.
        /// </summary>
        public static string GetJsonSchema() {
            var sb = new StringBuilder();
            sb.AppendLine("{");
            sb.AppendLine("  \"$schema\": \"https://json-schema.org/draft/2020-12/schema\",");
            sb.AppendLine("  \"title\": \"YamlFrontmatter\",");
            sb.AppendLine("  \"description\": \"Schema for the YAML frontmatter of xmldocdowner markdown header documents.\",");
            sb.AppendLine("  \"type\": \"object\",");
            sb.AppendLine("  \"properties\": {");
            foreach (var prop in GetProperties()) {
                sb.AppendLine($"    \"{prop.Name}\": {{");
                sb.AppendLine($"      \"type\": \"{prop.Type}\",");
                sb.AppendLine($"      \"description\": \"{prop.Description}\"");
                sb.Append(prop.IsLast ? "    }" : "    },");
                sb.AppendLine();
            }
            sb.AppendLine("  }");
            sb.AppendLine("}");
            return sb.ToString();
        }

        /// <summary>
        /// The schema as a YAML document.
        /// </summary>
        public static string GetYamlSchema() {
            var sb = new StringBuilder();
            sb.AppendLine("$schema: \"https://json-schema.org/draft/2020-12/schema\"");
            sb.AppendLine("title: \"YamlFrontmatter\"");
            sb.AppendLine("description: \"Schema for the YAML frontmatter of xmldocdowner markdown header documents.\"");
            sb.AppendLine("type: \"object\"");
            sb.AppendLine("properties:");
            foreach (var prop in GetProperties()) {
                sb.AppendLine($"  {prop.Name}:");
                sb.AppendLine($"    type: \"{prop.Type}\"");
                sb.AppendLine($"    description: \"{prop.Description}\"");
            }
            return sb.ToString();
        }

        static readonly Dictionary<string, string> Descriptions = new() {
            ["UnexpectedTagAction"] = "Action to take when an unexpected xml tag is found: Error, Warn, or Accept (case-insensitive).  Defaults to Error.",
            ["MergeSequence"] = "Order in which this header document is merged when multiple documents target the same output file.  Ordered with a natural (numeric) sort.",
            ["AssemblyNames"] = "Comma-separated list of assembly names (input xml file names without extension).  When non-empty, this header applies only to input xml files whose name is in the list.",
            ["Namespaces"] = "Comma-separated list of namespaces.  When non-empty, only members from the listed namespaces are included in the generated markdown.",
            ["OutputFilePath"] = "Path of the generated output file, relative to the target document directory.  Defaults to the header document file name with a .md extension.",
        };

        static List<(string Name, string Type, string Description, bool IsLast)> GetProperties() {
            var namingConvention = HyphenatedNamingConvention.Instance;
            var props = typeof(YamlFrontmatter)
                .GetProperties(BindingFlags.Public | BindingFlags.Instance)
                .Where(p => p.GetCustomAttribute<YamlMemberAttribute>() != null)
                .Select(p => {
                    var attr = (YamlMemberAttribute)p.GetCustomAttribute<YamlMemberAttribute>();
                    var name = namingConvention.Apply(attr.Alias);
                    var type = p.PropertyType == typeof(string) ? "string" : p.PropertyType == typeof(int) ? "integer" : "string";
                    var description = Descriptions[p.Name];
                    return (Name: name, Type: type, Description: description, IsLast: false);
                })
                .OrderBy(p => p.Name)
                .ToList();
            if (props.Count > 0) {
                var last = props[props.Count - 1];
                props[props.Count - 1] = (last.Name, last.Type, last.Description, true);
            }
            return props;
        }
    }
}
