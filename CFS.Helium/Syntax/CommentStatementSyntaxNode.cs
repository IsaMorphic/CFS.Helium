using CFS.Helium.Analysis;
using CFS.Helium.Parsing;
using CFS.Helium.Syntax.Attributed;

namespace CFS.Helium.Syntax
{
    public class CommentStatementSyntaxNode : StatementSyntaxNode,
        IAttributed<AttributedCommentStatementSyntaxNode, AttributedModuleSyntaxNode>
    {
        public string Comment { get; }

        internal CommentStatementSyntaxNode(string comment)
        {
            Comment = comment.TrimStart('"').Trim();
        }

        protected override AttributedStatementSyntaxNode CreateAttributedCore(Context context, AttributedModuleSyntaxNode module) =>
            CreateAttributed(context, module);

        public new AttributedCommentStatementSyntaxNode CreateAttributed(Context context, AttributedModuleSyntaxNode module) =>
            new AttributedCommentStatementSyntaxNode(context, module, this);

        internal new static CommentStatementSyntaxNode Parse(Parser parser)
        {
            Token token = parser.Lexer.GetCurrentToken();
            switch (token?.Kind)
            {
                case TokenKind.CommentLine:
                    return new CommentStatementSyntaxNode(token.Value);
                default:
                    throw new ParserException($"Expected comment but got \"{token}\" instead.");
            }
        }
    }
}