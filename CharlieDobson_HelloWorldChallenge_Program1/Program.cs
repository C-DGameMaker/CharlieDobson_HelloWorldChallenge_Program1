using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CharlieDobson_HelloWorldChallenge_Program1
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Console.ForegroundColor = ConsoleColor.Blue;
            Console.WriteLine("Hello World!");
            Console.ReadKey();
            Console.Clear();

            string myName = "Charlie";
            Console.WriteLine("My name is:");
            Console.ReadKey();
            Console.WriteLine(myName);
            Console.ReadKey();
            int myAge = 18;
            Console.WriteLine("And I am:");
            Console.WriteLine(myAge);
            Console.ReadKey();
            Console.WriteLine("Years old!");
            Console.ReadKey();
        }
    }
}
