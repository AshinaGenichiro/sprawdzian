namespace zadanie6
{
    internal class Program
    {
        static void Main(string[] args)
        {
            string wyrazenie = "{[()]}";
            Stack<char> stos = new Stack<char>();
            bool poprawne = false;
            foreach (char znak in wyrazenie)
            {
                if (znak == '(' || znak == '[' || znak == '{')
                {
                    stos.Push(znak);
                }
                else if (znak == ')' || znak == ']' || znak == '}')
                {
                    if (stos.Count == 0)
                    {
                        poprawne = true;
                        break;
                    }
                    stos.Pop();
                }
            }
            poprawne = poprawne && stos.Count == 0;


        }
    }
}
