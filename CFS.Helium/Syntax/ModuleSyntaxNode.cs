using System.Collections.Generic;
using CFS.Helium.Analysis;
using CFS.Helium.Parsing;
using CFS.Helium.Syntax.Attributed;

namespace CFS.Helium.Syntax
{
    public class ModuleSyntaxNode : IAttributed<AttributedModuleSyntaxNode>
    {
        public StatementSyntaxNode[] Statements { get; }

        private ModuleSyntaxNode(StatementSyntaxNode[] statements) 
        {
            Statements = statements;
        }

        public AttributedModuleSyntaxNode CreateAttributed(Context context) =>
            new AttributedModuleSyntaxNode(context, this);

        internal static ModuleSyntaxNode Parse(Parser parser)
        {
            List<StatementSyntaxNode> statements = new List<StatementSyntaxNode>();

            Token token = parser.Lexer.GetNextToken();
            while (token != null)
            {
                statements.Add(StatementSyntaxNode.Parse(parser));
                token = parser.Lexer.GetNextToken();
            }

            return new ModuleSyntaxNode(statements.ToArray());
        }
    }
}