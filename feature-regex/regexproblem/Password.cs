using System;
using System.Collections.Generic;
using System.Linq;
using System.Text.RegularExpressions;
using System.Threading.Tasks;

namespace logicalproblems.feature2.regexproblem
{
    internal class Password
    {
        public static void StrongPassword(string password)
        {
            string pattern = @"^(?=.*[A-Z])(?=.*[a-z])(?=.*\d)(?=.*[@$!%*?&]).{8,}$";
            if (password == null)
            {
                throw new ArgumentNullException("password");
            }
            bool strong = Regex.IsMatch(password, pattern);
            if (strong)
            {
                Console.WriteLine("strong password");
            } else
            {
                Console.WriteLine(" weak password again write it using special character and atleast 8 characters were there in it");
            }
               

        }
        static void Main(string[] args)
        {
            Console.WriteLine("enter the password");
            string password = Console.ReadLine();
            StrongPassword(password);
        }
    }
}
