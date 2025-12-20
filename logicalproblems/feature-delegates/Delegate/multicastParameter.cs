using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace logicalproblems.feature2.Delegate
{
    internal class multicastParameter
    {
        public delegate void MyDelegate(int a, int b);
        internal class Multicast
        {
            public void Addition(int a, int b)
            {
                Console.WriteLine("Addition :"+(a+b));

            }
            public void Subtraction(int a,int b)
            {
                Console.WriteLine("Subtraction :"+(a-b));
                
            }
            public void Multiply(int a,int b)
            {
                Console.WriteLine("Multiply"+a*b);
            }
            public void Divide(int a, int b)
            {
                Console.WriteLine("Divide :"+a/b);
                
            }
            public static void Main(string[] args)
            {
                Multicast obj = new Multicast();

                MyDelegate d = obj.Addition;
                d += obj.Subtraction;
                d += obj.Multiply;
                d += obj.Divide;
                d(10,5);
            }
        }
    }

}

