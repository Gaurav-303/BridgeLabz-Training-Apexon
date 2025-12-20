using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace logicalproblems
{
    internal class Rotationstring
    {
        static bool IsRotation(string s1,string s2)
        {
            if(s1.Length!=s2.Length || s1.Length == 0)
            {
                return false;
            }
            string temp = s1 + s1;
            return temp.Contains(s2);
            
        }
       static void Main(string[] args)
        {
            Console.WriteLine("enter the first string");
            string input1 = Console.ReadLine();
            Console.WriteLine("enter the second string");
            string input2 = Console.ReadLine();
            if (IsRotation(input1, input2))
            {
                Console.WriteLine("rotational string");

            }
            else
            {
                Console.WriteLine("not rotational string");
            }
        } 

    }
}
