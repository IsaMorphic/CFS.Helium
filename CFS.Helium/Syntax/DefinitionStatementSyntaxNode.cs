using CFS.Helium.Parsing;

namespace CFS.Helium.Syntax;

public class DefinitionStatementSyntaxNode : StatementSyntaxNode, IParsable<DefinitionStatementSyntaxNode>
{
    public IdentifierListSyntaxNode IdentifierList { get; }

    public ExpressionSyntaxNode Expression { get; }

    private DefinitionStatementSyntaxNode(IdentifierListSyntaxNode identifierList, ExpressionSyntaxNode expression)
    {
        IdentifierList = identifierList;
        Expression = expression;
    }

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
