using System;
using System.IO;
using CFS.Helium.Syntax;

namespace CFS.Helium.Parsing;

public class Parser : IDisposable
{
    internal Lexer Lexer { get; }

    private Parser(Lexer lexer)
    {
        Lexer = lexer;
    }

    internal T? Parse<T>() where T : IParsable<T>
    {
        return T.Parse(this);
    }

    public static ModuleSyntaxNode ParseModule(TextReader reader) 
    {
        Lexer lexer = new Lexer(reader);
        Parser parser = new Parser(lexer);
        return parser.Parse<ModuleSyntaxNode>()!;
    }

    private bool disposedValue;

    protected virtual void Dispose(bool disposing)
    {
        if (!disposedValue)
        {
            if (disposing)
            {
                Lexer.Dispose();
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
