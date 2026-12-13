using Microsoft.CodeAnalysis.CSharp;
using Microsoft.CodeAnalysis.CSharp.Syntax;

namespace CFS.Helium.Analysis
{
    public class SequenceValueType : ValueType
    {
        public override ValueTypeKind Kind => ValueTypeKind.SequenceValue;

        public override TypeSyntax Transform()
        {
            return SyntaxFactory.ParseTypeName("IEnumerable<BigInteger?>");
        }
    }
}
