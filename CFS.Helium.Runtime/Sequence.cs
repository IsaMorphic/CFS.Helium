using System.Numerics;

namespace CFS.Helium.Runtime
{
    public static class Sequence
    {
        public static IEnumerable<BigInteger?> Range(BigInteger? a, BigInteger? b)
        {
            if (a is null || b is null)
            {
                yield break;
            }

            switch (a.Value.CompareTo(b.Value))
            {
                case -1:
                    for (BigInteger i = a.Value; i <= b; i++)
                    {
                        yield return i;
                    }
                    break;
                case 1:
                    for (BigInteger i = a.Value; i >= b; i--)
                    {
                        yield return i;
                    }
                    break;
                case 0:
                    yield return a;
                    break;
            }
        }
    }
}
