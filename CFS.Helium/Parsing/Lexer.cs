using System;
using System.Collections.Generic;
using System.IO;
using System.Text.RegularExpressions;

namespace CFS.Helium.Parsing;

internal class Lexer : IDisposable
{
    private static readonly Regex tokenExpr = new Regex(@"(?<kw>(?:module)|(?:import))|(?<lt>\-?[0-9]+)|(?<id>[_A-Za-z][_A-Za-z0-9]*)|(?<op>(?:[\:\=\<\>!]?=)+|\.+|[\|\<\>\+\-\*\/]+)|(?<ct>"".*)|(?<sc>;)|(?<lp>\()|(?<rp>\))");

    private readonly TextReader sourceReader;

    private readonly IEnumerator<Token> tokens;

    private bool disposedValue;

    public Lexer(TextReader sourceReader)
    {
        this.sourceReader = sourceReader;
        tokens = GetTokens().GetEnumerator();
    }

    private IEnumerable<Token> GetTokens()
    {
        string? currentLine = sourceReader.ReadLine();
        for (int lineNum = 1; currentLine is not null; lineNum++)
        {
            foreach (Match match in tokenExpr.Matches(currentLine))
            {
                foreach(Group group in match.Groups)
                {
                    if(group.Success && group.Name != "0")
                    {
                        TokenKind kind = group.Name switch 
                        { 
                            "id" => TokenKind.Identifier,
                            "lt" => TokenKind.Literal,
                            "op" => TokenKind.Operator,
                            "sc" => TokenKind.Semicolon,
                            "lp" => TokenKind.LeftParenthesis,
                            "rp" => TokenKind.RightParenthesis,
                            "ct" => TokenKind.CommentLine,
                            "kw" => TokenKind.Keyword,
                            _ => TokenKind.Unknown,
                        };

                        yield return new (lineNum, group.Index + 1, kind, group.Value);
                    }
                }
            }
            currentLine = sourceReader.ReadLine();
        }
    }

    public Token? GetCurrentToken()
    {
        return tokens.Current;
    }

    public Token? GetNextToken()
    {
        return tokens.MoveNext() ? tokens.Current : null;
    }

    protected virtual void Dispose(bool disposing)
    {
        if (!disposedValue)
        {
            if (disposing)
            {
                sourceReader.Dispose();
            }

            disposedValue = true;
        }
    }

    public void Dispose()
    {
        Dispose(disposing: true);
        GC.SuppressFinalize(this);
    }
}
