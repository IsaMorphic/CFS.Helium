using CFS.Helium.Analysis;
using CFS.Helium.Parsing;
using Microsoft.CodeAnalysis.CSharp;
using Microsoft.CodeAnalysis.CSharp.Syntax;

namespace CFS.Helium.Syntax.Attributed
{
    public class AttributedIdentifierSyntaxNode : AttributedValueExpressionSyntaxNode
    {
        public string Name => Inner.Name;

        public Token NameToken => Inner.NameToken;

        public new IdentifierSyntaxNode Inner => (IdentifierSyntaxNode)base.Inner;

        internal AttributedIdentifierSyntaxNode(Context context, IdentifierSyntaxNode inner) : base(context, inner)
        {
        }

        protected override (ValueType, Token) GetValueTypeCore()
        {
            if (Context.TryGetMapping(Name, out ValueDefinition valueDefinition))
            {
                return (valueDefinition.Type, NameToken);
            }
            else
            {
                throw new ParserException($"Found use of undefined identifier: {NameToken}");
            }
        }

        protected override (ExpressionSyntax, ValueType) TransformCore()
        {
            bool foundSymbol = Context.TryGetMapping(Name, out ValueDefinition def);
            if (foundSymbol && def.Module != null)
            {
                return (SyntaxFactory.ParseExpression($"{def.Module.Name}.{Name}"), def.Type);
            }
            else if (foundSymbol)
            {
                switch (def.Name)
                {
                    case "print":
                        return (SyntaxFactory.ParseExpression("Runtime.IO.Print"), def.Type);
                    case "read":
                        return (SyntaxFactory.ParseExpression("Runtime.IO.Read"), def.Type);
                    case "readN":
                        return (SyntaxFactory.ParseExpression("Runtime.IO.ReadN"), def.Type);
                    case "filter":
                        return (SyntaxFactory.ParseExpression("Runtime.Sequence.Filter"), def.Type);
                    default:
                        return (SyntaxFactory.IdentifierName(Name), def.Type);
                }
            }
            else
            {
                throw new System.ArgumentException($"Attempt to call {nameof(TransformCore)} on undefined symbol: \"{Name}\"");
            }
        }
    }
}