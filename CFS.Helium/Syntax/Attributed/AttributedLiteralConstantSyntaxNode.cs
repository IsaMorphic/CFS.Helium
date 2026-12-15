using CFS.Helium.Analysis;
using CFS.Helium.Parsing;
using Microsoft.CodeAnalysis.CSharp;
using Microsoft.CodeAnalysis.CSharp.Syntax;
using System.Numerics;

namespace CFS.Helium.Syntax.Attributed
{
    public class AttributedLiteralConstantSyntaxNode : AttributedValueExpressionSyntaxNode
    {
        public BigInteger? Value => Inner.Value;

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
            ExpressionSyntax expr;
            if (Value is null)
            {
                expr = SyntaxFactory.LiteralExpression(SyntaxKind.NullLiteralExpression);
            }
            else if (Value >= long.MinValue && Value <= long.MaxValue)
            {
                expr = SyntaxFactory.LiteralExpression(SyntaxKind.NumericLiteralExpression, SyntaxFactory.Literal((long)Value));
            }
            else
            {
                expr = SyntaxFactory.ParseExpression($"BigInteger.Parse(\"{Value}\")");
            }

            return (expr, Context.IntegerValueType);
        }
    }
}
