using CFS.Helium.Analysis;

namespace CFS.Helium.Syntax.Attributed
{
    public class AttributedImportStatementSyntaxNode : AttributedStatementSyntaxNode
    {
        public AttributedIdentifierSyntaxNode Identifier { get; }

        public new ImportStatementSyntaxNode Inner =>
            (ImportStatementSyntaxNode)base.Inner;

        internal AttributedImportStatementSyntaxNode(Context context, AttributedModuleSyntaxNode module, ImportStatementSyntaxNode inner) : base(context, module, inner)
        {
            Identifier = Inner.Identifier.CreateAttributed(context);
        }
    }
}