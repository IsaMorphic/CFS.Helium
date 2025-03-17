using CFS.Helium.Analysis;
using CFS.Helium.Parsing;
using CFS.Helium.Syntax.Attributed;

namespace CFS.Helium.Syntax;

public class ImportStatementSyntaxNode : StatementSyntaxNode, 
    IAttributed<AttributedImportStatementSyntaxNode>, IParsable<ImportStatementSyntaxNode>
{
    public IdentifierSyntaxNode Identifier { get; }

    private ImportStatementSyntaxNode(IdentifierSyntaxNode identifier)
    {
        Identifier = identifier;
    }

    protected override AttributedStatementSyntaxNode CreateAttributedCore(Context context) =>
        CreateAttributed(context);

    public new AttributedImportStatementSyntaxNode CreateAttributed(Context context) =>
        new AttributedImportStatementSyntaxNode(context, this);

    static ImportStatementSyntaxNode? IParsable<ImportStatementSyntaxNode>.Parse(Parser parser)
    {
        IdentifierSyntaxNode id = parser.Parse<IdentifierSyntaxNode>()!;
        Token? token = parser.Lexer.GetNextToken();
        if (token?.Kind == TokenKind.Semicolon)
        {
            return new(id);
        }
        else
        {
            throw new ParserException($"Expected end of input \";\" but got {token} instead.");
        }
    }
}
