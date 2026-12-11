
using CFS.Helium.Analysis;
using CFS.Helium.Parsing;
using Microsoft.CodeAnalysis.CSharp;
using Microsoft.CodeAnalysis.CSharp.Syntax;

namespace CFS.Helium.Syntax.Attributed
{
    public abstract class AttributedValueExpressionSyntaxNode : AttributedExpressionSyntaxNode
    {
        public new ValueExpressionSyntaxNode Inner => (ValueExpressionSyntaxNode)base.Inner;

        internal AttributedValueExpressionSyntaxNode
            (Context context, ValueExpressionSyntaxNode inner) : base(context, inner)
        {
        }

        public override ValueType GetValueType(ValueType leftExprType)
        {
            (ValueType valueType, Token valueToken) = GetValueTypeCore();
            if (leftExprType == null)
            {
                return valueType;
            }
            else if (leftExprType is FunctionValueType funcValueType)
            {
                switch (funcValueType.Multiplicity)
                {
                    case 0:
                        throw new ParserException($"Invalid function value type around {valueToken}. This is a bug!!");
                    case 1:
                        if (valueType is FunctionValueType _funcValueType &&
                            (funcValueType.ReturnValueType is IntegerValueType ||
                            funcValueType.ReturnValueType is UndefinedValueType) &&
                            (_funcValueType.ReturnValueType is IntegerValueType ||
                            _funcValueType.ReturnValueType is UndefinedValueType))
                        {
                            return Context.GetFunctionValueType(_funcValueType.ReturnValueType, _funcValueType.Multiplicity);
                        }
                        else if (valueType is SequenceValueType && funcValueType.ReturnValueType is IntegerValueType)
                        {
                            return Context.SequenceValueType;
                        }
                        else if (valueType is IntegerValueType || valueType is UndefinedValueType)
                        {
                            return funcValueType.ReturnValueType;
                        }
                        else
                        {
                            throw new ParserException($"Last argument to sequence valued function must be an integer: {valueToken}");
                        }
                    default:
                        if (valueType is IntegerValueType || valueType is UndefinedValueType)
                        {
                            return Context.GetFunctionValueType(funcValueType.ReturnValueType, funcValueType.Multiplicity - 1);
                        }
                        else
                        {
                            throw new ParserException($"Attempt to pass a non-integer argument to a higher order function is invalid: {valueToken}");
                        }
                }
            }
            else
            {
                throw new ParserException($"Attempted invocation of a simple value around {valueToken}, expected function value instead.");
            }
        }

        public override (ExpressionSyntax, ValueType) Transform(ExpressionSyntax leftExpr, ValueType leftExprType)
        {
            (ExpressionSyntax expr, ValueType valueType) = TransformCore();
            if (((valueType as FunctionValueType)?.ReturnValueType ?? valueType)
                is SequenceValueType && leftExpr != null)
            {
                if ((leftExprType as FunctionValueType)?.Multiplicity == 1 &&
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
                        SyntaxKind.SimpleMemberAccessExpression, expr,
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
                if (valueType is IntegerValueType ||
                    invoc.Expression is ParenthesizedExpressionSyntax ||
                    (leftExprType as FunctionValueType)?.ReturnValueType is IntegerValueType)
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
                        valueType);
            }
            else if (leftExpr is InvocationExpressionSyntax invoc)
            {
                if (valueType is FunctionValueType)
                {
                    return (expr, valueType);
                }
                else if (invoc.Expression is ParenthesizedExpressionSyntax)
                {
                    return (invoc.AddArgumentListArguments(SyntaxFactory.Argument(SyntaxFactory.ParseExpression($"new Lazy<long>(() => {expr})"))), valueType);
                }
                else
                {
                    return (invoc.AddArgumentListArguments(SyntaxFactory.Argument(expr)), valueType);
                }
            }
            else if (leftExpr != null)
            {
                return (SyntaxFactory.InvocationExpression(leftExpr is CastExpressionSyntax ?
                    SyntaxFactory.ParenthesizedExpression(leftExpr) : leftExpr)
                    .AddArgumentListArguments(SyntaxFactory.Argument(leftExpr is CastExpressionSyntax
                    ? SyntaxFactory.ParseExpression($"new Lazy<long>(() => {expr})")
                    : expr)),
                    valueType);
            }
            else
            {
                return (expr, valueType);
            }
        }

        protected abstract (ValueType, Token) GetValueTypeCore();

        protected abstract (ExpressionSyntax, ValueType) TransformCore();
    }
}