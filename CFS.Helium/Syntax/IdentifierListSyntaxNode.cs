using System.Collections.Generic;
using CFS.Helium.Analysis;
using CFS.Helium.Parsing;
using CFS.Helium.Syntax.Attributed;

namespace CFS.Helium.Syntax;

public class IdentifierListSyntaxNode : 
    IAttributed<AttributedIdentifierListSyntaxNode>, IParsable<IdentifierListSyntaxNode>
{
    public int IdentifierCount => Identifiers.Length;

    public IdentifierSyntaxNode[] Identifiers { get; }

    private IdentifierListSyntaxNode(IdentifierSyntaxNode[] identifiers)
    {
        Identifiers = identifiers;
    }

    public AttributedIdentifierListSyntaxNode CreateAttributed(Context context) =>
        new AttributedIdentifierListSyntaxNode(context, this);

    static IdentifierListSyntaxNode? IParsable<IdentifierListSyntaxNode>.Parse(Parser parser)
    {
        List<IdentifierSyntaxNode> identifiers = new()
        { parser.Parse<IdentifierSyntaxNode>()! };

        Token? token = parser.Lexer.GetNextToken();
        while (token?.Kind == TokenKind.Identifier)
        {
            identifiers.Add(parser.Parse<IdentifierSyntaxNode>()!);
            token = parser.Lexer.GetNextToken();
        }

        if(token?.Value == ":=" && token?.Kind == TokenKind.Operator)
        {
            return new(identifiers.ToArray());
        }
        else
        {
            throw new ParserException($"Expected \":=\" but got \"{token}\" instead.");
        }
    }
}
