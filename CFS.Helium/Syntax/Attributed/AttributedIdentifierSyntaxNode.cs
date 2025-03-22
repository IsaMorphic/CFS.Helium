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

        protected override ExpressionSyntax TransformCore()
        {
            return SyntaxFactory.IdentifierName(Name);
        }
    }
}