using System.Collections.Generic;
using CommandLine;
using CommandLine.Text;

namespace PxtlCa.XmlCommentMarkDownGenerator {
    public class Options {
        [Option('i', "inputfile", HelpText = "Input xml file to read.  May be passed multiple times.")]
        public IEnumerable<string> InputFiles { get; set; }

        [Option("cin", HelpText = "Read input from console instead of file.")]
        public bool ConsoleIn { get; set; }

        [Option('o', "outputfile", HelpText = "Output md file to write.")]
        public string OutputFile { get; set; }

        [Option("cout", HelpText = "Write output to console instead of file.")]
        public bool ConsoleOut { get; set; }

        [Option('u', "unexpected", HelpText = "Handled unexpected tags as " + nameof(UnexpectedTagActionEnum.Accept) + ", " + nameof(UnexpectedTagActionEnum.Warn) + ", or " + nameof(UnexpectedTagActionEnum.Error) + ".")]
        public UnexpectedTagActionEnum UnexpectedTagAction { get; set; }

        [Option("sourcedir", HelpText = "Directory containing markdown header documents (default: current directory).  Implies merge mode: input xml files are matched to headers and merged into --targetdir.")]
        public string SourceDir { get; set; }

        [Option("targetdir", HelpText = "Directory in which generated output files are written (required with --sourcedir).")]
        public string TargetDir { get; set; }

        [Option("yamlschema", HelpText = "Print the frontmatter schema (in --schemaformat, default json) and exit.")]
        public bool YamlSchema { get; set; }

        [Option("schemaformat", HelpText = "Schema format for --yamlschema: json (default) or yaml.")]
        public string SchemaFormat { get; set; }

        [Option('h', "help", HelpText = "Display this help screen.")]
        public bool GetHelp { get; set; }

        public string GetUsage(ParserResult<Options> parseResult) {
            var help = new HelpText();
            help.AddOptions(parseResult);
            return help.ToString();
        }
    }
}
