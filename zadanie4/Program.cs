namespace zadanie4
{
    internal class Program
    {
        static void Main(string[] args)
        {
            int liczba = 20;

            if (liczba > 10 && liczba < 20)
            {
                Console.WriteLine("Liczba w przedziale");
            }
            else
            {
                Console.WriteLine("Liczba poza przedziałem");
            } 
            int liczba2 = 20;
            if (liczba2 >= 10 && liczba2 <= 20) // liczba >= zeby sprawdzic czy znajduje sie w zakresie
            {
                Console.WriteLine("Liczba w przedziale");
            }
            else
            {
                Console.WriteLine("Liczba poza przedziałem");
            }
        }
    }
}
