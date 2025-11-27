namespace zadanie8
{
    internal class Program
    {
        static void Main(string[] args)
        { 
            int[] tab1 = { 1, 3, 5, 7 };
            int[] tab2 = { 2, 4, 6, 8 };
            int[] wynik = new int[tab1.Length + tab2.Length];
            int i = 0, j = 0, k = 0;
            while (i < tab1.Length )
            {
                while(j < tab2.Length)
                { 
                if (tab1[i] < tab2[j])
                {
                    wynik[k++] = tab1[i++];
                }
                else
                {
                    wynik[k++] = tab2[j++];
                }
                }
            }
        }
    }
}
