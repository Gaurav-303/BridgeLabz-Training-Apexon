using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace logicalproblems.feature2.exception
{
    internal class DivideByZero
    {
        static void Main(string[] args)
        {
            try
            {
                Console.WriteLine("Enter a number:");
                int num = int.Parse(Console.ReadLine());

                int result = 100 / num;
                Console.WriteLine("Result: " + result);
            }
            catch (DivideByZeroException ex)
            {
                Console.WriteLine("You cannot divide by zero!");
            }
            catch (FormatException ex)
            {
                Console.WriteLine("Please enter only numbers!");
            }
            catch (Exception ex)
            {
                Console.WriteLine("General error: " + ex.Message);
            }
        }
    }    
}
