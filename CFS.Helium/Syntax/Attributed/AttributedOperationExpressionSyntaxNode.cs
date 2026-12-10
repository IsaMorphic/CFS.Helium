using CFS.Helium.Analysis;
using CFS.Helium.Parsing;
using Microsoft.CodeAnalysis.CSharp;
using Microsoft.CodeAnalysis.CSharp.Syntax;

namespace CFS.Helium.Syntax.Attributed
{
    public class AttributedOperationExpressionSyntaxNode : AttributedExpressionSyntaxNode
    {
        public Token OperationToken => Inner.OperationToken;

        public OperationKind OperationKind => Inner.OperationKind;

        public AttributedExpressionSyntaxNode Expression { get; }

        public new OperationExpressionSyntaxNode Inner =>
            (OperationExpressionSyntaxNode)base.Inner;

        internal AttributedOperationExpressionSyntaxNode(Context context, OperationExpressionSyntaxNode inner) : base(context, inner)
        {
            Expression = Inner.Expression?.CreateAttributed(context);
        }

        private ValueType GetValueTypeCore()
        {
            switch (OperationKind)
            {
                case OperationKind.Add:
                case OperationKind.Subtract:
                case OperationKind.Multiply:
                case OperationKind.Divide:
                case OperationKind.LessThan:
                case OperationKind.GreaterThan:
                case OperationKind.LessThanEqual:
                case OperationKind.GreaterThanEqual:
                case OperationKind.Equal:
                case OperationKind.NotEqual:
                    return Context.GetFunctionValueType(Context.IntegerValueType, 2);
                case OperationKind.Range:
                    return Context.GetFunctionValueType(Context.SequenceValueType, 2);
                case OperationKind.Select:
                    return Context.GetFunctionValueType(Context.IntegerValueType, 3);
                default:
                    throw new ParserException($"Unrecognized operation: {OperationToken}");
            }
        }

        public override ValueType GetValueType(ValueType leftExprType)
        {
            ValueType valueType = GetValueTypeCore();
            return Expression?.GetValueType(valueType) ?? valueType;
        }

