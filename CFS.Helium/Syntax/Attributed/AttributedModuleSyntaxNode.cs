using System.Linq;
using CFS.Helium.Analysis;
using CFS.Helium.Parsing;

namespace CFS.Helium.Syntax.Attributed;

public class AttributedModuleSyntaxNode
{
    public Context Context { get; }

    public ModuleSyntaxNode Inner { get; }

    public AttributedStatementSyntaxNode[] Statements { get; }

    internal AttributedModuleSyntaxNode(Context context, ModuleSyntaxNode inner) 
    {
        Context = context;
        Inner = inner;
        Statements = inner.Statements
            .Select(x => x.CreateAttributed(context))
            .ToArray();
        if(Statements.SkipWhile(x => x is AttributedImportStatementSyntaxNode)
            .Any(x => x is AttributedImportStatementSyntaxNode))
        {
            throw new ParserException($"Import statements can only appear directly before the module declaration.");
        }
    }
}
