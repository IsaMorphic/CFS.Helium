using System;
using System.Collections.Generic;
using System.IO;
using System.Text.RegularExpressions;

namespace CFS.Helium.Parsing
{
    internal class Lexer : IDisposable
    {
        private static readonly Regex tokenExpr = new Regex(@"(?<kw>(?:module)|(?:import))|(?<lt>\-?[0-9]+)|(?<id>[_A-Za-z][_A-Za-z0-9]*)|(?<op>(?:[\:\<\>\^]?=)+|\.+|[\|\<\>\+\-\*\/\%\^\?]+)|(?<ct>"".*)|(?<sc>;)|(?<lp>\()|(?<rp>\))");

        private readonly TextReader sourceReader;

        private readonly string fileName;

        private readonly IEnumerator<Token> tokens;

        private bool disposedValue;

        public Lexer(TextReader sourceReader, string fileName)
        {
            this.sourceReader = sourceReader;
            this.fileName = fileName;
            tokens = GetTokens().GetEnumerator();
        }

        private IEnumerable<Token> GetTokens()
        {
            string currentLine = sourceReader.ReadLine();
            for (int lineNum = 1; currentLine != null; lineNum++)
            {
                foreach (Match match in tokenExpr.Matches(currentLine))
                {
                    for (int i = 1; i < match.Groups.Count; i++)
                    {
                        Group group = match.Groups[i];
                        string groupName = tokenExpr.GroupNameFromNumber(i);
                        if (group.Success)
                        {
                            TokenKind kind;
                            switch (groupName)
                            {
                                case "id":
                                    kind = TokenKind.Identifier;
                                    break;
                                case "lt":
                                    kind = TokenKind.Literal;
                                    break;
                                case "op":
                                    kind = TokenKind.Operator;
                                    break;
                                case "sc":
                                    kind = TokenKind.Semicolon;
                                    break;
                                case "lp":
                                    kind = TokenKind.LeftParenthesis;
                                    break;
                                case "rp":
                                    kind = TokenKind.RightParenthesis;
                                    break;
                                case "ct":
                                    kind = TokenKind.CommentLine;
                                    break;
                                case "kw":
                                    kind = TokenKind.Keyword;
                                    break;
                                default:
                                    kind = TokenKind.Unknown;
                                    break;
                            }
                            yield return new Token(lineNum, group.Index + 1, fileName, kind, group.Value);
                        }
                    }
                }
                currentLine = sourceReader.ReadLine();
            }
        }

        public Token GetCurrentToken()
        {
            return tokens.Current;
        }

        public Token GetNextToken()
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
}
