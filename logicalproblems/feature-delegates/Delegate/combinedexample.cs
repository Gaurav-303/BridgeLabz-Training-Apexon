using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.InteropServices;
using System.Security.Cryptography.X509Certificates;
using System.Text;
using System.Threading.Tasks;

namespace logicalproblems.feature2.Delegate
{
    internal class combinedexample
    {
        public int id { get; set; }
        public string name { get; set; }
        public int salary { get; set; }
    };
    class Employee
    {
        static List<combinedexample> emp = new List<combinedexample>()
        {
            new combinedexample() { id = 1, name = "gaurav", salary = 50000 },
            new combinedexample() { id = 2, name = "gauri", salary = 800000 },
            new combinedexample() { id = 3, name = "raju", salary = 350000 }
        };

        public static void Main(string[] args)
        {
            // ---------- FUNC (returns upper name) ----------
            Func<combinedexample, string> getUpperName = e => e.name.ToUpper();

            // ---------- ACTION (prints employee details) ----------
            Action<combinedexample> printEmp = e =>
            {
                Console.WriteLine($"ID: {e.id}, Name: {e.name}, Salary: {e.salary}");
            };

            // ---------- PREDICATE (high salary) ----------
            Predicate<combinedexample> highSalary = e => e.salary > 50000;


            Console.WriteLine("=== Employees with High Salary ===");
            foreach (var emp1 in emp.FindAll(highSalary))
            {
                printEmp(emp1);  // ACTION
                Console.WriteLine("Upper Name: " + getUpperName(emp1)); // FUNC
                Console.WriteLine();
            }


        }
    }
}
