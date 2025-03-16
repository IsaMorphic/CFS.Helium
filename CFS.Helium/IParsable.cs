namespace CFS.Helium;

internal interface IParsable<T> where T : IParsable<T>
{
    abstract static T? Parse(Parser parser);
}
