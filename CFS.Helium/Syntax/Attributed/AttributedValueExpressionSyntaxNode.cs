namespace CFS.Helium.Syntax.Attributed;

internal abstract class AttributedValueExpressionSyntaxNode : AttributedExpressionSyntaxNode
{
    public new ValueExpressionSyntaxNode Inner { get; }

    public AttributedValueExpressionSyntaxNode
        (ValueExpressionSyntaxNode inner) : base(inner)
    {
        Inner = inner;
    }
}
