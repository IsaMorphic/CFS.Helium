using CFS.Helium.Analysis;
using CFS.Helium.Parsing;
using CFS.Helium.Syntax.Attributed;

namespace CFS.Helium.Syntax
{
    public class IdentifierSyntaxNode : ValueExpressionSyntaxNode,
        IAttributed<AttributedIdentifierSyntaxNode>
    {
        public string Name { get; }

        public Token NameToken { get; }

        internal IdentifierSyntaxNode(string name, Token nameToken)
        {
            Name = name;
            NameToken = nameToken;
        }

        protected override AttributedExpressionSyntaxNode CreateAttributedCore(Context context) =>
            CreateAttributed(context);

        public new AttributedIdentifierSyntaxNode CreateAttributed(Context context) =>
            new AttributedIdentifierSyntaxNode(context, this);

        internal new static IdentifierSyntaxNode Parse(Parser parser)
        {
            Token token = parser.Lexer.GetCurrentToken();
            switch (token?.Kind)
            {
                case TokenKind.Identifier:
                    return new IdentifierSyntaxNode(token.Value, token);
                default:
                    throw new ParserException($"Expected identifier but got \"{token}\" instead.");
            }
        }
    }
}
