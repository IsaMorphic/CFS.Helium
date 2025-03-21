using CFS.Helium.Analysis;

namespace CFS.Helium.Syntax.Attributed
{
    public class AttributedModuleStatementSyntaxNode : AttributedStatementSyntaxNode
    {
        public AttributedIdentifierSyntaxNode Identifier { get; }

        public new ModuleStatementSyntaxNode Inner =>
            (ModuleStatementSyntaxNode)base.Inner;

        internal AttributedModuleStatementSyntaxNode(Context context, ModuleStatementSyntaxNode inner) : base(context, inner)
        {
            Identifier = Inner.Identifier.CreateAttributed(context);
        }
    }
}