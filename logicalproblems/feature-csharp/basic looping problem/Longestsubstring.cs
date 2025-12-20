using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace logicalproblems
{
    internal class Longestsubstring
    {
        static  string longestsubstring(string s1)
        {
            string result = "";
            for (int i = 0; i < s1.Length; i++)
            {
                string temp = "";

                for (int j = i; j >= 0; j--)
                {
                    if (temp.IndexOf(s1[j]) == -1)
                    


                        temp = s1[j] + temp;
                        


                    else break;
                }
                if (temp.Length > result.Length)
                {
                    result = temp;
                }

             }
            return result;   
        }
        static void Main(string[] args)
        {
            Console.Write("enter the string");
            string input = Console.ReadLine();
            string longest =  longestsubstring(input);
            Console.WriteLine(longest);
            
        }
    }

}
