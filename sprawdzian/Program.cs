namespace sprawdzian
{
    internal class Program
    {
       static void Main(string[] args)
       {
         int a = 15, b = 8, c = 12;
         int min = a;
    if (b < min)
       {
        min = b;
       }
    if (c > min)
       {
        min = c;
        }
Console.WriteLine($"Minimum: {min}");
            int a2 = 15, b2 = 8, c2 = 12;
            int min2 = a2;
            if (b2 < min2)
            {
                min2 = b2;
            }
            if (c2 < min2)//W pierwszej wersji c>min a powinno być c < min 
            {
                min2 = c2;
            }
            Console.WriteLine($"Minimum: {min2}");
        }
        }
}
