using CFS.Helium.Parsing;

namespace CFS.Helium.Syntax;

public class LiteralConstantSyntaxNode : ValueExpressionSyntaxNode, IParsable<LiteralConstantSyntaxNode>
{
    public int Value { get; }

    public Token ValueToken { get; }

    private LiteralConstantSyntaxNode(int value, Token token)
    {
        Value = value;
        ValueToken = token;
    }

    static LiteralConstantSyntaxNode? IParsable<LiteralConstantSyntaxNode>.Parse(Parser parser)
    {
        Token? token = parser.Lexer.GetCurrentToken();
        switch(token?.Kind)
        {
            case TokenKind.Literal:
                if(int.TryParse(token.Value, out int N))
                {
                    return new(N, token);
                }
                else
                {
                    break;
                }
        }
        throw new ParserException($"Expected literal constant but got \"{token}\" instead.");
    }
}