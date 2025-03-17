using CFS.Helium.Parsing;

namespace CFS.Helium.Syntax;

public class ImportStatementSyntaxNode : StatementSyntaxNode, IParsable<ImportStatementSyntaxNode>
{
    public IdentifierSyntaxNode Identifier { get; }

    private ImportStatementSyntaxNode(IdentifierSyntaxNode identifier)
    {
        Identifier = identifier;
    }

    static ImportStatementSyntaxNode? IParsable<ImportStatementSyntaxNode>.Parse(Parser parser)
    {
        IdentifierSyntaxNode id = parser.Parse<IdentifierSyntaxNode>()!;
        Token? token = parser.Lexer.GetNextToken();
        if (token?.Kind == TokenKind.Semicolon)
        {
            return new(id);
        }
        else
        {
            throw new ParserException($"Expected end of input \";\" but got {token} instead.");
        }
    }
}
