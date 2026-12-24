using System;
using System.Collections.Generic;
using System.Linq;
using Newtonsoft.Json;
using Newtonsoft.Json.Linq;
using Newtonsoft.Json.Schema;
using Newtonsoft.Json.Schema.Generation;
using YamlDotNet.Serialization;
using YamlDotNet.Serialization.NamingConventions;

namespace PxtlCa.XmlCommentMarkDownGenerator {
    /// <summary>
    /// Generates the JSON/YAML schema for <see cref="YamlFrontmatter"/>.
    /// The schema structure is generated from the class by
    /// <see cref="JSchemaGenerator"/>; only the property key names,
    /// descriptions, and document metadata are adjusted here.
    /// </summary>
    public static class YamlFrontmatterSchema {
        private const string SchemaId = "https://json-schema.org/draft/2020-12/schema";

        /// <summary>
        /// Properties of <see cref="YamlFrontmatter"/> that are not read
        /// from the frontmatter itself and so are not part of the schema.
        /// </summary>
        private static readonly string[] IgnoredProperties = {
            nameof(YamlFrontmatter.UnexpectedTagActionAsEnum),
        };

        private static readonly Dictionary<string, string> Descriptions = new() {
            ["AssemblyNames"] = "List of assembly names (input xml file names without extension).  When non-empty, this header applies only to input xml files whose name is in the list.",
            ["MergeSequence"] = "Order in which this header document is merged when multiple documents target the same output file.  Ordered with a natural (numeric) sort.",
            ["Namespaces"] = "List of namespaces.  When non-empty, only members from the listed namespaces are included in the generated markdown.",
            ["OutputFilePath"] = "Path of the generated output file, relative to the target document directory.  Defaults to the header document file name with a .md extension.",
            ["UnexpectedTagAction"] = "Action to take when an unexpected xml tag is found: Error, Warn, or Accept (case-insensitive).  Defaults to Error.",
        };

        /// <summary>
        /// The schema as a JSON document.
        /// </summary>
        public static string GetJsonSchema() {
            return SchemaToken().ToString(Formatting.Indented);
        }

        /// <summary>
        /// The schema as a YAML document.
        /// </summary>
        public static string GetYamlSchema() {
            return new SerializerBuilder().Build().Serialize(ToPlainObject(SchemaToken()));
        }

        /// <summary>
        /// Converts a <see cref="JToken"/> to plain .NET objects (dictionaries,
        /// lists, strings) suitable for serialization by YamlDotNet.
        /// </summary>
        private static object ToPlainObject(JToken token) {
            switch (token.Type) {
                case JTokenType.Object:
                    var dictionary = new Dictionary<string, object>();
                    foreach (var property in ((JObject)token).Properties()) {
                        dictionary[property.Name] = ToPlainObject(property.Value);
                    }
                    return dictionary;
                case JTokenType.Array:
                    var list = new List<object>();
                    foreach (var item in (JArray)token) {
                        list.Add(ToPlainObject(item));
                    }
                    return list;
                case JTokenType.String:
                    return token.ToString();
                case JTokenType.Null:
                    return null;
                default:
                    return token.ToString();
            }
        }

        private static JToken SchemaToken() {
            var namingConvention = HyphenatedNamingConvention.Instance;
            var generator = new JSchemaGenerator { DefaultRequired = Required.Default };
            var schema = generator.Generate(typeof(YamlFrontmatter));
            var obj = (JObject)JToken.FromObject(schema);
            var properties = (JObject)obj["properties"];
            var renamed = new JObject();
            foreach (var prop in properties.Properties()
                    .Where(p => !IgnoredProperties.Contains(p.Name))
                    .OrderBy(p => namingConvention.Apply(p.Name), StringComparer.Ordinal)) {
                var value = (JObject)prop.Value;
                if (Descriptions.TryGetValue(prop.Name, out var description)) {
                    value["description"] = description;
                }
                renamed[namingConvention.Apply(prop.Name)] = value;
            }
            obj["properties"] = renamed;
            obj["$schema"] = SchemaId;
            obj["title"] = "YamlFrontmatter";
            obj["description"] = "Schema for the YAML frontmatter of xmldocdowner markdown header documents.";
            return obj;
        }
    }
}
