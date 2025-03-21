using CFS.Helium.Analysis;
using CFS.Helium.Parsing;

namespace CFS.Helium.Syntax.Attributed
{
    public class AttributedWrappedExpressionSyntaxNode : AttributedValueExpressionSyntaxNode
    {
        public AttributedExpressionSyntaxNode Expression { get; }

        public Token ExpressionToken => Inner.ExpressionToken;

        public new WrappedExpressionSyntaxNode Inner =>
            (WrappedExpressionSyntaxNode)base.Inner;

        internal AttributedWrappedExpressionSyntaxNode(Context context, WrappedExpressionSyntaxNode inner) : base(context, inner)
        {
            Expression = Inner.Expression.CreateAttributed(context);
        }

        protected override (ValueType, Token) GetValueTypeCore()
        {
            return (Expression.GetValueType(null), ExpressionToken);
        }
    }
}
