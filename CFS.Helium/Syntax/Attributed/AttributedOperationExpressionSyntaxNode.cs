using CFS.Helium.Analysis;
using CFS.Helium.Parsing;
using Microsoft.CodeAnalysis.CSharp;
using Microsoft.CodeAnalysis.CSharp.Syntax;

namespace CFS.Helium.Syntax.Attributed
{
    public class AttributedOperationExpressionSyntaxNode : AttributedValueExpressionSyntaxNode
    {
        public Token OperationToken => Inner.OperationToken;

        public OperationKind OperationKind => Inner.OperationKind;

        public new OperationExpressionSyntaxNode Inner =>
            (OperationExpressionSyntaxNode)base.Inner;

        internal AttributedOperationExpressionSyntaxNode(Context context, OperationExpressionSyntaxNode inner) : base(context, inner)
        {
        }

        protected override (ValueType, Token) GetValueTypeCore()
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
                    return (Context.GetFunctionValueType(Context.IntegerValueType, 2), OperationToken);
                case OperationKind.Range:
                    return (Context.GetFunctionValueType(Context.SequenceValueType, 2), OperationToken);
                case OperationKind.Select:
                    return (Context.GetFunctionValueType(Context.IntegerValueType, 3), OperationToken);
                default:
                    throw new ParserException($"Unrecognized operation: {OperationToken}");
            }
        }

        protected override (ExpressionSyntax, ValueType) TransformCore()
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
            (ValueType valueType, Token _) = GetValueTypeCore();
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
                            valueType.Transform(),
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
                            valueType.Transform(),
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
                        valueType.Transform(),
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

            return (expr, valueType);
        }
    }
}
