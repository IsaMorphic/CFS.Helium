using CFS.Helium.Analysis;
using CFS.Helium.Parsing;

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
    }
}