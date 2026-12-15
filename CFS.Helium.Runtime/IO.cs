using System.Numerics;

namespace CFS.Helium.Runtime
{
    public static class IO
    {
        public static BigInteger? Read(BigInteger? _ignore)
        {
            Console.Error.Write("> ");
            string? line = Console.ReadLine();
            if (BigInteger.TryParse(line, out BigInteger result))
            {
                return result;
            }
            else
            {
                return null;
            }
        }

        public static IEnumerable<BigInteger?> ReadN(BigInteger? N)
        {
            ArgumentOutOfRangeException.ThrowIfNegative(N ?? -1, nameof(N));
            for (BigInteger i = 0; i < N; i++)
            {
                Console.Error.Write("> ");
                string? line = Console.ReadLine();
                if (BigInteger.TryParse(line, out BigInteger result))
                {
                    yield return result;
                }
                else
                {
                    break;
                }
            }
        }

        public static IEnumerable<BigInteger?> ReadAll(BigInteger? _ignore)
        {
            while (true)
            {
                Console.Error.Write("> ");
                string? line = Console.ReadLine();
                if (BigInteger.TryParse(line, out BigInteger result))
                {
                    yield return result;
                }
                else
                {
                    break;
                }
            }
        }

        public static BigInteger? PrintLn(BigInteger? value)
        {
            if (value is null)
            {
                Console.WriteLine("()");
            }
            else
            {
                Console.WriteLine(value);
            }

            return value;
        }

        public static BigInteger? Print(BigInteger? value)
        {
            if (value is null)
            {
                Console.Write("()");
            }
            else
            {
                Console.Write(value);
            }

            return value;
        }
    }
}
