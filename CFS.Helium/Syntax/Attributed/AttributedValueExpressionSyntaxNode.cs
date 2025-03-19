using CFS.Helium.Analysis;
using CFS.Helium.Parsing;

namespace CFS.Helium.Syntax.Attributed;

public abstract class AttributedValueExpressionSyntaxNode : AttributedExpressionSyntaxNode
{
    public new ValueExpressionSyntaxNode Inner => (ValueExpressionSyntaxNode)base.Inner;

    public AttributedValueExpressionSyntaxNode
        (Context context, ValueExpressionSyntaxNode inner) : base(context, inner)
    {
    }

    public override ValueType GetValueType(ValueType? leftExprType)
    {
        (ValueType valueType, Token valueToken) = GetValueTypeCore();
        if (leftExprType is null)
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
                        valueType is SequenceValueType)
                    {
                        return Context.SequenceValueType;
                    }
                    else if (valueType is IntegerValueType or UndefinedValueType)
                    {
                        return funcValueType.ReturnValueType;
                    }
                    else if (funcValueType.ReturnValueType is SequenceValueType)
                    {
                        throw new ParserException($"Invalid function invocation around {valueToken}: last argument must be an integer.");
                    }
                    else
                    {
                        throw new ParserException($"Invalid function invocation around {valueToken}: last argument must be an integer or a sequence.");
                    }
                default:
                    return Context.GetFunctionValueType(funcValueType.ReturnValueType, funcValueType.Multiplicity - 1);
            }
        }
        else
        {
            throw new ParserException($"Attempted invocation of a simple value around {valueToken}, expected function value instead.");
        }
    }

    protected abstract (ValueType, Token) GetValueTypeCore();
}
