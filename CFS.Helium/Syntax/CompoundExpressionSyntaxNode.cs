using CFS.Helium.Analysis;
using CFS.Helium.Parsing;
using CFS.Helium.Syntax.Attributed;

namespace CFS.Helium.Syntax;

public class CompoundExpressionSyntaxNode : ExpressionSyntaxNode, 
    IAttributed<AttributedCompoundExpressionSyntaxNode>, IParsable<CompoundExpressionSyntaxNode>
{
    public ValueExpressionSyntaxNode Value { get; }

    public ExpressionSyntaxNode? Expression { get; }

    private CompoundExpressionSyntaxNode(ValueExpressionSyntaxNode value, ExpressionSyntaxNode? expression)
    {
        Value = value;
        Expression = expression;
    }

    protected override AttributedExpressionSyntaxNode CreateAttributedCore(Context context) =>
        CreateAttributed(context);

    public new AttributedCompoundExpressionSyntaxNode CreateAttributed(Context context) =>
        new AttributedCompoundExpressionSyntaxNode(context, this);

    static CompoundExpressionSyntaxNode? IParsable<CompoundExpressionSyntaxNode>.Parse(Parser parser)
    {
        return new(parser.Parse<ValueExpressionSyntaxNode>()!, parser.Parse<ExpressionSyntaxNode>());
    }
}
