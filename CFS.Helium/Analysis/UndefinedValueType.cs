using Microsoft.CodeAnalysis.CSharp.Syntax;
using System;

namespace CFS.Helium.Analysis
{
    public class UndefinedValueType : ValueType
    {
        public override ValueTypeKind Kind => ValueTypeKind.UndefinedValue;

        public override TypeSyntax Transform()
        {
            throw new ArgumentException("UndefinedValueType has no practical mapping.");
        }
    }
}

