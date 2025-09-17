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
            int healthA = 100;
            int healthB = 100;
            int def = 15;

            healthA = healthB - (1250 / def);

            Console.WriteLine(healthA);
        }
    }
}
