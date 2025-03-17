using CFS.Helium.Parsing;

namespace CFS.Helium.Syntax;

public class WrappedExpressionSyntaxNode : ValueExpressionSyntaxNode, IParsable<WrappedExpressionSyntaxNode>
{
    public ExpressionSyntaxNode Expression { get; }

    private WrappedExpressionSyntaxNode(ExpressionSyntaxNode expression)
    {
        Expression = expression;
    }

    public static WrappedExpressionSyntaxNode? Parse(Parser parser)
    {
        ExpressionSyntaxNode? expr = parser.Parse<ExpressionSyntaxNode>();
        if (expr is not null)
        {
            return new(expr);
        }
        else 
        {
            throw new ParserException($"Unexpected end of input: \"{parser.Lexer.GetCurrentToken()}\"");
        }
    }
}