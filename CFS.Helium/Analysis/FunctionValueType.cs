using Microsoft.CodeAnalysis.CSharp;
using Microsoft.CodeAnalysis.CSharp.Syntax;
using System.Collections.Generic;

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

        public override TypeSyntax Transform()
        {
            List<TypeSyntax> typeArgs = new List<TypeSyntax>();
            for (int i = 0; i < Multiplicity; i++)
            {
                typeArgs.Add(SyntaxFactory.ParseTypeName("Lazy<BigInteger?>"));
            }
            typeArgs.Add(ReturnValueType.Transform());
            return SyntaxFactory.GenericName("Func").AddTypeArgumentListArguments(typeArgs.ToArray());
        }
    }
}
