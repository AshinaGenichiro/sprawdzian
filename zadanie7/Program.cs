namespace zadanie7
{
    internal class Program
    {
        static void Main(string[] args)
        {
            List<int> lista12 = new List<int> { 1, 2, 3, 4, 5 };

            List<int> lista22 = new List<int> { 1, 2, 3, 4, 5 };

            bool saRowne2 = lista12 == lista22;
            Console.WriteLine(saRowne2);

            Console.WriteLine(saRowne2 ? "Równe" : "Różne");
            Console.WriteLine("-------------------");

            List<int> lista1 = new List<int> { 1, 2, 3, 4, 5 };

            List<int> lista2 = new List<int> { 1, 2, 3, 4, 5 };
            
            bool saRowne = lista1.SequenceEqual(lista2); // powinno sie sprawdzic komenda czy jest rowne a nie ==
            Console.WriteLine( saRowne );
            Console.WriteLine(saRowne ? "Równe" : "Różne");
        }
    }
}
