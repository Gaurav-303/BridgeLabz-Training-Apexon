using System;
using System.Collections.Generic;
using System.Linq;
using System.Reflection;
using System.Text;
using System.Threading.Tasks;

namespace NunitTesting
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Calculator c=new Calculator();
            Console.WriteLine("enter the values");
            int a = int.Parse(Console.ReadLine());
            int b = int.Parse(Console.ReadLine());

            Console.WriteLine("addition");
            int x = c.add(a,b);
            Console.WriteLine(x);

            Console.WriteLine("subtract");
            int s = c.sub(a, b);
            Console.WriteLine(s);

            Console.WriteLine("Multiply");
            int m = c.multiply(a, b);
            Console.WriteLine(m);

            Console.WriteLine("Divide");
            int d = c.divide(a, b);
            Console.WriteLine(d);

           

        }
    }
}
