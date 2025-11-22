using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace logicalproblems
{
    internal class countOdd_even
    {
        static void Main()
        {
            int[] arr = { 10, 11, 12, 13, 14 };

            int even = 0;
            int odd = 0;

            foreach (int num in arr)
            {
                if (num % 2 == 0)
                    even++;
                else
                    odd++;
            }

            Console.WriteLine("Even: " + even);
            Console.WriteLine("Odd: " + odd);
        }
    }
}


