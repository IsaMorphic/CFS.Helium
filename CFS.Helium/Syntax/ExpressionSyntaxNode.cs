using CFS.Helium.Analysis;
using CFS.Helium.Parsing;
using CFS.Helium.Syntax.Attributed;

namespace CFS.Helium.Syntax;

public abstract class ExpressionSyntaxNode : IAttributed<AttributedExpressionSyntaxNode>, IParsable<ExpressionSyntaxNode>
{
    public AttributedExpressionSyntaxNode CreateAttributed(Context context) => CreateAttributedCore(context);

    protected abstract AttributedExpressionSyntaxNode CreateAttributedCore(Context context);

    static ExpressionSyntaxNode? IParsable<ExpressionSyntaxNode>.Parse(Parser parser)
    {
        Token? token = parser.Lexer.GetNextToken();
        switch (token?.Kind)
        {
            case TokenKind.Identifier:
            case TokenKind.Literal:
            case TokenKind.LeftParenthesis:
                CompoundExpressionSyntaxNode? expr = parser.Parse<CompoundExpressionSyntaxNode>();
                if (expr?.Expression is null)
                {
                    return expr?.Value;
                }
                else
                {
                    return expr;
                }
            case TokenKind.Operator:
                return parser.Parse<OperationExpressionSyntaxNode>();
            case TokenKind.RightParenthesis:
            case TokenKind.Semicolon:
                return null;
            default:
                throw new ParserException($"Expected expression but got \"{token}\" instead.");
        }
    }
}