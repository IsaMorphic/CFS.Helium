using CFS.Helium.Analysis;

namespace CFS.Helium.Syntax.Attributed
{
    public abstract class AttributedExpressionSyntaxNode
    {
        public Context Context { get; }

        public ExpressionSyntaxNode Inner { get; }

        internal AttributedExpressionSyntaxNode(Context context, ExpressionSyntaxNode inner)
        {
            Context = context;
            Inner = inner;
        }

        public abstract ValueType GetValueType(ValueType leftExprType);
    }
}