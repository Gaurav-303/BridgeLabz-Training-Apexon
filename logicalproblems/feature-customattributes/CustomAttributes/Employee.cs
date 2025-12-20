using logicalproblems.custom_exception;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace logicalproblems.feature2.CustomAttributes
{
    [Serializable]
    internal class Employee
    {
     public int id { get; set; }
        [NonSerialized]
        public string password;
    }
    public class serial
    {
        public  static void Main(string[] args)
        {
            Console.WriteLine("employee class is serializable");

        }
    }
}
