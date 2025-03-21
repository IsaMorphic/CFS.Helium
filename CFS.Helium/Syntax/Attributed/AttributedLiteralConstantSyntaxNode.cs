using CFS.Helium.Analysis;
using CFS.Helium.Parsing;

namespace CFS.Helium.Syntax.Attributed
{
    public class AttributedLiteralConstantSyntaxNode : AttributedValueExpressionSyntaxNode
    {
        public int Value => Inner.Value;

        public Token ValueToken => Inner.ValueToken;

        public new LiteralConstantSyntaxNode Inner => (LiteralConstantSyntaxNode)base.Inner;

        internal AttributedLiteralConstantSyntaxNode(Context context, LiteralConstantSyntaxNode inner) : base(context, inner)
        {
        }

        protected override (ValueType, Token) GetValueTypeCore()
        {
            return (Context.IntegerValueType, ValueToken);
        }
    }
}
