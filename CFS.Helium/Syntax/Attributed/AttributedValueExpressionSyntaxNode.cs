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
                        if ((funcValueType.ReturnValueType is IntegerValueType &&
                            valueType is SequenceValueType) || (valueType is FunctionValueType &&
                            ((FunctionValueType)valueType).ReturnValueType is IntegerValueType))
                        {
                            if (valueType is FunctionValueType _funcValueType)
                            {
                                return Context.GetFunctionValueType(funcValueType.ReturnValueType, _funcValueType.Multiplicity);
                            }
                            else
                            {
                                return valueType;
                            }
                        }
                        else if (valueType is IntegerValueType || valueType is UndefinedValueType)
                        {
                            return funcValueType.ReturnValueType;
                        }
                        else if (funcValueType.ReturnValueType is IntegerValueType)
                        {
                            throw new ParserException($"Invalid function invocation around {valueToken}: last argument must be an integer, sequence, or integer valued function.");
                        }
                        else
                        {
                            throw new ParserException($"Invalid function invocation around {valueToken}: last argument must be an integer.");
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
            else if (leftExprType is UndefinedValueType)
            {
                if (valueType is SequenceValueType)
                {
                    return Context.SequenceValueType;
                }
                else
                {
                    return Context.UndefinedValueType;
                }
            }
            else
            {
                throw new ParserException($"Attempted invocation of a simple value around {valueToken}, expected function value instead.");
            }
        }

        public override (ExpressionSyntax, ValueType) Transform(ExpressionSyntax leftExpr)
        {
            (ExpressionSyntax expr, ValueType valueType) = TransformCore();
            if (valueType is SequenceValueType && leftExpr != null)
            {
                InvocationExpressionSyntax invoc = leftExpr as InvocationExpressionSyntax ?? 
                    SyntaxFactory.InvocationExpression(leftExpr);
                MemberAccessExpressionSyntax selectManyExpr = SyntaxFactory.MemberAccessExpression(
                        SyntaxKind.SimpleMemberAccessExpression, expr,
                        SyntaxFactory.GenericName("SelectMany")
                        .AddTypeArgumentListArguments(
                            SyntaxFactory.ParseTypeName("int"),
                            SyntaxFactory.ParseTypeName("int")
                        ));
                return (SyntaxFactory.InvocationExpression(selectManyExpr)
                    .AddArgumentListArguments(SyntaxFactory.Argument(
                        SyntaxFactory.SimpleLambdaExpression(SyntaxFactory.Parameter(SyntaxFactory.Identifier("i")))
                        .WithExpressionBody(valueType is SequenceValueType ?
                        (ExpressionSyntax)SyntaxFactory.CollectionExpression()
                        .AddElements(SyntaxFactory.ExpressionElement(
                            invoc.AddArgumentListArguments(
                            SyntaxFactory.Argument(SyntaxFactory.IdentifierName("i")
                        )))) :
                        invoc.AddArgumentListArguments(
                            SyntaxFactory.Argument(SyntaxFactory.IdentifierName("i")
                        ))))), valueType);
            }
            else if (leftExpr is InvocationExpressionSyntax invoc)
            {
                if (valueType is FunctionValueType)
                {
                    return (expr, valueType);
                }
                else if (invoc.Expression is ParenthesizedExpressionSyntax)
                {
                    return (invoc.AddArgumentListArguments(SyntaxFactory.Argument(SyntaxFactory.ParseExpression($"new Lazy<int>(() => {expr})"))), valueType);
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
                    ? SyntaxFactory.ParseExpression($"new Lazy<int>(() => {expr})")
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