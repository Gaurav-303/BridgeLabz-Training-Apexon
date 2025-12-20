using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace logicalproblems
{
    internal class slidingwindow
    {
      static string longestsubstring(string s)
        {
            int left = 0;
            int maxlen = 0;
            int startindex = 0;
            HashSet<char> set = new HashSet<char>();
            for(int right = 0;right < s.Length; right++)
            {
                while (set.Contains(s[right]))
                {
                    set.Remove(s[left]);
                    left++;
                }
                set.Add(s[right]);
                if(right-left+1 >maxlen)
                {
                    maxlen = right - left + 1;
                    startindex = left;
                }

            }
            return s.Substring(startindex, maxlen);
        }

        static void Main(string[] args)
        {
            Console.Write("enter the string");
            string input = Console.ReadLine();
            string output = longestsubstring(input);
            Console.WriteLine("the longestb substring without repeating characters is;" + output);

        }
     }
}

