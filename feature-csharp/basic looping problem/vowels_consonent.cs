using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace logicalproblems
{
    internal class vowels_consonent
    {
        public static int checkvowelconsonent(string s)
        {
            int vowels = 0;
            int consonent = 0;
            foreach (char c in s.ToLower())
            {
                if ("aeiou".Contains(c))
                {
                    vowels++;
                    
                }
                else
                {
                    consonent++;
                }
            }
            Console.WriteLine("vowels: " + vowels);
            Console.WriteLine("consonents: " + consonent);
            return vowels;

        }
        static void Main(string[] args)
        {
            Console.WriteLine("enter the string");
            string input = Console.ReadLine();
            checkvowelconsonent(input);
        }
    }
}
