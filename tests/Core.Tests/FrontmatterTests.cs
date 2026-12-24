using PxtlCa.XmlCommentMarkDownGenerator;
using PxtlCa.XmlCommentMarkDownGenerator.Testing.Lib;
using Xunit;

namespace PxtlCa.XmlCommentMarkDownGenerator.Core.Tests;

/// <summary>
/// Unit tests for the YAML frontmatter model, markdown header document
/// loading, and the generated frontmatter schemas.
/// </summary>
public class FrontmatterTests {
    [Fact]
    public void Frontmatter_ParsesHyphenatedKeys() {
        var fm = SourceDocument.ReadFrontmatterFromString("""
            ---
            unexpected-tag-action: warn
            merge-sequence: 5
            assembly-names:
              - Foo
              - Bar
            namespaces:
              - NS1
              - NS2
            output-file-path: sub/out.md
            ---
            """);

        Assert.NotNull(fm);
        Assert.Equal(UnexpectedTagActionEnum.Warn, fm.UnexpectedTagActionAsEnum);
        Assert.Equal(5, fm.MergeSequence);
        Assert.Equal(new[] { "Foo", "Bar" }, fm.AssemblyNames);
        Assert.Equal(new[] { "NS1", "NS2" }, fm.Namespaces);
        Assert.Equal("sub/out.md", fm.OutputFilePath);
    }

    [Fact]
    public void Frontmatter_UnexpectedTagAction_Unspecified_IsNull() {
        var fm = SourceDocument.ReadFrontmatterFromString("""
            ---
            merge-sequence: 1
            ---
            """);

        Assert.NotNull(fm);
        Assert.Null(fm.UnexpectedTagActionAsEnum);
    }

    [Fact]
    public void Frontmatter_UnexpectedTagAction_Invalid_Throws() {
        var fm = SourceDocument.ReadFrontmatterFromString("""
            ---
            unexpected-tag-action: bogus
            ---
            """);

        Assert.NotNull(fm);
        Assert.Throws<ArgumentException>(() => fm.UnexpectedTagActionAsEnum);
    }

    [Fact]
    public void MatchesAssemblyName_EmptyList_MatchesAll() {
        var fm = SourceDocument.ReadFrontmatterFromString("""
            ---
            ---
            """);

        Assert.True(fm.MatchesAssemblyName("Whatever"));
    }

    [Fact]
    public void MatchesAssemblyName_NonEmptyList_Filters() {
        var fm = SourceDocument.ReadFrontmatterFromString("""
            ---
            assembly-names:
              - Foo
              - Bar
            ---
            """);

        Assert.True(fm.MatchesAssemblyName("Foo"));
        Assert.True(fm.MatchesAssemblyName("Bar"));
        Assert.False(fm.MatchesAssemblyName("Baz"));
    }

    [Fact]
    public void SourceDocument_Load_TrivialFrontmatter_IsInstanceWithDefaults() {
        using var tempDir = new TempDirectory();
        var path = Path.Combine(tempDir.Path, "notes.md");
        File.WriteAllText(path, "---\n---\n## Body\n");
        var doc = SourceDocument.Load(path);

        Assert.NotNull(doc.Frontmatter);
        Assert.Null(doc.Frontmatter.UnexpectedTagActionAsEnum);
        Assert.Equal("## Body", doc.Body.Trim());
        Assert.Equal("notes.md", doc.RelativeOutputPath);
        Assert.Equal("0", doc.MergeSequence);
    }

    [Fact]
    public void SourceDocument_Load_NoFrontmatter_IsNull() {
        using var tempDir = new TempDirectory();
        var path = Path.Combine(tempDir.Path, "plain.md");
        File.WriteAllText(path, "## Just Body\n");
        var doc = SourceDocument.Load(path);

        Assert.Null(doc.Frontmatter);
        Assert.Equal("## Just Body", doc.Body.Trim());
        Assert.Equal("plain.md", doc.RelativeOutputPath);
    }

    [Fact]
    public void SourceDocument_Load_FrontmatterOutputPathAndSequence() {
        using var tempDir = new TempDirectory();
        var path = Path.Combine(tempDir.Path, "notes.md");
        File.WriteAllText(path, """
            ---
            output-file-path: merged/api.md
            merge-sequence: 3
            ---
            ## Body
            """);
        var doc = SourceDocument.Load(path);

        Assert.Equal("merged/api.md", doc.RelativeOutputPath);
        Assert.Equal("3", doc.MergeSequence);
    }

    [Fact]
    public void Schema_JsonAndYaml_ContainAllKeys() {
        var json = YamlFrontmatterSchema.GetJsonSchema();
        var yaml = YamlFrontmatterSchema.GetYamlSchema();

        foreach (var key in new[] { "assembly-names", "merge-sequence", "namespaces", "output-file-path", "unexpected-tag-action" }) {
            Assert.Contains(key, json);
            Assert.Contains(key, yaml);
        }
        Assert.Contains("$schema", json);
        Assert.Contains("$schema", yaml);

        // Derived properties are not frontmatter keys and must not appear.
        Assert.DoesNotContain("unexpected-tag-action-as-enum", json);
        Assert.DoesNotContain("unexpected-tag-action-as-enum", yaml);
    }

    [Fact]
    public void Schema_Json_IsValidJson() {
        using var parsed = System.Text.Json.JsonDocument.Parse(YamlFrontmatterSchema.GetJsonSchema());
        Assert.Equal(5, parsed.RootElement.GetProperty("properties").GetPropertyCount());
    }
}
