namespace CFS.Helium.Syntax;

public class IdentifierSyntaxNode : ValueExpressionSyntaxNode, IParsable<IdentifierSyntaxNode>
{
    public string Name { get; }

    private IdentifierSyntaxNode(string name)
    {
        Name = name;
    }

    static IdentifierSyntaxNode? IParsable<IdentifierSyntaxNode>.Parse(Parser parser)
    {
        Token? token = parser.Lexer.GetCurrentToken();
        switch(token?.Kind)
        {
            case TokenKind.Identifier:
                return new(token.Value);
            default:
                throw new ParserException($"Expected identifier but got \"{token}\" instead.");
        }
    }
}
