using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.CompilerServices;
using System.Text;
using System.Threading.Tasks;

namespace logicalproblems.feature2.CustomAttributes
{
    internal class obsolete
    {
        [Obsolete("this method is old use newmethod instead")]
        public void oldmethod()
        {
            Console.WriteLine("this method is old");
        }
        public void newmethod()
        {
            Console.WriteLine("new method");
        }
        public class Demo
        {
            public static void Main(string[] args)
            {
                obsolete obs = new obsolete();
                obs.newmethod();
                obs.oldmethod();
            }
        }
    }
}
