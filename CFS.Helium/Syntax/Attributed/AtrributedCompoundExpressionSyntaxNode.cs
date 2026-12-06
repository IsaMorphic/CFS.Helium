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

        public override (ExpressionSyntax, ValueType) Transform(ExpressionSyntax leftExpr)
        {
            (ExpressionSyntax expr, ValueType exprType) = Value.Transform(leftExpr);
            (ExpressionSyntax rightExpr, ValueType rightExprType) = Expression?.Transform(expr) ?? (expr, exprType);
            if (rightExprType is SequenceValueType && exprType is FunctionValueType && leftExpr != null)
            {
                InvocationExpressionSyntax invoc = leftExpr as InvocationExpressionSyntax ??
                    SyntaxFactory.InvocationExpression(leftExpr);
                MemberAccessExpressionSyntax selectManyExpr = SyntaxFactory.MemberAccessExpression(
                        SyntaxKind.SimpleMemberAccessExpression, rightExpr,
                        SyntaxFactory.GenericName("SelectMany")
                        .AddTypeArgumentListArguments(
                            SyntaxFactory.ParseTypeName("long"),
                            SyntaxFactory.ParseTypeName("long")
                        ));
                return (SyntaxFactory.InvocationExpression(selectManyExpr)
                    .AddArgumentListArguments(SyntaxFactory.Argument(
                        SyntaxFactory.SimpleLambdaExpression(SyntaxFactory.Parameter(SyntaxFactory.Identifier("i")))
                        .WithExpressionBody(exprType is SequenceValueType ?
                        invoc.AddArgumentListArguments(
                            SyntaxFactory.Argument(SyntaxFactory.IdentifierName("i")
                        )) :
                        (ExpressionSyntax)SyntaxFactory.CollectionExpression()
                        .AddElements(SyntaxFactory.ExpressionElement(
                            invoc.AddArgumentListArguments(
                            SyntaxFactory.Argument(SyntaxFactory.IdentifierName("i")
                        ))))))), Context.SequenceValueType);
            }
            else if (leftExpr is InvocationExpressionSyntax invoc && exprType is FunctionValueType)
            {
                if (invoc.Expression is ParenthesizedExpressionSyntax)
                {
                    return (invoc.AddArgumentListArguments(SyntaxFactory.Argument(SyntaxFactory.ParseExpression($"new Lazy<long>(() => {rightExpr})"))), rightExprType);
                }
                else
                {
                    return (invoc.AddArgumentListArguments(SyntaxFactory.Argument(rightExpr)), rightExprType);
                }
            }
            else if (leftExpr != null && expr is InvocationExpressionSyntax && exprType is FunctionValueType)
            {
                invoc = (InvocationExpressionSyntax)expr;
                (rightExpr, rightExprType) = Expression?.Transform(invoc
                    .ArgumentList.Arguments[invoc.ArgumentList.Arguments.Count - 1]
                    .Expression) ?? (invoc, exprType);
                return leftExpr is InvocationExpressionSyntax leftInvoc
                    ? (leftInvoc.AddArgumentListArguments(SyntaxFactory.Argument(rightExpr)), rightExprType)
                    : (SyntaxFactory.InvocationExpression(leftExpr)
                        .AddArgumentListArguments(SyntaxFactory.Argument(rightExpr)), rightExprType);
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
