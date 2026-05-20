using System;
using System.Security.Cryptography;
using System.Text;

namespace MontyHallProblem
{
    class Program
    {
        static void Main(string[] args)
        {
            try
            {
                Console.WriteLine("Demonstration of Monty Hall problem, developed by Abhin");
                Console.WriteLine("Should we switch (y/n)?");
                char choice = Console.ReadKey().KeyChar;
                bool shouldSwitch = (choice == 'y');

                Console.WriteLine("How many iterations?");
                var count = int.Parse(Console.ReadLine() ?? "0");
                if(count == 0)
                {
                    Console.Error.WriteLine("Iteration count cannot be null!");
                    return;
                }

                int[] vals;
                int ch;
                int winCount = 0;
                int revealIndex = 0;
                for(int i = 0; i < count; i++ )
                {
                    ch = GenerateRandomChoice();
                    vals = GenerateRandomSeq();
                    revealIndex = GetRandomReveal(ch, vals);
                    ch = (shouldSwitch) ? GetValueNotInOptions(ch, revealIndex) : ch;
                    if (vals[ch] == 0)
                    {
                        winCount++;
                    }
                }
                float ratio = (float)winCount / count;
                Console.WriteLine($"Win ratio: {ratio}");
            }
            catch (Exception ex)
            {
                Console.Error.WriteLine($"An error occurred! Message: {ex.Message}");
            }
        }

        static int[] GenerateRandomSeq()
        {
            int[] output = { 0, 1, 2 };
            RandomNumberGenerator.Shuffle(output);
            return output;
        }

        static int GenerateRandomChoice()
        {
            return Random.Shared.Next() % 3;
        }

        static int GetRandomReveal(int choice, int[] seq)
        {
            int winIndex = seq.IndexOf(0);
            return GetValueNotInOptions(choice, winIndex);
        }

        /// <summary>
        /// Returns the value that is neither a nor b in the set {0, 1, 2}. `a` and `b` must be mutually exclusive and elements of the set.
        /// </summary>
        /// <param name="a">First value to exclude</param>
        /// <param name="b">Second value to exclude</param>
        /// <returns></returns>
        static int GetValueNotInOptions(int a, int b)
        {
            if(a == 0)
            {
                return (b == 1) ? 2 : 1;
            }
            else if (a == 1)
            {
                return (b == 2) ? 0 : 2;
            }
            else
            {
                return (b == 1) ? 0 : 1;
            }
        }
    }
}