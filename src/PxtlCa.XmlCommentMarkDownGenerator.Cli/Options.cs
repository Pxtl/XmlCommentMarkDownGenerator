using CommandLine;
using CommandLine.Text;

namespace PxtlCa.XmlCommentMarkDownGenerator
{
    public class Options
    {
        [Option('i', "inputfile", HelpText = "Input xml file to read.")]
        public string InputFile { get; set; }

        [Option("cin", HelpText = "Read input from console instead of file.")]
        public bool ConsoleIn { get; set; }

        [Option('o', "outputfile", HelpText = "Output md file to write.")]
        public string OutputFile { get; set; }

        [Option("cout", HelpText = "Write output to console instead of file.")]
        public bool ConsoleOut { get; set; }

        [Option('u', "unexpected", HelpText = "Handled unexpected tags as " + nameof(UnexpectedTagActionEnum.Accept) + ", " + nameof(UnexpectedTagActionEnum.Warn) + ", or " + nameof(UnexpectedTagActionEnum.Error) + ".")]
        public UnexpectedTagActionEnum UnexpectedTagAction { get; set; }

        //[Option('v', null, HelpText = "Print details during execution.")]
        //public bool Verbose { get; set; }

        [Option('h', "help", HelpText = "Display this help screen.")]
        public bool GetHelp { get; set; }

        public string GetUsage(ParserResult<Options> parseResult)
        {
            var help = new HelpText();
            help.AddOptions(parseResult);
            return help.ToString();
        }
    }
}
