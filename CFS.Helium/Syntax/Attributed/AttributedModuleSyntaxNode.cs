using System.Linq;
using CFS.Helium.Analysis;
using CFS.Helium.Parsing;

namespace CFS.Helium.Syntax.Attributed
{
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

            if (Statements.TakeWhile(x => !(x is AttributedModuleStatementSyntaxNode))
                .Any(x => x is AttributedDefinitionStatementSyntaxNode))
            {
                throw new ParserException($"Definition statements can only appear after the module declaration.");
            }

            if (Statements.SkipWhile(x => !(x is AttributedModuleStatementSyntaxNode))
                .Skip(1).Any(x => x is AttributedImportStatementSyntaxNode))
            {
                throw new ParserException($"Import statements can only appear before the module declaration.");
            }
        }
    }
}
