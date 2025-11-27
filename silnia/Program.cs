namespace silnia
{
    internal class Program
    {
        static void Main(string[] args)
        {
            int n = 5;
            int silnia = 1;
            for (int i = 1; i < n; i++)
            {
                silnia *= i;
            }
            Console.WriteLine($"Silnia z {n}: {silnia}");

            int n2 = 5;
            int silnia2 = 1;
            for (int i = 1; i <= n2; i++) // powinno być <= n bo wykonuje sie silnia z 4 a nie 5 
            {
                silnia2 *= i;
            }

            Console.WriteLine($"Silnia z {n2}: {silnia2}");
        }
    }
}
