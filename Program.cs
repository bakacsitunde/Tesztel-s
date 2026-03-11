using System;

namespace TextUtilities
{
    class Program
    {
        static void Main(string[] args)
        {
            TextHelper helper = new TextHelper();

            string text = "Hello World";

            Console.WriteLine(helper.GetLength(text));
            Console.WriteLine(helper.ToUpperCase(text));
            Console.WriteLine(helper.AddExclamation(text));
        }
    }
}