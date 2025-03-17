using CFS.Helium.Parsing;

namespace CFS.Helium.Syntax;

public class ModuleStatementSyntaxNode : StatementSyntaxNode, IParsable<ModuleStatementSyntaxNode>
{
    public IdentifierSyntaxNode Identifier { get; }

    private ModuleStatementSyntaxNode(IdentifierSyntaxNode identifier)
    {
        Identifier = identifier;
    }

    static ModuleStatementSyntaxNode? IParsable<ModuleStatementSyntaxNode>.Parse(Parser parser)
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
