using CFS.Helium.Syntax.Attributed;
using System;
using System.Collections.Generic;

namespace CFS.Helium.Analysis
{
    public class Context
    {
        private readonly Context parent;

        private readonly Dictionary<string, ValueDefinition> definedMappings;

        private readonly Dictionary<(ValueType, int), ValueType> funcValueTypes;

        public ValueType IntegerValueType { get; }

        public ValueType SequenceValueType { get; }

        public ValueType UndefinedValueType { get; }

        public ValueType GetFunctionValueType(ValueType returnValueType, int multiplicity)
        {
            if (parent != null)
            {
                return parent.GetFunctionValueType(returnValueType, multiplicity);
            }

            if (!funcValueTypes.TryGetValue((returnValueType, multiplicity), out ValueType valueType))
            {
                valueType = new FunctionValueType(returnValueType, multiplicity);
                funcValueTypes.Add((returnValueType, multiplicity), valueType);
            }
            return valueType;
        }

        public Context(Context parent = null)
        {
            definedMappings = new Dictionary<string, ValueDefinition>();
            funcValueTypes = new Dictionary<(ValueType, int), ValueType>();

            IntegerValueType = parent?.IntegerValueType ?? new IntegerValueType();
            SequenceValueType = parent?.SequenceValueType ?? new SequenceValueType();
            UndefinedValueType = parent?.UndefinedValueType ?? new UndefinedValueType();

            if (parent == null)
            {
                // IO
                TryDefineMapping("print", GetFunctionValueType(IntegerValueType, 1), null);
                TryDefineMapping("read", GetFunctionValueType(IntegerValueType, 1), null);
                TryDefineMapping("readn", GetFunctionValueType(SequenceValueType, 1), null);

                // Stack
                TryDefineMapping("create", GetFunctionValueType(IntegerValueType, 1), null);
                TryDefineMapping("delete", GetFunctionValueType(IntegerValueType, 1), null);
                TryDefineMapping("peek", GetFunctionValueType(IntegerValueType, 1), null);
                TryDefineMapping("pop", GetFunctionValueType(IntegerValueType, 1), null);
                TryDefineMapping("get", GetFunctionValueType(IntegerValueType, 2), null);
                TryDefineMapping("clear", GetFunctionValueType(IntegerValueType, 1), null);
                TryDefineMapping("count", GetFunctionValueType(IntegerValueType, 1), null);
                TryDefineMapping("push", GetFunctionValueType(IntegerValueType, 2), null);
                TryDefineMapping("rm", GetFunctionValueType(IntegerValueType, 2), null);
                TryDefineMapping("ins", GetFunctionValueType(IntegerValueType, 3), null);
                TryDefineMapping("set", GetFunctionValueType(IntegerValueType, 3), null);
                TryDefineMapping("iterate", GetFunctionValueType(SequenceValueType, 1), null);

                // Sequence
                TryDefineMapping("filter", GetFunctionValueType(SequenceValueType, 1), null);
            }
            else
            {
                this.parent = parent;
            }
        }

        public bool TryDefineMapping(string name, ValueType valueType, AttributedModuleSyntaxNode module)
        {
            if (name == "_")
            {
                return true;
            }
            else
            {
                try
                {
                    definedMappings.Add(name, new ValueDefinition(name, valueType, module));
                    return true;
                }
                catch (ArgumentException)
                {
                    if (definedMappings[name].Type is FunctionValueType funcValueType &&
                        funcValueType.ReturnValueType is UndefinedValueType)
                    {
                        definedMappings[name] = new ValueDefinition(name, valueType, module);
                        return true;
                    }
                    else
                    {
                        return false;
                    }
                }
            }
        }

        public bool TryGetMapping(string name, out ValueDefinition valueDefinition)
        {
            if (definedMappings.TryGetValue(name, out ValueDefinition _valueDefinition))
            {
                valueDefinition = _valueDefinition;
                return true;
            }
            else if (parent != null)
            {
                return parent.TryGetMapping(name, out valueDefinition);
            }
            else
            {
                valueDefinition = null;
                return false;
            }
        }
    }
}
