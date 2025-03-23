using CFS.Helium.Analysis;

namespace CFS.Helium.Syntax.Attributed
{
    public class AttributedModuleStatementSyntaxNode : AttributedStatementSyntaxNode
    {
        public AttributedIdentifierSyntaxNode Identifier { get; }

        public new ModuleStatementSyntaxNode Inner =>
            (ModuleStatementSyntaxNode)base.Inner;

        internal AttributedModuleStatementSyntaxNode(Context context, AttributedModuleSyntaxNode module, ModuleStatementSyntaxNode inner) : base(context, module, inner)
        {
            Identifier = Inner.Identifier.CreateAttributed(context);
        }
    }
}