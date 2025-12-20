using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace logicalproblems.feature2.Delegate
{
    internal class func
    {
        public int id { get; set; }
        public string name { get; set; }
    }
    public class funcemployee
    {
        static void Main(string[] args)
        {
            Func<func, string> getuppername = emp => emp.name.ToUpper();
            func f = new func();
            {
                f.id = 1;
                 f.name = "Gaurav & Mishra";
            }
            string uppername = getuppername(f);
            Console.WriteLine(uppername);


        }

    }
}

