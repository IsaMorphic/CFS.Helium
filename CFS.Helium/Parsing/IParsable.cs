namespace CFS.Helium.Parsing;

internal interface IParsable<out T> where T : IParsable<T>
{
    abstract static T? Parse(Parser parser);
}
