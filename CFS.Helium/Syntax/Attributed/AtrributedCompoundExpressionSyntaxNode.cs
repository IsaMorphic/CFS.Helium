using System.Linq.Expressions;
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

        public override (ExpressionSyntax, ValueType) Transform(ExpressionSyntax leftExpr, ValueType leftExprType)
        {
            (ExpressionSyntax expr, ValueType exprType) = Value.Transform(leftExpr, leftExprType);
            (ExpressionSyntax rightExpr, ValueType rightExprType) = Expression?.Transform(expr, exprType) ?? (expr, exprType);
            if (leftExpr != null &&
                ((rightExprType is SequenceValueType && exprType is FunctionValueType) ||
                ((exprType as FunctionValueType)?.ReturnValueType ?? exprType) is SequenceValueType))
            {
                if((leftExprType as FunctionValueType)?.Multiplicity == 1 &&
                    leftExpr is InvocationExpressionSyntax invoc && 
                    invoc.ArgumentList.Arguments.Count > 0)
                { 
                    ExpressionSyntax lastArgExpr = ((InvocationExpressionSyntax)leftExpr)
                        .ArgumentList.Arguments.Last()?.Expression;
                    invoc = lastArgExpr as InvocationExpressionSyntax ??
                        SyntaxFactory.InvocationExpression(lastArgExpr);
                }
                else
                {
                    invoc = leftExpr as InvocationExpressionSyntax ??
                        SyntaxFactory.InvocationExpression(leftExpr);
                }

                if (invoc.Expression is MemberAccessExpressionSyntax access &&
                    access.Name.Identifier.Text == "SelectMany")
                {
                    invoc = access.Expression as InvocationExpressionSyntax ??
                    SyntaxFactory.InvocationExpression(access.Expression);
                }

                MemberAccessExpressionSyntax selectManyExpr = SyntaxFactory.MemberAccessExpression(
                        SyntaxKind.SimpleMemberAccessExpression, rightExpr,
                        SyntaxFactory.GenericName("SelectMany")
                        .AddTypeArgumentListArguments(
                            SyntaxFactory.ParseTypeName("long"),
                            SyntaxFactory.ParseTypeName("long")
                            ));

                invoc = invoc.AddArgumentListArguments(
                    invoc.Expression is ParenthesizedExpressionSyntax ?
                    SyntaxFactory.Argument(SyntaxFactory.ParseExpression("new Lazy<long>(() => i)")) :
                    SyntaxFactory.Argument(SyntaxFactory.IdentifierName("i"))
                    );

                ExpressionSyntax bodyExpr;
                if (rightExprType is IntegerValueType ||
                    invoc.Expression is ParenthesizedExpressionSyntax ||
                    (exprType as FunctionValueType)?.ReturnValueType is IntegerValueType)
                {
                    bodyExpr = SyntaxFactory.CollectionExpression()
                        .AddElements(SyntaxFactory.ExpressionElement(invoc));
                }
                else
                {
                    bodyExpr = invoc;
                }

                return (SyntaxFactory.InvocationExpression(selectManyExpr)
                    .AddArgumentListArguments(SyntaxFactory.Argument(
                        SyntaxFactory.SimpleLambdaExpression(SyntaxFactory.Parameter(SyntaxFactory.Identifier("i")))
                        .WithExpressionBody(bodyExpr))),
                        rightExprType);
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
                    .Expression, exprType) ?? (invoc, exprType);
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
                return Expression?.Transform(invoc, exprType) ?? (invoc, exprType);
            }
            else
            {
                return Expression?.Transform(expr, exprType) ?? (expr, exprType);
            }
        }
    }
}
