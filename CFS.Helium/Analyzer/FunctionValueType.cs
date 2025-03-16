namespace CFS.Helium.Analyzer
{
    public class FunctionValueType : ValueType
    {
        public int Multiplicity { get; }

        public ValueType ReturnValueType { get; }

        public override ValueTypeKind Kind => ValueTypeKind.FunctionValue;

        public FunctionValueType(int multiplicity, ValueType returnValueType) 
        {
            Multiplicity = multiplicity;
            ReturnValueType = returnValueType;
        }
    }
}
