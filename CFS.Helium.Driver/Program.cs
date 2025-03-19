using CFS.Helium.Driver;
using CFS.Helium.Syntax.Attributed;

Compiler compiler = new();
foreach (string filePath in args.Select(Path.GetFullPath))
{
    using TextReader reader = File.OpenText(filePath);
    if (!compiler.TryParseAndAddModule(reader))
    {
        throw new CompilerException($"Duplicate input module found in file: \"{filePath}\"");
    }
}

foreach((string moduleName, AttributedModuleSyntaxNode module) in compiler.VerifyAll())
{
    Console.WriteLine($"Verified module \"{moduleName}\" containing {module.Statements.Length} statements as correct.");    
}