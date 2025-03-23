using CFS.Helium.Analysis;

namespace CFS.Helium.Parsing
{
    internal interface IAttributed<out TAttributed, in TParam>
    {
        TAttributed CreateAttributed(Context context, TParam param);
    }

    internal interface IAttributed<out TAttributed>
    {
        TAttributed CreateAttributed(Context context);
    }
}
