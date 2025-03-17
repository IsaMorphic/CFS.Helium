using CFS.Helium.Analysis;

namespace CFS.Helium.Syntax.Attributed;

internal abstract class AttributedExpressionSyntaxNode
{
    public ExpressionSyntaxNode Inner { get; }

    public AttributedExpressionSyntaxNode(ExpressionSyntaxNode inner)
    {
        Inner = inner;
    }

    public abstract ValueType GetValueType(Context context);
}
