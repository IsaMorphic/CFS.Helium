namespace CFS.Helium.Runtime
{
    public static class Sequence
    {
        public static IEnumerable<int> Range(int a, int b)
        {
            switch (a.CompareTo(b))
            {
                case -1:
                    for (int i = a; i <= b; i++)
                    {
                        yield return i;
                    }
                    break;
                case 1:
                    for (int i = a; i >= b; i--)
                    {
                        yield return i;
                    }
                    break;
                case 0:
                    yield return a;
                    break;
            }
        }

        public static IEnumerable<int> Filter(int a)
        {
            return a == int.MinValue ? Enumerable.Empty<int>() : [ a ];
        }
    }
}
