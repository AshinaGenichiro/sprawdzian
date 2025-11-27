namespace zadanie2
{
    internal class Program
    {
        static void Main(string[] args)
        {
            /*
            string tekst = "programowanie";

            string odwrocony = "";

            for (int i = tekst.Length; i >= 0; i--)

            {

                odwrocony += tekst[i];

            }

            Console.WriteLine(odwrocony);
            */
            string tekst2 = "programowanie";

            string odwrocony2 = "";
            //Powinno być Tekst.lenght-1 
            for (int i = tekst2.Length-1; i >= 0; i--)

            {

                odwrocony2+= tekst2[i];

            }

            Console.WriteLine(odwrocony2);



        }
    }
}
