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

        public static int Print(int value) 
        {
            Console.WriteLine(value);
            return value;
        }
    }
}
