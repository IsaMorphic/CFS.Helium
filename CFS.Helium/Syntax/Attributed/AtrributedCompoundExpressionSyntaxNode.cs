using CFS.Helium.Analysis;
using CFS.Helium.Parsing;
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

        public override (ExpressionSyntax, ValueType) Transform(ExpressionSyntax leftExpr)
        {
            (ExpressionSyntax expr, ValueType exprType) = Value.Transform(leftExpr);
            if (leftExpr is InvocationExpressionSyntax invoc && exprType is FunctionValueType)
            {
                (ExpressionSyntax rightExpr, ValueType rightExprType) = Expression?.Transform(expr) ?? (expr, exprType);
                if (invoc.Expression is ParenthesizedExpressionSyntax)
                {
                    return (invoc.AddArgumentListArguments(SyntaxFactory.Argument(SyntaxFactory.ParseExpression($"new Lazy<int>(() => {rightExpr})"))), rightExprType);
                }
                else 
                {
                    return (invoc.AddArgumentListArguments(SyntaxFactory.Argument(rightExpr)), rightExprType);
                }
            }
            else if (exprType is FunctionValueType)
            {
                invoc = SyntaxFactory.InvocationExpression(
                    expr is ParenthesizedExpressionSyntax pExpr
                    ? pExpr.Expression : (expr is CastExpressionSyntax
                    ? SyntaxFactory.ParenthesizedExpression(expr) : expr
                    ));
                return Expression?.Transform(invoc) ?? (invoc, exprType);
            }
            else
            {
                return Expression?.Transform(expr) ?? (expr, exprType);
            }
        }
    }
}
