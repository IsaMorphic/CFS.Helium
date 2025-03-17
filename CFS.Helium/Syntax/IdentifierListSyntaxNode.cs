using System.Collections.Generic;
using CFS.Helium.Parsing;

namespace CFS.Helium.Syntax;

public class IdentifierListSyntaxNode : IParsable<IdentifierListSyntaxNode>
{
    public IdentifierSyntaxNode[] Identifiers { get; }

    private IdentifierListSyntaxNode(IdentifierSyntaxNode[] identifiers)
    {
        Identifiers = identifiers;
    }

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
