using CFS.Helium.Analysis;
using CFS.Helium.Parsing;
using CFS.Helium.Syntax;
using CFS.Helium.Syntax.Attributed;

namespace CFS.Helium.Driver;

public class Compiler
{
    private readonly Dictionary<string, ModuleSyntaxNode> moduleMapping;

    public Compiler()
    {
        moduleMapping = new();
    }

    public bool TryParseAndAddModule(TextReader reader)
    {
        ModuleSyntaxNode module = Parser.ParseModule(reader);
        try
        { 
            ModuleStatementSyntaxNode decl = module.Statements
            .Select(x => x as ModuleStatementSyntaxNode)
            .Single(x => x is not null)!;
            if(decl is not null && decl.Identifier.Name != "_")
            {
                return moduleMapping.TryAdd(decl.Identifier.Name, module);
            }
        }
        catch(InvalidOperationException) { }
        throw new ParserException("Module declaration statement is invalid or missing.");
    }

    public IReadOnlyDictionary<string, AttributedModuleSyntaxNode> VerifyAll()
    {
        Dictionary<string, AttributedModuleSyntaxNode> attrModuleMapping = new();
        foreach((string moduleName, ModuleSyntaxNode module) in moduleMapping)
        {
            Context context = new();
            foreach (IdentifierSyntaxNode importModuleId in module.Statements
                .TakeWhile(x => x is not ModuleStatementSyntaxNode)
                .Select(x => x as ImportStatementSyntaxNode)
                .Where(x => x is not null)
                .Select(x => x!.Identifier))
            {
                if(importModuleId.Name != moduleName && moduleMapping.TryGetValue(importModuleId.Name, out ModuleSyntaxNode? importModule))
                {
                    AttributedModuleSyntaxNode attrImportModule = importModule.CreateAttributed(context);
                    if(!attrModuleMapping.ContainsKey(importModuleId.Name))
                    {
                        attrModuleMapping.Add(importModuleId.Name, attrImportModule);
                    }
                }
                else
                {
                    throw new ParserException($"Undefined module name: {importModuleId.NameToken}");
                }
            }

            AttributedModuleSyntaxNode attrModule = module.CreateAttributed(context);
            if(!attrModuleMapping.ContainsKey(moduleName))
            {
                attrModuleMapping.Add(moduleName, attrModule);
            }
        }
        return attrModuleMapping;
    }
}
