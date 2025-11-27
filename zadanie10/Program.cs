namespace zadanie10
{
    internal class Program
    {
        static void Main(string[] args)
        {

            int dzien = 27, miesiac = 11, rok = 2025;//program dziala poprawnie 

            DateTime data = new DateTime(rok, miesiac, dzien);

            string dzienTygodnia = data.DayOfWeek.ToString();

            Console.WriteLine($"Dzień tygodnia: {dzienTygodnia}");


        }
    }
}
