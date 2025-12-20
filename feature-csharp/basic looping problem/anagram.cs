using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace logicalproblems
{
    internal class anagram
    {
        public static bool IsAnagram(string s1, string s2)
        {
            int n = s1.Length;
            int m = s2.Length;
            if (n != m)
            {
                return false;
            }
            else
            {
                int[] arr = new int[256];
                for (int i = 0; i < n; i++)
                {
                    arr[s1[i]]++;
                    arr[s2[i]]--;
                }
               
                for (int k = 0; k < 256; k++)
                {
                    if (arr[k] != 0)

                        return false;
                }
                return true;

            }
        }

        static void Main(string[] args)
        {

            Console.Write("enter the first string");
            string s1 = Console.ReadLine();



            Console.Write("enter the second string");
            string s2 = Console.ReadLine();
            if (IsAnagram(s1, s2))
            {
                Console.Write("anagram");
            }
            else
            {
                Console.Write("not anagram");
            }
        }
    }
}

