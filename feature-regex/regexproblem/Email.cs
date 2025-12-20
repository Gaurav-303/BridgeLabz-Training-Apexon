using System;
using System.Collections.Generic;
using System.Linq;
using System.Text.RegularExpressions;
using System.Threading.Tasks;

namespace logicalproblems.feature2.regexproblem
{
    internal class Email
    {
        static void validemail(string email, string pattern)
        {
            if (Regex.IsMatch(email,pattern))
            {
                Console.WriteLine("valid Email");
            }
            else
            {
                Console.WriteLine("not a valid email");
            }
        }
         static void Main(string[] args)
        {

            Console.WriteLine("enter the email:");

            string input = Console.ReadLine();
           
            string pattern = @"^[\w.-]+[\d+]+@[\w.-]+\.\w+$"; 
            validemail(input, pattern);
        }
    }


}
