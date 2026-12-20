using System;
using System.IO;
using System.Xml.Linq;
using CommandLine;

namespace PxtlCa.XmlCommentMarkDownGenerator
{
    class Program
    {
        static void Main(string[] args)
        {
            // The Parser is configured through this constructor callback (its Settings
            // are frozen afterwards). AutoHelp=false disables CommandLineParser's
            // built-in --help handling so our own --help option (Options.GetHelp)
            // prints usage via GetUsage below.
            var parser = new Parser(with => with.AutoHelp = false);
            var parseResult = parser.ParseArguments(() => new Options(), args);
            if (parseResult.Tag != ParserResultType.Parsed)
            {
                return;
            }
            var options = parseResult.Value;
            if (options.GetHelp)
            {
                Console.WriteLine(options.GetUsage(parseResult));
                return;
            }
            if (!options.ConsoleIn && options.InputFile == null
                || !options.ConsoleOut && options.OutputFile == null)
            {
                Console.WriteLine(options.GetUsage(parseResult));
                return;
            }
            // consume Options instance properties
            var inReader = options.ConsoleIn
                ? Console.In
                : new StreamReader(options.InputFile);
            using (var outWriter = options.ConsoleIn
                ? Console.Out
                : new StreamWriter(options.OutputFile)
                )
            {
                var xml = inReader.ReadToEnd();
                var doc = XDocument.Parse(xml);
                var context = new ConversionContext() { UnexpectedTagAction = options.UnexpectedTagAction, WarningLogger = new TextWriterWarningLogger(Console.Error) };
                var md = doc.Root.ToMarkDown(context);
                outWriter.Write(md);
                outWriter.Close();
            }
        }
    }
}
