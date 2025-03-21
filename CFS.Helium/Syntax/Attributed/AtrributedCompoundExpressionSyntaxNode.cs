using CFS.Helium.Analysis;

namespace CFS.Helium.Syntax.Attributed
{
    public class AttributedCompoundExpressionSyntaxNode : AttributedExpressionSyntaxNode
    {
        public AttributedValueExpressionSyntaxNode Value { get; }

        public AttributedExpressionSyntaxNode Expression { get; }

        public new CompoundExpressionSyntaxNode Inner =>
            (CompoundExpressionSyntaxNode)base.Inner;

        internal AttributedCompoundExpressionSyntaxNode(Context context, CompoundExpressionSyntaxNode inner) : base(context, inner)
        {
            Value = inner.Value.CreateAttributed(context);
            Expression = inner.Expression?.CreateAttributed(context);
        }

        public override ValueType GetValueType(ValueType leftExprType)
        {
            ValueType valueType = Value.GetValueType(leftExprType);
            return Expression?.GetValueType(valueType) ?? valueType;
        }
    }
}
