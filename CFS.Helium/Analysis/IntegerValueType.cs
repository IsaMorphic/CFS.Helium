using Microsoft.CodeAnalysis.CSharp;
using Microsoft.CodeAnalysis.CSharp.Syntax;

namespace CFS.Helium.Analysis
{
    public class IntegerValueType : ValueType
    {
        public override ValueTypeKind Kind => ValueTypeKind.IntegerValue;

        public override TypeSyntax Transform()
        {
            return SyntaxFactory.ParseTypeName("BigInteger?");
        }
    }
}
