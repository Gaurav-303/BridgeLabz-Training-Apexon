using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace logicalproblems.feature2.exception
{
    internal class MultipleCatch
    {
        static void Main(string[] args)
        {
            try
            {
                int[] arr = { 1, 2, 3 };
                Console.WriteLine(arr[5]);
            }
            catch (IndexOutOfRangeException ex)
            {
                Console.WriteLine("Index error:" +ex.Message);
            }
            catch (Exception ex)
            {
                Console.WriteLine("General error" + ex.Message);
            }
        }
    }
}
