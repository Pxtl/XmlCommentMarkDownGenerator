# XmldocDowner

Generates Markdown from VS XML documentation file.  Forked from
https://gist.github.com/lontivero/593fc51f1208555112e0 

`xmldocdowner` is available as both a command-line tool and as an MSBuild target
(Sometimes as PxtlCa.XmlCommentMarkDownGenerator, which was too long and
CamelCased so it has been renamed to `xmldocdowner`, but the old namespaces and
class names are still used for backwards compatibility).

## Command Line Tool

```
Usage: xmldocdowner -i InputFileName.xml -o OutputFileName.md

  -i, --inputfile     Input xml file to read.  May be passed multiple times.

  --cin               Read input from console instead of file.

  -o, --outputfile    Output md file to write.

  --cout              Write output to console instead of file.

  -u, --unexpected    Handle unexpected tags as Accept, Warn, or Error
                      (default: Error).

  --sourcedir         Directory containing markdown header documents
                      (default: current directory).  Implies merge mode:
                      input xml files are matched to headers and merged
                      into --targetdir.

  --targetdir         Directory in which generated output files are written
                      (required with --sourcedir).

  --yamlschema        Print the frontmatter schema (in --schemaformat,
                      default json) and exit.

  --schemaformat      Schema format for --yamlschema: json (default) or yaml.

  --help              Display this help screen.
```

Without `--sourcedir`, the tool reads each input xml file and writes one
markdown file per input (`-o`/`--cout` apply to the single-input case).
With `--sourcedir`, it runs in merge mode: markdown header documents in
`--sourcedir` are matched to the input xml files (see
[YAML Header Blocks](#yaml-header-blocks)) and the merged output is written
under `--targetdir`.

The command line tool is published as the `xmldocdowner` dotnet tool
(`dotnet tool install --global xmldocdowner`).  Execute
`xmldocdowner --help` for usage if the above is out-of-date.

## Nuget Package/MsBuild Target

https://www.nuget.org/packages/PxtlCa.XmlCommentMarkDownGenerator

When used as a nuget package, it will add an MSBuild task to your project to
automatically convert generated xml into markdown file stored in Docs at the
project level.  It will also merge any existing markdown files in Docs with the
converted markdown. Takes multiple input xml files. 

(note: the above nuget target was broken after 0.1.5977.1837 because I forgot to
commit the nuspec line that does it.  Oops.  Fixed in 0.2.6130.564)

You must have XML documentation output enabled for your project in both debug
and release configurations or it will warn that it can't find the file.

In the basic case, this is all you need.  However, if you need to merge with
other markdown documents, `xmldocdowner` has additional features.

### Working Files and Directories

Assuming your project follows this layout

- root
    - docs
	- myApplication
		- program.cs
		- readme.md
	- myApplication.Lib
		- class1.cs
		- class2.cs
		- readme.md
	- myApplication.Tests
		- test1.cs
		- test2.cs
		- readme.md
	- myApplication.sln
	- readme.md

Given this typical layout, if we apply `xmldocdowner` to myApplication.Lib, the
program will search for .md files in myApplication.Lib's folder.

The .md file will be considered an eligible markdown header if it matches one of
the following criteria:

1) The file contains a YAML header block (more on this later)
2) The file is named "readme.md" (case-insensitive)
3) The file is named to match the assembly (in the case of this example,
   "myApplication.Lib.md")

In that order.  If the generator finds files with YAML header blocks in the
project folder, it will not search by filename.

When it finds the file, it will generate the MD from the generated XML, append
it to the end of the text in the found header file, and write out the result at
/docs/"assemblyName".md.  So in our example case, it would be
/docs/myApplication.lib.md.

### YAML Header Blocks

For more precise control, you can modify your header file with a YAML header block.  Example below:

```yaml
---
unexpected-tag-action: warn
output-file-path: myApplicationNameChanged.lib.md
merge-sequence: 1
assembly-names:
  - myApplication.Lib
namespaces:
  - MyCompany.MyApp
---
```

This would be followed by normal MarkDown text. Note that the YAML parser
requires the three dashes to be the very first line in the file.  Keys are
hyphenated and case-sensitive; `xmldocdowner --yamlschema` prints a JSON (or
`--yamlschema --schemaformat yaml` a YAML) schema of the block for editor
completion.

- **unexpected-tag-action**: `error`, `warn`, or `accept` (case-insensitive).
  Determines how the generator should respond to an unexpected XML tag.  When
  omitted, the task/CLI default applies (Error).
- **output-file-path**: path including filename of the output file.  Relative
  to the target document directory (`TargetDocumentDirPath` / `--targetdir`).
  Defaults to the header document's file name with a .md extension.
- **merge-sequence**: If merging multiple files into the same output file, this
  entry will be used to order them using a crude natural sort.
- **assembly-names**: list of input xml file names (without extension).  When
  non-empty, this header only merges with the listed input files.
- **namespaces**: list of namespaces.  When non-empty, only members from the
  listed namespaces are included in the generated markdown.

Note that the merge sequence is meaningless in typical workflow - each project
generates one XML files, and each executes the markdown generator separately.

### MSBuild Options and Merging Multiple Files

The MSBuild target honors three MSBuild properties, which your project may set
(in a project file or on the command line) to control where the generator looks
for markdown header documents and where it writes generated markdown:

- `SourceDocumentDirPath`: the directory searched for markdown header
  documents.  Defaults to `$(MSBuildProjectDirectory)`.
- `TargetDocumentDirPath`: the directory where generated markdown files are
  written.  Defaults to `$(SolutionDir)/docs` when building from a solution,
  otherwise `$(MSBuildProjectDirectory)/../docs`.
- `Namespaces`: semicolon-separated list of namespaces to filter members by,
  applied when a header document's frontmatter does not specify its own
  namespaces.  Empty (the default) applies no namespace filtering unless the
  frontmatter specifies namespaces.

Rooted values are used as-is; relative values are resolved against the project
directory (`$(MSBuildProjectDirectory)`).

If you wish to manually customize your proj files for msbuild, you can feed more
complicated targets into the MSBuild processor.

You can choose a better target to `../docs`, provide multiple XML files in a
single execution (allowing your doc files to be concatenated together) and
provide an alternate source documents folder.  See `GenerateMarkdown.cs` for
details.