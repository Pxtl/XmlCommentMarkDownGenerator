using System;
using System.IO;
using System.Linq;
using CommandLine;
using CommandLine.Text;

namespace PxtlCa.XmlCommentMarkDownGenerator {
    class Program {
        static void Main(string[] args) {
            // The Parser is configured through this constructor callback (its Settings
            // are frozen afterwards). AutoHelp=false disables CommandLineParser's
            // built-in --help handling so our own --help option (Options.GetHelp)
            // prints usage via GetUsage below.
            var parser = new Parser(with => with.AutoHelp = false);
            var parseResult = parser.ParseArguments(() => new Options(), args);
            // parseResult.Tag is the 2.x replacement for the 1.x bool return of ParseArguments:
            // NotParsed means the arguments did not produce an Options instance.
            if (parseResult.Tag != ParserResultType.Parsed) {
                // 1.x Parser.Default printed parse errors + usage to stderr (HelpWriter); 2.x does not.
                Console.Error.WriteLine(HelpText.AutoBuild(parseResult));
                return;
            }
            var options = parseResult.Value;
            if (options.GetHelp) {
                Console.WriteLine(options.GetUsage(parseResult));
                return;
            }
            if (options.YamlSchema) {
                PrintSchema(options);
                return;
            }
            if (options.SourceDir != null) {
                RunMerge(options, parseResult);
                return;
            }
            RunSingle(options, parseResult);
        }

        static void PrintSchema(Options options) {
            var format = options.SchemaFormat?.Trim().ToLowerInvariant() ?? "json";
            switch (format) {
                case "json":
                    Console.WriteLine(YamlFrontmatterSchema.GetJsonSchema());
                    break;
                case "yaml":
                    Console.WriteLine(YamlFrontmatterSchema.GetYamlSchema());
                    break;
                default:
                    Console.Error.WriteLine($"invalid --schemaformat '{options.SchemaFormat}': expected 'json' or 'yaml'.");
                    break;
            }
        }

        static void RunMerge(Options options, ParserResult<Options> parseResult) {
            var inputFiles = options.InputFiles?.ToList() ?? new List<string>();
            var inputCount = inputFiles.Count;
            var invalid = options.TargetDir == null
                || inputCount == 0
                || options.ConsoleIn
                || options.ConsoleOut
                || options.OutputFile != null
                || !Directory.Exists(options.SourceDir);
            if (invalid) {
                Console.WriteLine(options.GetUsage(parseResult));
                return;
            }
            var sourceDocuments = Directory.EnumerateFiles(options.SourceDir, "*.md")
                .Select(f => SourceDocument.Load(f))
                .ToList();
            var warningLogger = new TextWriterWarningLogger(Console.Error);
            foreach (var group in MarkdownMerger.Plan(sourceDocuments, inputFiles)) {
                MarkdownMerger.Write(group, options.TargetDir, warningLogger, options.UnexpectedTagAction);
            }
        }

        static void RunSingle(Options options, ParserResult<Options> parseResult) {
            var inputFiles = options.InputFiles?.ToList() ?? new List<string>();
            var inputCount = inputFiles.Count;
            if ((!options.ConsoleIn && inputCount != 1)
                || (!options.ConsoleOut && options.OutputFile == null)) {
                Console.WriteLine(options.GetUsage(parseResult));
                return;
            }

            var inReader = options.ConsoleIn
                ? Console.In
                : new StreamReader(inputFiles[0]);
            using (var outWriter = options.ConsoleOut
                ? Console.Out
                : new StreamWriter(options.OutputFile)
                ) {
                var xml = inReader.ReadToEnd();
                var doc = XmlToMarkdown.ParsePreservingWhitespace(xml);
                var context = new ConversionContext() { UnexpectedTagAction = options.UnexpectedTagAction, WarningLogger = new TextWriterWarningLogger(Console.Error) };
                var md = doc.Root.ToMarkDown(context);
                outWriter.Write(md);
                outWriter.Close();
            }
        }
    }
}
