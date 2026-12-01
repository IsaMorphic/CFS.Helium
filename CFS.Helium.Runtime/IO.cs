namespace CFS.Helium.Runtime
{
    public static class IO
    {
        public static int Read(int _ignore)
        {
            Console.Write("> ");
            string? line = Console.ReadLine();
            if (int.TryParse(line, out int result))
            {
                return result;
            }
            else
            {
                return int.MinValue;
            }
        }

        public static IEnumerable<int> ReadN(int N)
        {
            ArgumentOutOfRangeException.ThrowIfNegative(N, nameof(N));
            for (int i = 0; i < N; i++)
            {
                Console.Write("> ");
                string? line = Console.ReadLine();
                if (int.TryParse(line, out int result))
                {
                    yield return result;
                }
                else
                {
                    break;
                }
            }
        }

        public static int Print(int value)
        {
            Console.WriteLine(value);
            return value;
        }
    }
}
