using CFS.Helium.Analysis;
using CFS.Helium.Parsing;
using CFS.Helium.Syntax.Attributed;

namespace CFS.Helium.Syntax
{
    public abstract class StatementSyntaxNode : IAttributed<AttributedStatementSyntaxNode, AttributedModuleSyntaxNode>
    {
        protected abstract AttributedStatementSyntaxNode CreateAttributedCore(Context context, AttributedModuleSyntaxNode module);

        public AttributedStatementSyntaxNode CreateAttributed(Context context, AttributedModuleSyntaxNode module) =>
            CreateAttributedCore(context, module);

        internal static StatementSyntaxNode Parse(Parser parser)
        {
            Token token = parser.Lexer.GetCurrentToken();
            switch (token?.Kind)
            {
                case TokenKind.Keyword:
                    if (token.Value.ToLowerInvariant() == "module")
                    {
                        parser.Lexer.GetNextToken();
                        return ModuleStatementSyntaxNode.Parse(parser);
                    }
                    else if (token.Value.ToLowerInvariant() == "import")
                    {
                        parser.Lexer.GetNextToken();
                        return ImportStatementSyntaxNode.Parse(parser);
                    }
                    else
                    {
                        throw new ParserException($"Expected \"module\" or \"import\" but got \"{token}\" instead.");
                    }
                case TokenKind.Identifier:
                    return DefinitionStatementSyntaxNode.Parse(parser);
                case TokenKind.CommentLine:
                    return CommentStatementSyntaxNode.Parse(parser);
                default:
                    throw new ParserException($"Malformed input; expected statement but got \"{token}\" instead.");
            }
        }
    }
}