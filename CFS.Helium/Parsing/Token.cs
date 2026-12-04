using System;
using System.Collections.Generic;

namespace CFS.Helium.Parsing
{
    public class Token : IEquatable<Token>
    {
        public int Line { get; }

        public int Column { get; }

        public string FileName { get; }

        public TokenKind Kind { get; }

        public string Value { get; }

        public Token(int line, int column, string fileName, TokenKind kind, string value) 
        {
            Line = line;
            Column = column;
            FileName = fileName;
            Kind = kind;
            Value = value;
        }

        public bool Equals(Token other)
        {
            return Line == other.Line && 
                Column == other.Column &&
                FileName == other.FileName &&
                Kind == other.Kind && 
                Value == other.Value;
        }

        public override bool Equals(object obj)
        {
            if (obj is Token token)
            {
                return Equals(token);
            }
            else
            {
                return false;
            }
        }

        public override int GetHashCode()
        {
            int hashCode = 1148684107;
            hashCode = hashCode * -1521134295 + Line.GetHashCode();
            hashCode = hashCode * -1521134295 + Column.GetHashCode();
            hashCode = hashCode * -1521134295 + FileName.GetHashCode();
            hashCode = hashCode * -1521134295 + Kind.GetHashCode();
            hashCode = hashCode * -1521134295 + EqualityComparer<string>.Default.GetHashCode(Value);
            return hashCode;
        }

        public override string ToString()
        {
            return $"{{ Line = {Line}, Column = {Column}, FileName = {FileName}, Kind = {Kind}, Value = {Value} }}";
        }

        public static bool operator ==(Token left, Token right)
        {
            return EqualityComparer<Token>.Default.Equals(left, right);
        }

        public static bool operator !=(Token left, Token right)
        {
            return !(left == right);
        }
    }
}
