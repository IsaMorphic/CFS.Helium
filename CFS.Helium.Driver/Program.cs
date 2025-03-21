using CFS.Helium.Compiling;
using CFS.Helium.Syntax.Attributed;
using Microsoft.Extensions.FileSystemGlobbing;

Matcher matcher = new();
foreach (string pattern in args) 
{
    matcher.AddInclude(pattern);
}

Compiler compiler = new();
foreach (string filePath in matcher.GetResultsInFullPath(Environment.CurrentDirectory))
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