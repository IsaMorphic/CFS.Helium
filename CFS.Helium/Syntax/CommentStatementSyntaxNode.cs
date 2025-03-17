using CFS.Helium.Analysis;
using CFS.Helium.Parsing;
using CFS.Helium.Syntax.Attributed;

namespace CFS.Helium.Syntax;

public class CommentStatementSyntaxNode : StatementSyntaxNode,
    IAttributed<AttributedCommentStatementSyntaxNode>, IParsable<CommentStatementSyntaxNode>
{
    public string Comment { get; }

    private CommentStatementSyntaxNode(string comment)
    {
        Comment = comment.TrimStart('"').Trim();
    }

    protected override AttributedStatementSyntaxNode CreateAttributedCore(Context context) =>
        CreateAttributed(context);

    public new AttributedCommentStatementSyntaxNode CreateAttributed(Context context) =>
        new AttributedCommentStatementSyntaxNode(context, this);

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