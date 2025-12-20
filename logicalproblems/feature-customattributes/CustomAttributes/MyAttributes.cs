using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace logicalproblems.feature2.CustomAttributes
{
    [AttributeUsage(AttributeTargets.Class | AttributeTargets.Method)]
    internal class MyAttributes:Attribute
    {
        public  string Message{get; set;}
        public MyAttributes(string message)
        {
            Message = message;
        }
    }
    [MyAttributes(" this is special" )]
    public class Test
    {
        public void Display()
        {
            Console.WriteLine("inside display method");
        }

    }
    public class program
    {
        public static void Main(string[] args)
        {
            Type t = typeof(Test);
                object[] attri = t.GetCustomAttributes(false);
            foreach(var item in attri)
            {
                if(item is MyAttributes myattr)
                {
                    Console.WriteLine(" attrbutes Message " + myattr.Message);

                }
            }
            Test obj = new Test();
            obj.Display();
        }
    }

}
