using System;

namespace PseudoRandomApp
{
    class Program
    {
        static void Main(string[] args)
        {
            Console.WriteLine("Seed: 1234");
            // Ініціювання генератора певним початковим значенням
            Random random1 = new Random(1234);
            for (int i = 0; i < 5; i++)
            {
                Console.Write(random1.Next(20, 31) + " ")   ;
            }
            Console.WriteLine();

            Random random2 = new Random(1234);
            for (int i = 0; i < 5; i++)
            {
                Console.Write(random2.Next(20, 31) + " ");
            }
            Console.WriteLine();

            Console.WriteLine("\nSeed: 9876");
            Random random3 = new Random(9876);
            for (int i = 0; i < 5; i++)
            {
                Console.Write(random3.Next(20, 31) + " ");
            }
            Console.WriteLine();
        }
    }
}