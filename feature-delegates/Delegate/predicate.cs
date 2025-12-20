using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace logicalproblems.feature2.Delegate
{
    internal class predicate
    {
        public static void Main(string[] args)
        {
            Predicate<int> isPrime = n =>
            {
                if (n <= 1)
                    return false;

                for (int i = 2; i <= Math.Sqrt(n); i++)
                {
                    if (n % i == 0)
                        return false;
                }

                return true;
            };

            int[] numbers = { 1, 4, 5, 24, 3, 7, 31, 23 };
            foreach (int num in numbers)
            {
                Console.WriteLine($"{num} isPrime: {isPrime(num)}");
            }

        }
    }
}


