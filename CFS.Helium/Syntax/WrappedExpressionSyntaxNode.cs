using CFS.Helium.Analysis;
using CFS.Helium.Parsing;
using CFS.Helium.Syntax.Attributed;

namespace CFS.Helium.Syntax
{
    public class WrappedExpressionSyntaxNode : ValueExpressionSyntaxNode,
        IAttributed<AttributedWrappedExpressionSyntaxNode>
    {
        public ExpressionSyntaxNode Expression { get; }

        public Token ExpressionToken { get; }

        internal WrappedExpressionSyntaxNode(ExpressionSyntaxNode expression, Token expressionToken)
        {
            Expression = expression;
            ExpressionToken = expressionToken;
        }

        protected override AttributedExpressionSyntaxNode CreateAttributedCore(Context context) =>
            CreateAttributed(context);

        public new AttributedWrappedExpressionSyntaxNode CreateAttributed(Context context) =>
            new AttributedWrappedExpressionSyntaxNode(context, this);

        internal new static WrappedExpressionSyntaxNode Parse(Parser parser)
        {
            Token token = parser.Lexer.GetCurrentToken();
            ExpressionSyntaxNode expr = ExpressionSyntaxNode.Parse(parser);

            if (expr == null && parser.Lexer.GetCurrentToken().Kind == TokenKind.RightParenthesis)
            {
                expr = new LiteralConstantSyntaxNode(long.MinValue, token);
            }
            else if (expr == null)
            {
                throw new ParserException($"Unexpected end of input: \"{parser.Lexer.GetCurrentToken()}\"");
            }

            return new WrappedExpressionSyntaxNode(expr, token);
        }
    }
}