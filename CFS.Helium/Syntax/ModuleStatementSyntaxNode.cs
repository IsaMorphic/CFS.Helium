using CFS.Helium.Analysis;
using CFS.Helium.Parsing;
using CFS.Helium.Syntax.Attributed;

namespace CFS.Helium.Syntax
{
    public class ModuleStatementSyntaxNode : StatementSyntaxNode,
        IAttributed<AttributedModuleStatementSyntaxNode>
    {
        public IdentifierSyntaxNode Identifier { get; }

        private ModuleStatementSyntaxNode(IdentifierSyntaxNode identifier)
        {
            Identifier = identifier;
        }

        protected override AttributedStatementSyntaxNode CreateAttributedCore(Context context) =>
            CreateAttributed(context);

        public new AttributedModuleStatementSyntaxNode CreateAttributed(Context context) =>
            new AttributedModuleStatementSyntaxNode(context, this);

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
