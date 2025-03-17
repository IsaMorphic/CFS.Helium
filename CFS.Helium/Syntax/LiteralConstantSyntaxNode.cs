using CFS.Helium.Analysis;
using CFS.Helium.Parsing;
using CFS.Helium.Syntax.Attributed;

namespace CFS.Helium.Syntax;

public class LiteralConstantSyntaxNode : ValueExpressionSyntaxNode,
    IAttributed<AttributedLiteralConstantSyntaxNode>, IParsable<LiteralConstantSyntaxNode>
{
    public int Value { get; }

    public Token ValueToken { get; }

    private LiteralConstantSyntaxNode(int value, Token token)
    {
        Value = value;
        ValueToken = token;
    }

    protected override AttributedExpressionSyntaxNode CreateAttributedCore(Context context) => 
        CreateAttributed(context);

    public new AttributedLiteralConstantSyntaxNode CreateAttributed(Context context) =>
        new AttributedLiteralConstantSyntaxNode(context, this);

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