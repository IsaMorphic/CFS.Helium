using CFS.Helium.Analysis;
using CFS.Helium.Parsing;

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
        foreach (AttributedIdentifierSyntaxNode parameterId in IdentifierList.Identifiers[1..])
        {
            if (!Context.TryDefineMapping(parameterId.Name, Context.IntegerValueType)) 
            {
                throw new ParserException($"Redefinition of function parameter: {parameterId.NameToken}.");
            }
        }

        Expression = inner.Expression.CreateAttributed(Context);
        ValueType returnType = GetValueType();

        AttributedIdentifierSyntaxNode functionId = IdentifierList.Identifiers[0];
        if (functionId.Name != "_" && !context.TryDefineMapping(functionId.Name, returnType)) 
        {
            throw new ParserException($"Redefinition of module export: {functionId.NameToken}.");
        }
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
