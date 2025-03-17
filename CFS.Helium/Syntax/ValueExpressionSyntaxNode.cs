using CFS.Helium.Parsing;

namespace CFS.Helium.Syntax;

public abstract class ValueExpressionSyntaxNode : ExpressionSyntaxNode, IParsable<ValueExpressionSyntaxNode>
{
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
