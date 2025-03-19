using CFS.Helium.Analysis;
using CFS.Helium.Parsing;
using CFS.Helium.Syntax.Attributed;

namespace CFS.Helium.Syntax;

public abstract class ValueExpressionSyntaxNode : ExpressionSyntaxNode, 
    IAttributed<AttributedValueExpressionSyntaxNode>, IParsable<ValueExpressionSyntaxNode>
{
    public new AttributedValueExpressionSyntaxNode CreateAttributed(Context context) => 
        (AttributedValueExpressionSyntaxNode)CreateAttributedCore(context);

    static ValueExpressionSyntaxNode? IParsable<ValueExpressionSyntaxNode>.Parse(Parser parser)
    {
        Token? token = parser.Lexer.GetCurrentToken();
        switch(token?.Kind)
        {
            case TokenKind.Identifier:
                return parser.Parse<IdentifierSyntaxNode>();
            case TokenKind.Literal:
                return parser.Parse<LiteralConstantSyntaxNode>();
            case TokenKind.LeftParenthesis:
                return parser.Parse<WrappedExpressionSyntaxNode>();
            default:
                throw new ParserException($"Expected identifier or literal constant, but got \"{token}\" instead.");
        }
    }
}
