using System.Collections.Generic;
using CFS.Helium.Analysis;
using CFS.Helium.Parsing;
using CFS.Helium.Syntax.Attributed;

namespace CFS.Helium.Syntax
{
    public class ModuleSyntaxNode : IAttributed<AttributedModuleSyntaxNode>, IParsable<ModuleSyntaxNode>
    {
        public StatementSyntaxNode[] Statements { get; }

        private ModuleSyntaxNode(StatementSyntaxNode[] statements) 
        {
            Statements = statements;
        }

        public AttributedModuleSyntaxNode CreateAttributed(Context context) =>
            new AttributedModuleSyntaxNode(context, this);

        static ModuleSyntaxNode? IParsable<ModuleSyntaxNode>.Parse(Parser parser)
        {
            List<StatementSyntaxNode> statements = new();

            Token? token = parser.Lexer.GetNextToken();
            while (token is not null)
            {
                statements.Add(parser.Parse<StatementSyntaxNode>()!);
                token = parser.Lexer.GetNextToken();
            }

            return new(statements.ToArray());
        }
    }
}