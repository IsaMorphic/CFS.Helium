using CFS.Helium.Analysis;
using CFS.Helium.Parsing;
using CFS.Helium.Syntax.Attributed;

namespace CFS.Helium.Syntax
{
    public class CompoundExpressionSyntaxNode : ExpressionSyntaxNode,
        IAttributed<AttributedCompoundExpressionSyntaxNode>
    {
        public ValueExpressionSyntaxNode Value { get; }

        public ExpressionSyntaxNode Expression { get; }

        private CompoundExpressionSyntaxNode(ValueExpressionSyntaxNode value, ExpressionSyntaxNode expression)
        {
            Value = value;
            Expression = expression;
        }

        protected override AttributedExpressionSyntaxNode CreateAttributedCore(Context context) =>
            CreateAttributed(context);

        public new AttributedCompoundExpressionSyntaxNode CreateAttributed(Context context) =>
            new AttributedCompoundExpressionSyntaxNode(context, this);

        internal new static CompoundExpressionSyntaxNode Parse(Parser parser)
        {
            return new CompoundExpressionSyntaxNode(ValueExpressionSyntaxNode.Parse(parser), ExpressionSyntaxNode.Parse(parser));
        }
    }
}
