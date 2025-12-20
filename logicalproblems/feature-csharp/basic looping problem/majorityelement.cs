using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace logicalproblems
{
    internal class majorityelement
    {
        public static int FindMajorityElement(int[] arr)
        {
            int majorityelement = arr[0];
            int max = 0;
            for (int i = 0; i < arr.Length; i++)
            {
                int count = 0;
                for (int j = 0; j < arr.Length; j++)
                {
                    if (arr[i] == arr[j])
                    {
                        count++;
                    }
                }
                if (count > max)
                {
                    max = count;
                    majorityelement = arr[i];
                }
            }
            return majorityelement;
        }

        static void Main(string[] args)
        {
            int[] arr = { 2, 2, 1, 1, 1, 2, 2 };
            Console.WriteLine(FindMajorityElement(arr));
        }
    }
}
