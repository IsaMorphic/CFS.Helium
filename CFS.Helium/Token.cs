namespace CFS.Helium
{
    public record class Token(int Line, int Column, TokenKind Kind, string Value)
    {
    }
}
