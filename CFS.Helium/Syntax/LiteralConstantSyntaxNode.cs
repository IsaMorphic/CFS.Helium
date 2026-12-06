using CFS.Helium.Analysis;
using CFS.Helium.Parsing;
using CFS.Helium.Syntax.Attributed;

namespace CFS.Helium.Syntax
{
    public class LiteralConstantSyntaxNode : ValueExpressionSyntaxNode,
        IAttributed<AttributedLiteralConstantSyntaxNode>
    {
        public long Value { get; }

        public Token ValueToken { get; }

        internal LiteralConstantSyntaxNode(long value, Token token)
        {
            Value = value;
            ValueToken = token;
        }

        protected override AttributedExpressionSyntaxNode CreateAttributedCore(Context context) =>
            CreateAttributed(context);

        public new AttributedLiteralConstantSyntaxNode CreateAttributed(Context context) =>
            new AttributedLiteralConstantSyntaxNode(context, this);

        internal new static LiteralConstantSyntaxNode Parse(Parser parser)
        {
            Token token = parser.Lexer.GetCurrentToken();
            switch (token?.Kind)
            {
                case TokenKind.Literal:
                    if (long.TryParse(token.Value, out long N))
                    {
                        return new LiteralConstantSyntaxNode(N, token);
                    }
                    else
                    {
                        break;
                    }
            }
            throw new ParserException($"Expected literal constant but got \"{token}\" instead.");
        }
    }
}