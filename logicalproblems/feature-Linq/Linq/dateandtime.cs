using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace logicalproblems.feature2.Linq
{
    internal class dateandtime
    {
        public int id { get; set; }
        public string name { get; set; }


        public DateTime joindate { get; set; }
        public DateTime birthdate { get; set; }
        public DateTime lastlogin { get; set; }
    }
    internal class empdatetime
    {
        public static void Main(string[] args)
        {
            List<dateandtime> dates = new List<dateandtime>()
    {
        new dateandtime{id=1,name="gaurav",joindate= new DateTime(2023-01-12),birthdate=new DateTime(2000-10-02),lastlogin=DateTime.Parse("2025,12,02    09:30 AM" )},
         new dateandtime{id=2,name="gauri",joindate= new DateTime(2023-01-12),birthdate=new DateTime(2001-09-15),lastlogin=DateTime.Parse("2025,12,02    08:30 AM" )},
          new dateandtime{id=3,name="garima",joindate= new DateTime(2023-01-12),birthdate=new DateTime(2003-08-25),lastlogin=DateTime.Parse("2025,12,02  03:30 AM" )},
           new dateandtime{id=4,name="ganit",joindate= new DateTime(2023-01-12),birthdate=new DateTime(2004-07-15),lastlogin=DateTime.Parse("2025,12,02  12:30 AM" )},
    };
            Console.WriteLine("date and time of employee are loaded successfully!: ");


            // birthdate
            var birthdayToday = dates.Where(e => e.birthdate.Day == DateTime.Today.Day &&
                          e.birthdate.Month == DateTime.Today.Month).ToList();
            foreach (var n in birthdayToday)
            {
                Console.WriteLine(n.name);
            }

            //Age Calculation
            var agenow = dates.Select(e => new
            {
                e.name,
                Age = DateTime.Now.Year - e.birthdate.Year - (DateTime.Now.DayOfYear < e.birthdate.DayOfYear ? 1 : 0)
            }).ToList();
            foreach (var n in agenow)
            {
                Console.WriteLine(n.name + n.Age);
            }
            Console.WriteLine(" ");


            // employee who login today 

            var todaylogin = dates.Where(e => e.lastlogin.Date == DateTime.Today).ToList();
            foreach (var n in todaylogin)
            {
                Console.WriteLine(n.name);
            }
                    Console.WriteLine(" ");

            // login before 12pm
            var timerange = dates.Where(e => e.lastlogin.TimeOfDay > new TimeSpan(12, 0, 0)).ToList();
            foreach(var n in timerange)
            {
                Console.WriteLine(n.name);
            }
            Console.WriteLine(" ");

            // sort by login time 
            var sortasec = dates.OrderBy(e => e.lastlogin).ToList();
            foreach(var n in sortasec)
            {
                Console.WriteLine(n.name);

            }
            Console.WriteLine(" ");

            // Sort by login time descending
            var desctime = dates.OrderByDescending(e => e.lastlogin.TimeOfDay).ToList();
            foreach(var n in desctime)
            {
                Console.WriteLine(n.name);

            }
            Console.WriteLine(" ");


            //group employee by hour of login
            var groupbyhour = dates.GroupBy(e => e.lastlogin.Hour)
            .Select(g => new { Hour = g.Key, Count = g.Count() });

            foreach(var g in groupbyhour)
            {
                Console.WriteLine("Hour " + g.Hour + " " + g.Count + " employees");

            }
            Console.WriteLine(" ");

            // joining on a particular date

            DateTime targetdate = new DateTime(2023, 01, 01);

            var beforespecificdate = dates.Where(e => e.joindate < targetdate).ToList();
            foreach(var n in beforespecificdate)
            {
                Console.WriteLine(n.name+"joined date"+ n.joindate.ToShortDateString());

            }
            Console.WriteLine(" ");




        }







    }
    }

