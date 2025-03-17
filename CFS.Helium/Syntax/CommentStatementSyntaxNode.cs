using CFS.Helium.Parsing;

namespace CFS.Helium.Syntax;

public class CommentStatementSyntaxNode : StatementSyntaxNode, IParsable<CommentStatementSyntaxNode>
{
    public string Comment { get; }

    private CommentStatementSyntaxNode(string comment)
    {
        Comment = comment.TrimStart('"').Trim();
    }

    static CommentStatementSyntaxNode? IParsable<CommentStatementSyntaxNode>.Parse(Parser parser)
    {
        Token? token = parser.Lexer.GetCurrentToken();
        switch (token?.Kind)
        {
            case TokenKind.CommentLine:
                return new(token.Value);
            default:
                throw new ParserException($"Expected comment but got \"{token}\" instead.");
        }
    }
}