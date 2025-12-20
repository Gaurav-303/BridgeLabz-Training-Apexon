using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace logicalproblems.feature2.Linq
{
    class Employee
    {
        public int id { get; set; }
        public string name { get; set; }
        public string department { get; set; }
        public int salary { get; set; }
        public override string ToString()
        {
            return $"ID: {id}, Name: {name}, Dept: {department}, Salary: {salary}";
        }
    }

    internal class program
    {
        static void Main(string[] args)
        {
            List<Employee> employee = new List<Employee>()
        {
            new Employee { id = 1, name = "gaurav", department = "it", salary = 90000 },
            new Employee { id = 2, name = "gauri", department = "executive", salary = 30000 },

            new Employee { id = 3, name = "garima", department = "hr", salary = 35000 },
            new Employee { id = 4, name = "ganit", department = "support", salary = 26000 }
        };

            var dept1 = employee.GroupBy(e => e.department = e.name).ToList();
           foreach(var i in dept1)
            {
                Console.WriteLine(i);
            }
            Console.WriteLine(" ");

            //var wage = employee.Where(e => e.salary > 50000).ToList();
            //foreach (var n in wage)
            //Console.WriteLine(n);
            //Console.WriteLine(" ");


            //var name = employee.Select(e => e.name).ToList();
            //foreach (var n in name)
            //Console.WriteLine(n);
            //Console.WriteLine(" ");

            //var sortsalary = employee.OrderBy(e => e.salary).ToList();
            //foreach (var n in sortsalary)
            //Console.WriteLine(n);
            //Console.WriteLine(" ");

            //var descsalary = employee.OrderByDescending(e => e.salary).ToList();
            //foreach (var n in descsalary)
            //Console.WriteLine(n);
            //Console.WriteLine(" ");

            //var secondarySorting = employee.OrderBy(e => e.department).ThenBy(e => e.salary).ToList();
            //foreach (var n in secondarySorting)
            //Console.WriteLine(n);
            //Console.WriteLine(" ");

            //var uniquedepartment = employee.Select(e=>e.department).Distinct().ToList();
            //foreach (var n in uniquedepartment)
            //Console.WriteLine(n);
            //Console.WriteLine(" ");

            //var totalsalary = employee.Sum(e => e.salary).ToString();
            //foreach (var n in totalsalary)
            //Console.WriteLine(n);
            //Console.WriteLine(" ");

            //var averagesalary = employee.Average(e => e.salary).ToString();
            //Console.WriteLine(averagesalary);
            //Console.WriteLine(" ");

            //var Min = employee.Min(e => e.salary).ToString();
            //Console.WriteLine(Min);
            //Console.WriteLine(" ");
            //var Max = employee.Max(e => e.salary).ToString();
            //Console.WriteLine(Max);
            //Console.WriteLine(" ");


            //var countdepartment = employee.Count(e => e.department == "it").ToString();
            //Console.WriteLine(countdepartment);
            //Console.WriteLine(" ");

            //var range = employee.Any(e => e.salary > 80000).ToString();
            //Console.WriteLine(range);
            //Console.WriteLine(" ");

            //var all = employee.All(e => e.salary > 20000).ToString();
            
            //Console.WriteLine(all);
            //Console.WriteLine(" ");

            //var emp = employee.First();
            //Console.WriteLine(emp);
            //Console.WriteLine(" ");


            //var nullemployee = employee.FirstOrDefault(e => e.id == 10);
            //Console.WriteLine(nullemployee);
            //Console.WriteLine(" ");


            //var skip = employee.Skip(2);
            //foreach (var n in skip)
            //Console.WriteLine(n);
            //Console.WriteLine(" ");

            //var take = employee.Take(2);
            //foreach (var n in take )
            //Console.WriteLine(n);
            //Console.WriteLine(" ");


            //var salarytake = employee.TakeWhile(e => e.salary >= 60000).ToString();
            //foreach (var n in salarytake)
            //Console.WriteLine(n);
            //Console.WriteLine(" ");

            ////joins
            //// creating Department list
            //var departments = new List<dynamic>()
            //{
            //new {departmentName="it",Location="bangalore" },
            //new {departmentName="hr",Location="Mumbai"},
            //new {departmentName="finance",Location="pune"}
            //};

            ////
            //var join = employee.Join(
            //  departments,
            //e => e.department,
            //d => d.departmentName,
            //  (e, d) => new {
            //      e.name,

            //      e.department,
            //      d.Location,
            //  }

            //);
            //// combine two employee list
            //var moreemployee = new List<Employee>()
            //{
            //    new Employee { id=33,name="gaurav",department="it",salary=50000}

            //};
            //var concat = employee.Concat(moreemployee);
            //foreach (var n in concat)
            //Console.WriteLine(n);
            //Console.WriteLine(" ");




            ////From a list of "teams" where each team has multiple employees, flatten all employees into one list
            //var teams = new List<List<Employee>>()
            //{
            //    new List<Employee>{
            //    new Employee{id=101,name="team1",department="it",salary=70000},
            //    new Employee{id=102,name="team2",department="it",salary=80000},
            //    },
            //new List<Employee> {
            //new Employee { id = 103, name = "team23", department = "it", salary = 90000 }

            //}
            //};
            ////SELECT MANY DATA
            //var combinedata = teams.SelectMany(t => t);
            //foreach (var n in combinedata)
            //Console.WriteLine(n);
            //Console.WriteLine(" ");

        }
    }
}
    


 
   

