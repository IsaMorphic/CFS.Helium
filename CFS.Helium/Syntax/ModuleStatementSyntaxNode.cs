using CFS.Helium.Analysis;
using CFS.Helium.Parsing;
using CFS.Helium.Syntax.Attributed;

namespace CFS.Helium.Syntax;

public class ModuleStatementSyntaxNode : StatementSyntaxNode, 
    IAttributed<AttributedModuleStatementSyntaxNode>, IParsable<ModuleStatementSyntaxNode>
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
        
    static ModuleStatementSyntaxNode? IParsable<ModuleStatementSyntaxNode>.Parse(Parser parser)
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
