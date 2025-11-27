namespace zadanie5
{
    internal class Program
    {
        static void Main(string[] args)
        {
            int n = 5;
            int wynik = 1; // wynik zaczyna sie od 1 a i od 0 
            for (int i = 0; i < n; i++)
            {
                wynik *= 2;
            }
            Console.WriteLine($"2^{n} = {wynik}");
            
            int n2 = 5;

            int wynik2 = 2;

            for (int i = 1; i < n2; i++)

            {

                wynik2 *= 2;

            }

            Console.WriteLine($"2^{n2} = {wynik2}");
        }
    }
}
