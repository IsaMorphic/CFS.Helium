using System.Collections.Generic;
using CFS.Helium.Parsing;

namespace CFS.Helium.Syntax
{
    public class ModuleSyntaxNode : IParsable<ModuleSyntaxNode>
    {
        public StatementSyntaxNode[] Statements { get; }

        private ModuleSyntaxNode(StatementSyntaxNode[] statements) 
        {
            Statements = statements;
        }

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