using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace logicalproblems.feature2.exception
{
    internal class BalanceExceptionMain
    {
        static void Main(string[] args)
        {

            try
            {
                int balance = 5000;
                Console.WriteLine("enter amount to withdraw");
                int amount = int.Parse(Console.ReadLine());
                if (balance < 0)
                    throw new ArgumentException(" balnace must be greater than zero: ");
                if (amount > balance)
                {
                    throw new InsufficientBalanceException("your balance  is not enough for this withdrawal");
                }
                balance -= amount;
                Console.WriteLine("withdrawal successfull remaning balance :"+balance);
            }
            catch (FormatException ex)
            {
                Console.WriteLine(ex.Message);
            }
            catch (ArgumentException ex)
            {
                Console.WriteLine(ex.Message);
            }
            catch (InsufficientBalanceException ex)
            {
                Console.WriteLine("transaction failed: " + ex.Message);

            }
            catch (Exception ex)
            {
                Console.WriteLine(ex.Message);
            }
            finally
            {
                Console.WriteLine("Thankyou for using ATM :");
            }

        }
    }
}
