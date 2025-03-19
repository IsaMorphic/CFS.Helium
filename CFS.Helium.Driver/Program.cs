using CFS.Helium.Parsing;
using CFS.Helium.Syntax;
using CFS.Helium.Syntax.Attributed;

try
{
    AttributedModuleSyntaxNode attrModule;
    using (TextReader reader = File.OpenText(args.Length > 0 ? args[0] : "program.txt"))
    {
        attrModule = Parser.ParseModule(reader).CreateAttributed(new());
    }
    Console.WriteLine("Parse completed successfully! Module contains " + 
        $"{attrModule.Statements.Length} statements.");

}
catch (ParserException ex) 
{
    Console.WriteLine("Parse completed unsuccessfully with error:");
    Console.WriteLine(ex.Message);
}