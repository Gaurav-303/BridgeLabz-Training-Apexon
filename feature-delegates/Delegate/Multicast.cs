using System;
using System.Collections.Generic;
using System.Linq;
using System.Linq.Expressions;
using System.Reflection;
using System.Text;
using System.Threading.Tasks;

namespace logicalproblems.feature2.Delegate
{
 public  delegate void MyDelegate();
    internal class Multicast
    {
        public void MethodA()
        {
            Console.WriteLine("methodA exceuted:");
        }
        public void MethodB()
        {
            Console.WriteLine("methodB executed:");
        }
        public void MethodC()
        {
            Console.WriteLine("methodC executed:");
        }
        public static void Main(string[] args)
        {
            Multicast obj = new Multicast();

            MyDelegate d = obj.MethodA;   
            d += obj.MethodB;
            d += obj.MethodC;

            d();



        }
    }
}
