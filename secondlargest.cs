using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace logicalproblems
{
    internal class secondlargest
    {
        public static int SecondLargestNumber(int[] nums)
        {
            int secondlargest = int.MinValue;
            int largest = int.MinValue; 
            for(int i=0; i < nums.Length; i++)
            {
                if (nums[i] > largest)
                {
                    secondlargest = largest;
                    largest = nums[i];
                }
                else
                {
                    if (nums[i] > secondlargest && nums[i] !=largest)
                    {
                        secondlargest = nums[i];

                    }
                }
                
            }
            return secondlargest;
        }
        public static void Main(string[] args)
        {
            Console.WriteLine("enter the array:");
            int[] arr = new int[6];
            for (int i=0;i<arr.Length; i++)
            {
                arr[i] = int.Parse(Console.ReadLine());
            }
            
            Console.WriteLine(SecondLargestNumber(arr));

        }
    }
}
