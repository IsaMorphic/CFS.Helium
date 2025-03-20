using System.Collections.Generic;
using System.Diagnostics.CodeAnalysis;

namespace CFS.Helium.Analysis;

public class Context
{
    private readonly Context? parent;

    private readonly Dictionary<string, ValueType> definedMappings;

    private readonly Dictionary<(ValueType, int), ValueType> funcValueTypes;

    public ValueType IntegerValueType { get; }

    public ValueType SequenceValueType { get; }

    public ValueType UndefinedValueType { get; }

    public ValueType GetFunctionValueType(ValueType returnValueType, int multiplicity)
    {
        if(parent is not null)
        {
            return parent.GetFunctionValueType(returnValueType, multiplicity);
        }

        if(!funcValueTypes.TryGetValue((returnValueType, multiplicity), out ValueType? valueType))
        {
            valueType = new FunctionValueType(returnValueType, multiplicity);
            funcValueTypes.Add((returnValueType, multiplicity), valueType);
        }
        return valueType;
    }

    public Context(Context? parent = null)
    {
        this.parent = parent;

        definedMappings = new Dictionary<string, ValueType>();
        funcValueTypes = new Dictionary<(ValueType, int), ValueType>();

        IntegerValueType = parent?.IntegerValueType ?? new IntegerValueType();
        SequenceValueType = parent?.SequenceValueType ?? new SequenceValueType();
        UndefinedValueType = parent?.UndefinedValueType ?? new UndefinedValueType();
    }

    public bool TryDefineMapping(string name, ValueType valueType)
    {
        return name == "_" || definedMappings.TryAdd(name, valueType);
    }

    public bool TryGetMapping(string name, [NotNullWhen(true)] out ValueType? valueType)
    {
        if(definedMappings.TryGetValue(name, out ValueType? thisValueType))
        {
            valueType = thisValueType;
            return true;
        }
        else if(parent is not null)
        {
            return parent.TryGetMapping(name, out valueType);
        }
        else
        {
            valueType = null;
            return false;
        }
    }
}
