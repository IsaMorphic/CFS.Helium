using CFS.Helium.Analysis;

namespace CFS.Helium.Syntax.Attributed;

public abstract class AttributedValueExpressionSyntaxNode : AttributedExpressionSyntaxNode
{
    public new ValueExpressionSyntaxNode Inner => (ValueExpressionSyntaxNode)base.Inner;

    public AttributedValueExpressionSyntaxNode
        (Context context, ValueExpressionSyntaxNode inner) : base(context, inner)
    {
    }
}
