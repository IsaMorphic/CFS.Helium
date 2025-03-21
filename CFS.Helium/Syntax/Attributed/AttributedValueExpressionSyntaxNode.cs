using CFS.Helium.Analysis;
using CFS.Helium.Parsing;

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
                        if (funcValueType.ReturnValueType is IntegerValueType &&
                            valueType is SequenceValueType || (valueType as FunctionValueType)
                            ?.ReturnValueType is IntegerValueType)
                        {
                            return valueType;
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
                        if (valueType is IntegerValueType)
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
                return Context.UndefinedValueType;
            }
            else
            {
                throw new ParserException($"Attempted invocation of a simple value around {valueToken}, expected function value instead.");
            }
        }

        protected abstract (ValueType, Token) GetValueTypeCore();
    }
}