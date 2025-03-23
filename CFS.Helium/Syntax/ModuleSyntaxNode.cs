using CFS.Helium.Analysis;
using CFS.Helium.Parsing;
using CFS.Helium.Syntax.Attributed;
using System;
using System.Collections.Generic;
using System.Linq;

namespace CFS.Helium.Syntax
{
    public class ModuleSyntaxNode : IAttributed<AttributedModuleSyntaxNode>
    {
        public string Name { get; }

        public StatementSyntaxNode[] Statements { get; }

        internal ModuleSyntaxNode(StatementSyntaxNode[] statements)
        {
            try
            {
                ModuleStatementSyntaxNode decl = statements
                .Select(x => x as ModuleStatementSyntaxNode)
                .Single(x => x != null);
                if (decl.Identifier.Name == "_")
                {
                    throw new InvalidOperationException();
                }
                else
                {
                    Name = decl.Identifier.Name;
                }
            }
            catch (InvalidOperationException)
            {
                throw new ParserException("Module declaration statement is invalid or missing.");
            }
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