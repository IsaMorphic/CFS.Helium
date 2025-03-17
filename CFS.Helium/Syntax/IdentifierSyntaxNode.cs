using CFS.Helium.Parsing;

namespace CFS.Helium.Syntax;

public class IdentifierSyntaxNode : ValueExpressionSyntaxNode, IParsable<IdentifierSyntaxNode>
{
    public string Name { get; }

    public Token NameToken { get; }

    private IdentifierSyntaxNode(string name, Token token)
    {
        Name = name;
        NameToken = token;
    }

    static IdentifierSyntaxNode? IParsable<IdentifierSyntaxNode>.Parse(Parser parser)
    {
        Token? token = parser.Lexer.GetCurrentToken();
        switch(token?.Kind)
        {
            case TokenKind.Identifier:
                return new(token.Value, token);
            default:
                throw new ParserException($"Expected identifier but got \"{token}\" instead.");
        }
    }
}
