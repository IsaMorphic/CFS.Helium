using CFS.Helium.Analysis;

namespace CFS.Helium.Parsing
{
    internal interface IAttributed<out TAttributed>
    {
        TAttributed CreateAttributed(Context context);
    }
}
