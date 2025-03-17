using CFS.Helium.Analysis;
using CFS.Helium.Parsing;
using CFS.Helium.Syntax.Attributed;

namespace CFS.Helium.Syntax;

public class DefinitionStatementSyntaxNode : StatementSyntaxNode, 
    IAttributed<AttributedDefinitionStatementSyntaxNode>, IParsable<DefinitionStatementSyntaxNode>
{
    public IdentifierListSyntaxNode IdentifierList { get; }

    public ExpressionSyntaxNode Expression { get; }

    private DefinitionStatementSyntaxNode(IdentifierListSyntaxNode identifierList, ExpressionSyntaxNode expression)
    {
        IdentifierList = identifierList;
        Expression = expression;
    }

    protected override AttributedStatementSyntaxNode CreateAttributedCore(Context context) =>
        CreateAttributed(context);

    public new AttributedDefinitionStatementSyntaxNode CreateAttributed(Context context) =>
        new AttributedDefinitionStatementSyntaxNode(context, this);

    static DefinitionStatementSyntaxNode? IParsable<DefinitionStatementSyntaxNode>.Parse(Parser parser)
    {
        IdentifierListSyntaxNode list = parser.Parse<IdentifierListSyntaxNode>()!;
        ExpressionSyntaxNode? expr = parser.Parse<ExpressionSyntaxNode>();
        if(expr is not null)
        {
            return new(list, expr);
        }
        else
        {
            throw new ParserException("Unexpected end of input: definition statement should always contain an expression.");
        }
    }
}
