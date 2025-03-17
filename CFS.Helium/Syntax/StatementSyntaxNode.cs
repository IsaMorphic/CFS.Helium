
using CFS.Helium.Analysis;
using CFS.Helium.Parsing;
using CFS.Helium.Syntax.Attributed;

namespace CFS.Helium.Syntax;

public abstract class StatementSyntaxNode : IAttributed<AttributedStatementSyntaxNode>, IParsable<StatementSyntaxNode>
{
    protected abstract AttributedStatementSyntaxNode CreateAttributedCore(Context context);

    public AttributedStatementSyntaxNode CreateAttributed(Context context) => 
        CreateAttributedCore(context);

    static StatementSyntaxNode? IParsable<StatementSyntaxNode>.Parse(Parser parser)
    {
        Token? token = parser.Lexer.GetCurrentToken();
        switch (token?.Kind)
        {
            case TokenKind.Keyword:
                if (token.Value.ToLowerInvariant() == "module")
                {
                    parser.Lexer.GetNextToken();
                    return parser.Parse<ModuleStatementSyntaxNode>();
                }
                else if (token.Value.ToLowerInvariant() == "import")
                {
                    parser.Lexer.GetNextToken();
                    return parser.Parse<ImportStatementSyntaxNode>();
                }
                else
                {
                    throw new ParserException($"Expected \"module\" or \"import\" but got \"{token}\" instead.");
                }
            case TokenKind.Identifier:
                return parser.Parse<DefinitionStatementSyntaxNode>();
            case TokenKind.CommentLine:
                return parser.Parse<CommentStatementSyntaxNode>();
            default:
                throw new ParserException($"Malformed input; expected statement but got \"{token}\" instead.");
        }
    }
}
