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

        public override ValueType GetValueType(ValueType leftExprType)
        {
            ValueType valueType;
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
                    valueType = Context.GetFunctionValueType(Context.IntegerValueType, 2);
                    break;
                case OperationKind.Range:
                    valueType = Context.GetFunctionValueType(Context.SequenceValueType, 2);
                    break;
                case OperationKind.Select:
                    valueType = Context.GetFunctionValueType(Context.IntegerValueType, 3);
                    break;
                default:
                    throw new ParserException($"Unrecognized operation: {OperationToken}");
            }

            return Expression?.GetValueType(valueType) ?? valueType;
        }

        public override ExpressionSyntax Transform(ExpressionSyntax leftExpr)
        {
            int degree;
            SyntaxKind syntaxKind;
            switch (OperationKind)
            {
                case OperationKind.Add:
                    degree = 2;
                    syntaxKind = SyntaxKind.AddExpression;
                    break;
                case OperationKind.Subtract:
                    degree = 2;
                    syntaxKind = SyntaxKind.SubtractExpression;
                    break;
                case OperationKind.Multiply:
                    degree = 2;
                    syntaxKind = SyntaxKind.MultiplyExpression;
                    break;
                case OperationKind.Divide:
                    degree = 2;
                    syntaxKind = SyntaxKind.DivideExpression;
                    break;
                case OperationKind.LessThan:
                    degree = 2;
                    syntaxKind = SyntaxKind.LessThanExpression;
                    break;
                case OperationKind.GreaterThan:
                    degree = 2;
                    syntaxKind = SyntaxKind.GreaterThanExpression;
                    break;
                case OperationKind.LessThanEqual:
                    degree = 2;
                    syntaxKind = SyntaxKind.LessThanOrEqualExpression;
                    break;
                case OperationKind.GreaterThanEqual:
                    degree = 2;
                    syntaxKind = SyntaxKind.GreaterThanOrEqualExpression;
                    break;
                case OperationKind.Equal:
                    degree = 2;
                    syntaxKind = SyntaxKind.EqualsExpression;
                    break;
                case OperationKind.NotEqual:
                    degree = 2;
                    syntaxKind = SyntaxKind.NotEqualsExpression;
                    break;
                case OperationKind.Range:
                    degree = 2;
                    syntaxKind = SyntaxKind.None;
                    break;
                case OperationKind.Select:
                    degree = 3;
                    syntaxKind = SyntaxKind.ConditionalExpression;
                    break;
                default:
                    degree = 0;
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
                    else 
                    {
                        expr = SyntaxFactory.ParenthesizedLambdaExpression(
                            SyntaxFactory.ParameterList().AddParameters(
                                SyntaxFactory.Parameter(SyntaxFactory.Identifier("a")),
                                SyntaxFactory.Parameter(SyntaxFactory.Identifier("b"))
                                ),
                            SyntaxFactory.BinaryExpression(syntaxKind,
                                SyntaxFactory.IdentifierName("a"),
                                SyntaxFactory.IdentifierName("b"))
                            );
                    }
                    break;
                case 3:
                    expr = SyntaxFactory.ParenthesizedLambdaExpression(
                        SyntaxFactory.ParameterList().AddParameters(
                            SyntaxFactory.Parameter(SyntaxFactory.Identifier("a")),
                            SyntaxFactory.Parameter(SyntaxFactory.Identifier("b")),
                            SyntaxFactory.Parameter(SyntaxFactory.Identifier("c"))
                            ),
                        SyntaxFactory.ConditionalExpression(
                            SyntaxFactory.BinaryExpression(
                                SyntaxKind.EqualsExpression,
                                SyntaxFactory.IdentifierName("c"),
                                SyntaxFactory.LiteralExpression(
                                    SyntaxKind.NumericLiteralExpression, 
                                    SyntaxFactory.Literal(0)
                                    )),
                            SyntaxFactory.IdentifierName("a"),
                            SyntaxFactory.IdentifierName("b"))
                        );
                    break;
                default:
                    throw new System.ArgumentException($"Unrecognized OperationKind near {OperationToken}");
            }

            return Expression?.Transform(expr) ?? expr;
        }
    }
}
