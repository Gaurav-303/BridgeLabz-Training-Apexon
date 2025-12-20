using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Text.RegularExpressions;

namespace logicalproblems.feature2.regexproblem;

internal class Digits
{
    static void Main()
    {
        string text = "Hello World 123";
        Regex regex = new Regex(@"\d+"); 

        if (regex.IsMatch(text))
            Console.WriteLine("Digits found!");
        else
            Console.WriteLine("No digits found.");
    }
}