        public override (ExpressionSyntax, ValueType) Transform(ExpressionSyntax leftExpr, ValueType leftExprType)
        {
            int degree;
            bool conditionalFlag;
            SyntaxKind syntaxKind;
            switch (OperationKind)
            {
                case OperationKind.Add:
                    degree = 2;
                    conditionalFlag = false;
                    syntaxKind = SyntaxKind.AddExpression;
                    break;
                case OperationKind.Subtract:
                    degree = 2;
                    conditionalFlag = false;
                    syntaxKind = SyntaxKind.SubtractExpression;
                    break;
                case OperationKind.Multiply:
                    degree = 2;
                    conditionalFlag = false;
                    syntaxKind = SyntaxKind.MultiplyExpression;
                    break;
                case OperationKind.Divide:
                    degree = 2;
                    conditionalFlag = false;
                    syntaxKind = SyntaxKind.DivideExpression;
                    break;
                case OperationKind.LessThan:
                    degree = 2;
                    conditionalFlag = true;
                    syntaxKind = SyntaxKind.LessThanExpression;
                    break;
                case OperationKind.GreaterThan:
                    degree = 2;
                    conditionalFlag = true;
                    syntaxKind = SyntaxKind.GreaterThanExpression;
                    break;
                case OperationKind.LessThanEqual:
                    degree = 2;
                    conditionalFlag = true;
                    syntaxKind = SyntaxKind.LessThanOrEqualExpression;
                    break;
                case OperationKind.GreaterThanEqual:
                    degree = 2;
                    conditionalFlag = true;
                    syntaxKind = SyntaxKind.GreaterThanOrEqualExpression;
                    break;
                case OperationKind.Equal:
                    degree = 2;
                    conditionalFlag = true;
                    syntaxKind = SyntaxKind.EqualsExpression;
                    break;
                case OperationKind.NotEqual:
                    degree = 2;
                    conditionalFlag = true;
                    syntaxKind = SyntaxKind.NotEqualsExpression;
                    break;
                case OperationKind.Range:
                    degree = 2;
                    conditionalFlag = false;
                    syntaxKind = SyntaxKind.None;
                    break;
                case OperationKind.Select:
                    degree = 3;
                    conditionalFlag = false;
                    syntaxKind = SyntaxKind.ConditionalExpression;
                    break;
                default:
                    degree = 0;
                    conditionalFlag = false;
                    syntaxKind = SyntaxKind.None;
                    break;
            }

            ExpressionSyntax expr;
            switch (degree)
            {
                case 2:
                    if (syntaxKind == SyntaxKind.None)
                    {
                        expr = SyntaxFactory.ParseExpression("Runtime.Sequence.Range");
                    }
                    else if (conditionalFlag)
                    {
                        expr = SyntaxFactory.CastExpression(
                            GetValueTypeCore().Transform(),
                            SyntaxFactory.ParenthesizedExpression(
                            SyntaxFactory.ParenthesizedLambdaExpression(
                            SyntaxFactory.ParameterList().AddParameters(
                                SyntaxFactory.Parameter(SyntaxFactory.Identifier("a")).WithType(SyntaxFactory.ParseTypeName("Lazy<long>")),
                                SyntaxFactory.Parameter(SyntaxFactory.Identifier("b")).WithType(SyntaxFactory.ParseTypeName("Lazy<long>"))
                                ),
                            SyntaxFactory.ConditionalExpression(
                                SyntaxFactory.BinaryExpression(syntaxKind,
                                    SyntaxFactory.ParseExpression("a.Value"),
                                    SyntaxFactory.ParseExpression("b.Value")),
                                SyntaxFactory.ParseExpression("b.Value"),
                                SyntaxFactory.LiteralExpression(SyntaxKind.NumericLiteralExpression, SyntaxFactory.Literal(long.MinValue)))
                                )));
                    }
                    else
                    {
                        expr = SyntaxFactory.CastExpression(
                            GetValueTypeCore().Transform(),
                            SyntaxFactory.ParenthesizedExpression(
                            SyntaxFactory.ParenthesizedLambdaExpression(
                            SyntaxFactory.ParameterList().AddParameters(
                                SyntaxFactory.Parameter(SyntaxFactory.Identifier("a")).WithType(SyntaxFactory.ParseTypeName("Lazy<long>")),
                                SyntaxFactory.Parameter(SyntaxFactory.Identifier("b")).WithType(SyntaxFactory.ParseTypeName("Lazy<long>"))
                                ),
                            SyntaxFactory.BinaryExpression(syntaxKind,
                                SyntaxFactory.ParseExpression("a.Value"),
                                SyntaxFactory.ParseExpression("b.Value"))
                            )));
                    }
                    break;
                case 3:
                    expr = SyntaxFactory.CastExpression(
                        GetValueTypeCore().Transform(),
                        SyntaxFactory.ParenthesizedExpression(
                        SyntaxFactory.ParenthesizedLambdaExpression(
                        SyntaxFactory.ParameterList().AddParameters(
                            SyntaxFactory.Parameter(SyntaxFactory.Identifier("a")).WithType(SyntaxFactory.ParseTypeName("Lazy<long>")),
                            SyntaxFactory.Parameter(SyntaxFactory.Identifier("b")).WithType(SyntaxFactory.ParseTypeName("Lazy<long>")),
                            SyntaxFactory.Parameter(SyntaxFactory.Identifier("c")).WithType(SyntaxFactory.ParseTypeName("Lazy<long>"))
                            ),
                        SyntaxFactory.ConditionalExpression(
                            SyntaxFactory.BinaryExpression(
                                SyntaxKind.NotEqualsExpression,
                                SyntaxFactory.ParseExpression("c.Value"),
                                SyntaxFactory.LiteralExpression(
                                    SyntaxKind.NumericLiteralExpression,
                                    SyntaxFactory.Literal(long.MinValue)
                                    )),
                            SyntaxFactory.ParseExpression("a.Value"),
                            SyntaxFactory.ParseExpression("b.Value"))
                        )));
                    break;
                default:
                    throw new System.ArgumentException($"Unrecognized OperationKind near {OperationToken}");
            }

            (ExpressionSyntax _expr, ValueType _valueType) =
                    Expression?.Transform(expr, GetValueType(leftExprType)) ?? (expr, GetValueType(leftExprType));
            if ((syntaxKind == SyntaxKind.None || _valueType is SequenceValueType) && leftExpr != null)
            {
                InvocationExpressionSyntax invoc = leftExpr as InvocationExpressionSyntax ??
                    SyntaxFactory.InvocationExpression(leftExpr);

                if (invoc.Expression is MemberAccessExpressionSyntax access &&
                    access.Name.Identifier.Text == "SelectMany")
                {
                    invoc = access.Expression as InvocationExpressionSyntax ??
                    SyntaxFactory.InvocationExpression(access.Expression);
                }

                MemberAccessExpressionSyntax selectManyExpr = SyntaxFactory.MemberAccessExpression(
                        SyntaxKind.SimpleMemberAccessExpression, _expr,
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
                if (invoc.Expression is ParenthesizedExpressionSyntax || 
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
                        Context.SequenceValueType);
            }
            else if (leftExpr is InvocationExpressionSyntax invoc)
            {
                if (invoc.Expression is ParenthesizedExpressionSyntax)
                {
                    return (invoc.AddArgumentListArguments(SyntaxFactory.Argument(SyntaxFactory.ParseExpression($"new Lazy<long>(() => {_expr})"))), _valueType);
                }
                else
                {
                    return (invoc.AddArgumentListArguments(SyntaxFactory.Argument(_expr)), _valueType);
                }
            }
            else
            {
                return (_expr, _valueType);
            }
        }
    }
}
