using CFS.Helium.Syntax;
using System;
using System.IO;

namespace CFS.Helium.Parsing
{
    public class Parser : IDisposable
    {
        internal Lexer Lexer { get; }

        private Parser(Lexer lexer)
        {
            Lexer = lexer;
        }

        public static ModuleSyntaxNode ParseModule(TextReader reader, string fileName)
        {
            Lexer lexer = new Lexer(reader, fileName);
            Parser parser = new Parser(lexer);
            return ModuleSyntaxNode.Parse(parser);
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
}
