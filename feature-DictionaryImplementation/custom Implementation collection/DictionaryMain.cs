using logicalproblems.custom_collection;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace logicalproblems.custom_Implementation_collection
{
    internal class DictionaryMain
    {
        static void Main(string[] args)
        {
            DictionaryImplementation<string, int> dict = new DictionaryImplementation<string, int>();
            dict.Add("age", 25);
            dict.Add("marks", 90);
            Console.WriteLine("Age=" + dict.Get("age"));
            Console.WriteLine("marks=" + dict.Get("marks"));

            Console.WriteLine("Contains 'age'? " + dict.ContainsKey("age"));
            Console.WriteLine("Contains 'height'? " + dict.ContainsKey("height"));

            dict.Remove("age");
            Console.WriteLine("Contains 'age' after remove? " + dict.ContainsKey("age"));

            Console.WriteLine("Program finished successfully.");

        }
    }
}
