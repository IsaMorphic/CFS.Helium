using CFS.Helium.Analysis;
using CFS.Helium.Parsing;
using CFS.Helium.Syntax.Attributed;

namespace CFS.Helium.Syntax
{
    public class ImportStatementSyntaxNode : StatementSyntaxNode,
        IAttributed<AttributedImportStatementSyntaxNode, AttributedModuleSyntaxNode>
    {
        public IdentifierSyntaxNode Identifier { get; }

        internal ImportStatementSyntaxNode(IdentifierSyntaxNode identifier)
        {
            Identifier = identifier;
        }

        protected override AttributedStatementSyntaxNode CreateAttributedCore(Context context, AttributedModuleSyntaxNode module) =>
            CreateAttributed(context, module);

        public new AttributedImportStatementSyntaxNode CreateAttributed(Context context, AttributedModuleSyntaxNode module) =>
            new AttributedImportStatementSyntaxNode(context, module, this);

        internal new static ImportStatementSyntaxNode Parse(Parser parser)
        {
            IdentifierSyntaxNode id = IdentifierSyntaxNode.Parse(parser);
            Token token = parser.Lexer.GetNextToken();
            if (token?.Kind == TokenKind.Semicolon)
            {
                return new ImportStatementSyntaxNode(id);
            }
            else
            {
                throw new ParserException($"Expected end of input \";\" but got {token} instead.");
            }
        }
    }
}
