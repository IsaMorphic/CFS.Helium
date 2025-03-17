using CFS.Helium.Analysis;
using CFS.Helium.Parsing;

namespace CFS.Helium.Syntax.Attributed;

internal class AttributedIdentifierSyntaxNode : AttributedValueExpressionSyntaxNode
{
    public string Name { get; }

    public Token NameToken { get; }

    public new IdentifierSyntaxNode Inner { get; }

    public AttributedIdentifierSyntaxNode(IdentifierSyntaxNode inner) : base(inner)
    {
        Inner = inner;

        Name = inner.Name;
        NameToken = inner.NameToken;
    }

    public override ValueType GetValueType(Context context)
    {
        if(context.TryGetMapping(Name, out ValueType? valueType))
        {
            return valueType;
        }
        else
        {
            throw new ParserException($"Encountered use of undefined value {NameToken}.");
        }
    }
}