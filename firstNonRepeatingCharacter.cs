using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace logicalproblems
{
    internal class firstNonRepeatingCharacter
    {
        static char nonrepeating(string s)
        {
            Dictionary<char, int> d = new Dictionary<char, int>();
            foreach(char c in s)
            {
                if (d.ContainsKey(c))
                {
                    d[c]++;
                } else
                {
                    d[c]=1;
                }
               

            }
            foreach(var c in s)
            {
                if (d[c] == 1)
                {
                    return c;
                   
                }
            }
            return '0';  
        }
        static void Main(string[] args)
        {
            Console.WriteLine("enter the string");
            string input = Console.ReadLine();
            Console.WriteLine(nonrepeating(input));
        }

    }
}
