using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace logicalproblems.custom_exception
{
    internal class AgeMain
    {
        static void Main(string[] args)
        {
            try
            {


                Console.WriteLine("enter the age");
                int age = int.Parse(Console.ReadLine());

                if (age < 18)
                {
                    throw new InvalidAgeException("age must be 18 or above!");
                }
                Console.WriteLine("Access granted.");
            }
            catch(InvalidAgeException ex) 
            {
                Console.WriteLine("error:"+ ex.Message);
            }

        }
        

    }
}
