using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace stringreverse.problems
{
    internal class palin
    {
        public static bool IsPalindrome(string str)
        {
            int left = 0;
            int right = str.Length - 1;
            while (left < right)
            {
                if (str[left] == str[right])
                {
                    left++;
                    right--;
                }
                else
                {
                    return false;
                }
            }
            return true;
        }
        static void Main(string[] args)
        {
            Console.Write("enter the string");
            string input = Console.ReadLine();
            if (IsPalindrome(input))
            {
                Console.WriteLine("palindrome");

            }
            else
            {
                Console.WriteLine("not palindrome");
            }

        }
    }
}

