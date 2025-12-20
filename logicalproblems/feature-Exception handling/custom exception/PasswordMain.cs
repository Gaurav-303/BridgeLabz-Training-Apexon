using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace logicalproblems.custom_exception
{
    internal class PasswordMain
    {
        static void Main(string[] args)
        {
            try
            {
                string password = "hello123";
                if (password.Length < 8)
                {
                    throw new InvalidPasswordException("password must be atleast 8 characters!");

                }
                Console.WriteLine("password is valid!");
            }

            catch (InvalidPasswordException ex)
            {
                Console.WriteLine(ex.Message);

            }
        }
    }
}
