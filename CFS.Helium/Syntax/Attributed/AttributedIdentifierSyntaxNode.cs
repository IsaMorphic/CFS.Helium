using CFS.Helium.Analysis;
using CFS.Helium.Parsing;

namespace CFS.Helium.Syntax.Attributed;

public class AttributedIdentifierSyntaxNode : AttributedValueExpressionSyntaxNode
{
    public string Name => Inner.Name;

    public Token NameToken => Inner.NameToken;

    public new IdentifierSyntaxNode Inner => (IdentifierSyntaxNode)base.Inner;

    public AttributedIdentifierSyntaxNode(Context context, IdentifierSyntaxNode inner) : base(context, inner)
    {
    }

    public override ValueType GetValueType()
    {
        if(Context.TryGetMapping(Name, out ValueType? valueType))
        {
            return valueType;
        }
        else
        {
            throw new ParserException($"Encountered use of undefined value {NameToken}.");
        }
    }
}