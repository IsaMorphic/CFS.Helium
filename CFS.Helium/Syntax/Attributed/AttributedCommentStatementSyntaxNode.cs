using CFS.Helium.Analysis;

namespace CFS.Helium.Syntax.Attributed
{
    public class AttributedCommentStatementSyntaxNode : AttributedStatementSyntaxNode
    {
        public string Comment => Inner.Comment;

        public new CommentStatementSyntaxNode Inner =>
            (CommentStatementSyntaxNode)base.Inner;

        internal AttributedCommentStatementSyntaxNode(Context context, AttributedModuleSyntaxNode module, CommentStatementSyntaxNode inner) : base(context, module, inner)
        {
        }
    }
}
