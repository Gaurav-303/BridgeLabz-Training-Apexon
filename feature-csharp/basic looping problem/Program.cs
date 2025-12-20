using System;
class Program
{
    static void Main()
    {

        Console.Write("enter the string");
        string input = Console.ReadLine();
        string reversed = ReverseString(input);
        Console.WriteLine("Reversed string:" + reversed);
    }



    static string ReverseString(string str)
    {
        char[] chararray = str.ToCharArray();
        Array.Reverse(chararray);
        return new string(chararray);
    }
}
