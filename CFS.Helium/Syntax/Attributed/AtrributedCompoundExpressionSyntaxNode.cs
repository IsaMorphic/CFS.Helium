using CFS.Helium.Analysis;
using CFS.Helium.Parsing;

namespace CFS.Helium.Syntax.Attributed;

public class AttributedCompoundExpressionSyntaxNode : AttributedExpressionSyntaxNode
{
    public AttributedValueExpressionSyntaxNode Value { get; }

    public AttributedExpressionSyntaxNode? Expression { get; }

    public new CompoundExpressionSyntaxNode Inner => 
        (CompoundExpressionSyntaxNode)base.Inner;

    public AttributedCompoundExpressionSyntaxNode(Context context, CompoundExpressionSyntaxNode inner) : base(context, inner)
    {
        Value = inner.Value.CreateAttributed(context);
        Expression = inner.Expression?.CreateAttributed(context);
    }

    public override ValueType GetValueType()
    {
        if(Value.GetValueType() is FunctionValueType funcValueType)
        {
            switch(funcValueType.Multiplicity)
            {
                case 0:
                    throw new ParserException($"Invalid function value type. This is a bug!!");
                case 1:
                    if(funcValueType.ReturnValueType is IntegerValueType && 
                        Expression?.GetValueType() is SequenceValueType)
                    {
                        return Context.SequenceValueType;
                    }
                    else if(Expression?.GetValueType() is IntegerValueType)
                    {
                        return funcValueType.ReturnValueType;
                    }
                    else if(funcValueType.ReturnValueType is SequenceValueType)
                    {
                        throw new ParserException("Invalid function invocation: last argument must be an integer.");
                    }
                    else 
                    {
                        throw new ParserException("Invalid function invocation: last argument must be an integer or a sequence.");
                    }
                default:
                    return Context.GetFunctionValueType(funcValueType.ReturnValueType, funcValueType.Multiplicity - 1);
            }
        }
        else
        {
            throw new ParserException($"Attempted invocation of a simple value, expected function value instead.");
        }
    }
}
