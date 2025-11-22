using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace logicalproblems
{
    internal class compression
    {
        static string CompressString(string s)
        {
            StringBuilder sb= new StringBuilder();
            int i = 0;
            int n = s.Length;
            while(i<n)
            {
                int count = 0;
                char charcter= s[i];
                while(i<n && s[i] == charcter)
                {
                    count++;
                    i++;
                }
                sb.Append(charcter);
                sb.Append(count);
            }
            return sb.ToString();

        }
        static void Main(string[] args)
        {
            Console.Write("enter the string");
            string input = Console.ReadLine();
            Console.WriteLine(CompressString(input));
        }
    }
}
