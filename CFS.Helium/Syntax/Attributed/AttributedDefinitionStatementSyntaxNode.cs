using System.Linq;
using CFS.Helium.Analysis;

namespace CFS.Helium.Syntax.Attributed;

public class AttributedDefinitionStatementSyntaxNode : AttributedStatementSyntaxNode
{
    public new Context Context { get; }

    public AttributedIdentifierListSyntaxNode IdentifierList { get; }

    public AttributedExpressionSyntaxNode Expression { get; }

    public new DefinitionStatementSyntaxNode Inner =>
        (DefinitionStatementSyntaxNode)base.Inner;

    public AttributedDefinitionStatementSyntaxNode(Context context, DefinitionStatementSyntaxNode inner) : base(context, inner)
    {
        Context = new Context(context);

        IdentifierList = inner.IdentifierList.CreateAttributed(context);
        foreach (string name in IdentifierList.Identifiers[1..].Select(x => x.Name))
        {
            Context.DefineMapping(name, Context.IntegerValueType);
        }

        Expression = inner.Expression.CreateAttributed(Context);
        context.DefineMapping(IdentifierList.Identifiers[0].Name, GetValueType());
    }

    public ValueType GetValueType()
    {
        if(IdentifierList.Identifiers.Length > 1)
        {
            return Context.GetFunctionValueType(
                Expression.GetValueType(null), 
                IdentifierList.Identifiers.Length - 1
                );
        }
        else
        {
            return Expression.GetValueType(null);
        }
    }
}
