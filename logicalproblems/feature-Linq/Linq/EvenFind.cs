using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace logicalproblems.feature2.Linq
{
    internal class EvenFind
    {
       static void Main(string[] args)
        {
            List<int> numbers = new List<int>() { 1,2,3,4,5,6,7,};
            var result = numbers.Where(n => n % 2 == 0).ToList();
             foreach(var n in result)
            {
                Console.Write(n +" ");
            }
            

        }
    }
}
