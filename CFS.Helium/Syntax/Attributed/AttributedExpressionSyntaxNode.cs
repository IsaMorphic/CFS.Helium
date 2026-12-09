using CFS.Helium.Analysis;
using Microsoft.CodeAnalysis.CSharp.Syntax;

namespace CFS.Helium.Syntax.Attributed
{
    public abstract class AttributedExpressionSyntaxNode
    {
        public Context Context { get; }

        public ExpressionSyntaxNode Inner { get; }

        internal AttributedExpressionSyntaxNode(Context context, ExpressionSyntaxNode inner)
        {
            Context = context;
            Inner = inner;
        }

        public abstract ValueType GetValueType(ValueType leftExprType);

        public abstract (ExpressionSyntax, ValueType) Transform(ExpressionSyntax leftExpr, ValueType leftExprType);
    }
}