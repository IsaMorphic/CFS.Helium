using CFS.Helium.Analysis;
using CFS.Helium.Parsing;
using CFS.Helium.Syntax.Attributed;

namespace CFS.Helium.Syntax
{
    public class ModuleStatementSyntaxNode : StatementSyntaxNode,
        IAttributed<AttributedModuleStatementSyntaxNode, AttributedModuleSyntaxNode>
    {
        public IdentifierSyntaxNode Identifier { get; }

        internal ModuleStatementSyntaxNode(IdentifierSyntaxNode identifier)
        {
            Identifier = identifier;
        }

        protected override AttributedStatementSyntaxNode CreateAttributedCore(Context context, AttributedModuleSyntaxNode module) =>
            CreateAttributed(context, module);

        public new AttributedModuleStatementSyntaxNode CreateAttributed(Context context, AttributedModuleSyntaxNode module) =>
            new AttributedModuleStatementSyntaxNode(context, module, this);

        internal new static ModuleStatementSyntaxNode Parse(Parser parser)
        {
            IdentifierSyntaxNode id = IdentifierSyntaxNode.Parse(parser);
            Token token = parser.Lexer.GetNextToken();
            if (token?.Kind == TokenKind.Semicolon)
            {
                return new ModuleStatementSyntaxNode(id);
            }
            else
            {
                throw new ParserException($"Expected end of input \";\" but got {token} instead.");
            }
        }
    }
}
