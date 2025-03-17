using CFS.Helium.Parsing;
using CFS.Helium.Syntax;

try
{
    ModuleSyntaxNode module;
    using (TextReader reader = File.OpenText(args.Length > 0 ? args[0] : "program.txt"))
    {
        module = Parser.ParseModule(reader);
    }
    Console.WriteLine("Parse completed successfully! Module contains " +
        $"{module.Statements.Length} statements.");
}
catch (ParserException ex) 
{
    Console.WriteLine("Parse completed unsuccessfully with error:");
    Console.WriteLine(ex.Message);
}