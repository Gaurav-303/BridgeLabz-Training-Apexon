using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace logicalproblems.feature2.Delegate
{
    internal class action
    {
        static void Main(string[] args)
        {
            Action<int[]> printMaxMin = arr =>
            {
                int max = arr.Max();

                int min = arr.Min();
                Console.WriteLine("maximum:" + max);
                Console.WriteLine("minimum:" + min);

            };
            int[] numbers = { 1, 3, 93, 105, 65, 13 };
            printMaxMin(numbers);

        }
    }
}

