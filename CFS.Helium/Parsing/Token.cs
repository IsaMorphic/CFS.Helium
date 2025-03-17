namespace CFS.Helium.Parsing
{
    public record class Token(int Line, int Column, TokenKind Kind, string Value)
    {
    }
}
