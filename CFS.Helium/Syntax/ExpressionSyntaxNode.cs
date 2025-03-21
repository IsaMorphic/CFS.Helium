using CFS.Helium.Analysis;
using CFS.Helium.Parsing;
using CFS.Helium.Syntax.Attributed;

namespace CFS.Helium.Syntax
{
    public abstract class ExpressionSyntaxNode : IAttributed<AttributedExpressionSyntaxNode>
    {
        public AttributedExpressionSyntaxNode CreateAttributed(Context context) => CreateAttributedCore(context);

        protected abstract AttributedExpressionSyntaxNode CreateAttributedCore(Context context);

        internal static ExpressionSyntaxNode Parse(Parser parser)
        {
            Token token = parser.Lexer.GetNextToken();
            switch (token?.Kind)
            {
                case TokenKind.Identifier:
                case TokenKind.Literal:
                case TokenKind.LeftParenthesis:
                    CompoundExpressionSyntaxNode expr = CompoundExpressionSyntaxNode.Parse(parser);
                    if (expr?.Expression == null)
                    {
                        return expr?.Value;
                    }
                    else
                    {
                        return expr;
                    }
                case TokenKind.Operator:
                    return OperationExpressionSyntaxNode.Parse(parser);
                case TokenKind.RightParenthesis:
                case TokenKind.Semicolon:
                    return null;
                default:
                    throw new ParserException($"Expected expression but got \"{token}\" instead.");
            }
        }
    }
}