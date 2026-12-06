namespace CFS.Helium.Runtime
{
    public static class Sequence
    {
        public static IEnumerable<long> Range(long a, long b)
        {
            switch (a.CompareTo(b))
            {
                case -1:
                    for (long i = a; i <= b; i++)
                    {
                        yield return i;
                    }
                    break;
                case 1:
                    for (long i = a; i >= b; i--)
                    {
                        yield return i;
                    }
                    break;
                case 0:
                    yield return a;
                    break;
            }
        }

        public static IEnumerable<long> Filter(long a)
        {
            return a == long.MinValue ? Enumerable.Empty<long>() : [ a ];
        }
    }
}
