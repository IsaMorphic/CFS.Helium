using CFS.Helium.Analysis;

namespace CFS.Helium.Syntax.Attributed
{
    public class AttributedImportStatementSyntaxNode : AttributedStatementSyntaxNode
    {
        public AttributedIdentifierSyntaxNode Identifier { get; }

        public new ImportStatementSyntaxNode Inner =>
            (ImportStatementSyntaxNode)base.Inner;

        internal AttributedImportStatementSyntaxNode(Context context, ImportStatementSyntaxNode inner) : base(context, inner)
        {
            Identifier = Inner.Identifier.CreateAttributed(context);
        }
    }
}