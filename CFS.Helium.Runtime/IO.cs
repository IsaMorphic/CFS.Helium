namespace CFS.Helium.Runtime
{
    public static class IO
    {
        public static long Read(long _ignore)
        {
            Console.Write("> ");
            string? line = Console.ReadLine();
            if (long.TryParse(line, out long result))
            {
                return result;
            }
            else
            {
                return long.MinValue;
            }
        }

        public static IEnumerable<long> ReadN(long N)
        {
            ArgumentOutOfRangeException.ThrowIfNegative(N, nameof(N));
            for (long i = 0; i < N; i++)
            {
                Console.Write("> ");
                string? line = Console.ReadLine();
                if (long.TryParse(line, out long result))
                {
                    yield return result;
                }
                else
                {
                    break;
                }
            }
        }

        public static IEnumerable<long> ReadAll(long _ignore)
        {
            while (true)
            {
                Console.Write("> ");
                string? line = Console.ReadLine();
                if (long.TryParse(line, out long result))
                {
                    yield return result;
                }
                else
                {
                    break;
                }
            }
        }

        public static long Print(long value)
        {
            if (value == long.MinValue)
            {
                Console.WriteLine("()");
            }
            else
            {
                Console.WriteLine(value);
            }

            return value;
        }
    }
}
