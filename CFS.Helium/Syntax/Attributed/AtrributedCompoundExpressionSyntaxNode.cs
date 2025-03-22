using CFS.Helium.Analysis;
using Microsoft.CodeAnalysis.CSharp;
using Microsoft.CodeAnalysis.CSharp.Syntax;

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

        public override ExpressionSyntax Transform(ExpressionSyntax leftExpr)
        {
            ExpressionSyntax expr = Value.Transform(leftExpr);
            if (leftExpr is InvocationExpressionSyntax invoc && expr is LambdaExpressionSyntax)
            {
                return invoc.AddArgumentListArguments(SyntaxFactory.Argument(Expression?.Transform(expr) ?? expr));
            }
            else 
            {
                return Expression?.Transform(expr) ?? expr;
            }
        }
    }
}
