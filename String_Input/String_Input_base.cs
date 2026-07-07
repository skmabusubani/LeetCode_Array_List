using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace LeetCodes.String_Input
{
    public class String_Input_base
    {
        public static void main()
        {
            Console.WriteLine("Enter input String");
            string input = Console.ReadLine();
            Console.WriteLine("Select the following operator to perform the operation");
            Console.WriteLine("1. LengthOfLongestSubstring");
            int option = Convert.ToInt32(Console.ReadLine());
            switch (option)
            {
                case 1: 
                    int res = LengthOfLongestSubstring.LengthOfLongestSubstrings(input);
                    Console.WriteLine("Result: " + res);
                    break;
                default:
                    Console.WriteLine("Invalid operator");
                    break;
            }
        }
    }
}