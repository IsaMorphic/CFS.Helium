using Microsoft.CodeAnalysis.CSharp.Syntax;

namespace CFS.Helium.Analysis
{
    public abstract class ValueType
    {
        public abstract ValueTypeKind Kind { get; }

        public abstract TypeSyntax Transform();
    }
}
