namespace zadanie9
{
    internal class Program
    {
        static void Main(string[] args)
        {
            string zdanie = "Programowanie w C# jest bardzo ciekawe programowania"; // zadanie było poprawne 
            string[] slowa = zdanie.Split(' ');
            string najdluzsze = "";
            foreach (string slowo in slowa)
            {
                if (slowo.Length >= najdluzsze.Length)
                {
                    najdluzsze = slowo;
                }
            }
            Console.WriteLine($"Najdłuższe słowo: {najdluzsze}");
        }
    }
}
