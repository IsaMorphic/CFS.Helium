using System.Collections.Generic;
using CFS.Helium.Analysis;
using CFS.Helium.Parsing;
using CFS.Helium.Syntax.Attributed;

namespace CFS.Helium.Syntax
{
    public class IdentifierListSyntaxNode :
        IAttributed<AttributedIdentifierListSyntaxNode>
    {
        public int IdentifierCount => Identifiers.Length;

        public IdentifierSyntaxNode[] Identifiers { get; }

        internal IdentifierListSyntaxNode(IdentifierSyntaxNode[] identifiers)
        {
            Identifiers = identifiers;
        }

        public AttributedIdentifierListSyntaxNode CreateAttributed(Context context) =>
            new AttributedIdentifierListSyntaxNode(context, this);

        internal static IdentifierListSyntaxNode Parse(Parser parser)
        {
            List<IdentifierSyntaxNode> identifiers = new List<IdentifierSyntaxNode>()
            { IdentifierSyntaxNode.Parse(parser) };

            Token token = parser.Lexer.GetNextToken();
            while (token?.Kind == TokenKind.Identifier)
            {
                identifiers.Add(IdentifierSyntaxNode.Parse(parser));
                token = parser.Lexer.GetNextToken();
            }

            if (token?.Value == ":=" && token?.Kind == TokenKind.Operator)
            {
                return new IdentifierListSyntaxNode(identifiers.ToArray());
            }
            else
            {
                throw new ParserException($"Expected \":=\" but got \"{token}\" instead.");
            }
        }
    }
}
