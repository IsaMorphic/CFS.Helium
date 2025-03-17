namespace CFS.Helium.Analysis
{
    public class FunctionValueType : ValueType
    {
        public ValueType ReturnValueType { get; }

        public int Multiplicity { get; }

        public override ValueTypeKind Kind => ValueTypeKind.FunctionValue;

        public FunctionValueType(ValueType returnValueType, int multiplicity) 
        {
            Multiplicity = multiplicity;
            ReturnValueType = returnValueType;
        }
    }
}
