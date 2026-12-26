using System;
using System.Collections.Generic;
using System.Text;

namespace Assignment_09
{
    public static class DeliveryUtilities
    {
        public static void PrintSeparator(char symbol = '=') =>
            Console.WriteLine(new string(symbol, 42));

        public static void PrintSystemTitle(string title, char symbol = '=')
        {
            PrintSeparator(symbol);
            Console.WriteLine(title);
            PrintSeparator(symbol);
        }
    }
}
