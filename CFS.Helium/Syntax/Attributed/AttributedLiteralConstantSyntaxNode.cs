using CFS.Helium.Analysis;
using CFS.Helium.Parsing;
using Microsoft.CodeAnalysis.CSharp;
using Microsoft.CodeAnalysis.CSharp.Syntax;

namespace CFS.Helium.Syntax.Attributed
{
    public class AttributedLiteralConstantSyntaxNode : AttributedValueExpressionSyntaxNode
    {
        public long Value => Inner.Value;

        public Token ValueToken => Inner.ValueToken;

        public new LiteralConstantSyntaxNode Inner => (LiteralConstantSyntaxNode)base.Inner;

        internal AttributedLiteralConstantSyntaxNode(Context context, LiteralConstantSyntaxNode inner) : base(context, inner)
        {
        }

        protected override (ValueType, Token) GetValueTypeCore()
        {
            return (Context.IntegerValueType, ValueToken);
        }

        protected override (ExpressionSyntax, ValueType) TransformCore()
        {
            return (SyntaxFactory.LiteralExpression(SyntaxKind.NumericLiteralExpression, SyntaxFactory.Literal(Value)), Context.IntegerValueType);
        }
    }
}
