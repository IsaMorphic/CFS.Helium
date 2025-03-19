using CFS.Helium.Parsing;
using CFS.Helium.Syntax;
using CFS.Helium.Syntax.Attributed;

try
{
    ModuleSyntaxNode module;
    using (TextReader reader = File.OpenText(args.Length > 0 ? args[0] : "program.txt"))
    {
        module = Parser.ParseModule(reader);
    }
    Console.WriteLine("Parse completed successfully! Module contains " +
        $"{module.Statements.Length} statements.");
    AttributedModuleSyntaxNode aast = module.CreateAttributed(new());
}
catch (ParserException ex) 
{
    Console.WriteLine("Parse completed unsuccessfully with error:");
    Console.WriteLine(ex.Message);
}