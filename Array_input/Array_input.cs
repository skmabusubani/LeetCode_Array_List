using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace LeetCodes.Array_input
{
    public class Array_input
    {
        public static void Main()
        {
            Console.WriteLine("Enter the size of the array");
            int size = Convert.ToInt32(Console.ReadLine());

            Console.WriteLine("Enter the elements of the array:");
            int[] arr = new int[size];

            for(int i=0; i<size; i++)
            {
                arr[i] = int.Parse(Console.ReadLine());
            }

            Console.WriteLine("Enter the following oprator to perform the operation");
            Console.WriteLine("1. RemoveDuplicates");

            int option = Convert.ToInt32(Console.ReadLine());

            switch(option)
            {
                case 1:
                    int Count = Array_Sums_Sets.RemoveDuplicates(arr);
                    Console.WriteLine($"Result: {Count}");
                    break;
            
            }

        }
    }
}