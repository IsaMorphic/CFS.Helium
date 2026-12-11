using CFS.Helium.Analysis;
using CFS.Helium.Parsing;
using CFS.Helium.Syntax.Attributed;

namespace CFS.Helium.Syntax
{
    public abstract class ValueExpressionSyntaxNode : ExpressionSyntaxNode,
        IAttributed<AttributedValueExpressionSyntaxNode>
    {
        public new AttributedValueExpressionSyntaxNode CreateAttributed(Context context) =>
            (AttributedValueExpressionSyntaxNode)CreateAttributedCore(context);

        internal new static ValueExpressionSyntaxNode Parse(Parser parser)
        {
            Token token = parser.Lexer.GetCurrentToken();
            switch (token?.Kind)
            {
                case TokenKind.Identifier:
                    return IdentifierSyntaxNode.Parse(parser);
                case TokenKind.Literal:
                    return LiteralConstantSyntaxNode.Parse(parser);
                case TokenKind.Operator:
                    return OperationExpressionSyntaxNode.Parse(parser);
                case TokenKind.LeftParenthesis:
                    return WrappedExpressionSyntaxNode.Parse(parser);
                default:
                    throw new ParserException($"Expected operator, identifier or literal constant, but got \"{token}\" instead.");
            }
        }
    }
}