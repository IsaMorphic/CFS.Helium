using CFS.Helium.Parsing;

namespace CFS.Helium.Syntax;

public class CompoundExpressionSyntaxNode : ExpressionSyntaxNode, IParsable<CompoundExpressionSyntaxNode>
{
    public ValueExpressionSyntaxNode Value { get; }

    public ExpressionSyntaxNode? Expression { get; }

    private CompoundExpressionSyntaxNode(ValueExpressionSyntaxNode value, ExpressionSyntaxNode? expression)
    {
        Value = value;
        Expression = expression;
    }

    static CompoundExpressionSyntaxNode? IParsable<CompoundExpressionSyntaxNode>.Parse(Parser parser)
    {
        return new(parser.Parse<ValueExpressionSyntaxNode>()!, parser.Parse<ExpressionSyntaxNode>());
    }
}
