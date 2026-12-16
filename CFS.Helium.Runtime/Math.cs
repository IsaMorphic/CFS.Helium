using System.Numerics;

namespace CFS.Helium.Runtime
{
    public static class Math
    {
        public static BigInteger? Pow(BigInteger? n, BigInteger? k)
        {
            return n.HasValue && k.HasValue ?
                BigInteger.Pow(n.Value, (int)k.Value) :
                null;
        }
    }
}
