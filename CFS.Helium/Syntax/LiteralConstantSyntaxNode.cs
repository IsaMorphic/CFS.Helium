namespace CFS.Helium.Syntax;

public class LiteralConstantSyntaxNode : ValueExpressionSyntaxNode, IParsable<LiteralConstantSyntaxNode>
{
    public int Value { get; }

    private LiteralConstantSyntaxNode(int value)
    {
        Value = value;
    }

    static LiteralConstantSyntaxNode? IParsable<LiteralConstantSyntaxNode>.Parse(Parser parser)
    {
        Token? token = parser.Lexer.GetCurrentToken();
        switch(token?.Kind)
        {
            case TokenKind.Literal:
                if(int.TryParse(token.Value, out int N))
                {
                    return new(N);
                }
                else
                {
                    break;
                }
        }
        throw new ParserException($"Expected literal constant but got \"{token}\" instead.");
    }
}