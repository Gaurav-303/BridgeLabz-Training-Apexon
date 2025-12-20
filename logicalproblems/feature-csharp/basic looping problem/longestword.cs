using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace logicalproblems
{
    internal class longestword
    {
        public static void Longestword(string s)
        {
            int wordcount = 0;
            string longestword = "";
            string currentword = "";
            for (int i = 0; i < s.Length; i++)
            {
                char c = s[i];
                if (c != ' ')
                {
                    currentword += c;

                }
                else
                {
                    if (currentword.Length > 0)
                    {
                        wordcount++;


                        if (currentword.Length > longestword.Length)
                        {
                            longestword = currentword;
                        }
                        currentword = "";
                    }
                }
            }
            if (currentword.Length > 0)
            {
                wordcount++;
                if (
                        currentword.Length > longestword.Length)
                {
                    longestword = currentword;
                }
                Console.WriteLine("total words:" + wordcount);
                Console.WriteLine("longest word:" + longestword);

            }
        }
        static void Main(string[] args)
        {
            Console.WriteLine("enter the string:");
            string input = Console.ReadLine();
            Longestword(input);


        }
    }
}   
