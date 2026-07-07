using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace LeetCodes.Array_input
{
    public class Array_number_input
    {
        public static void main()
        {
            Console.WriteLine("Enter the size of the array");
            int size = Convert.ToInt32(Console.ReadLine());

            int[] arr = new int[size];

            for(int i=0; i<size; i++)
            {
                arr[i] = int.Parse(Console.ReadLine());
            }

            // int [] arr = Enumerable.Range(0,size)
            //                     .Select(i => int.Parse(Console.ReadLine()))
            //                     .ToArray();


            Console.WriteLine("Enter the target:");
            int target = Convert.ToInt32(Console.ReadLine());

            Console.WriteLine("Select the following operator to perform the operation");
            Console.WriteLine("1. ThreeSumClosest");
            Console.WriteLine("2. FourSum");
            Console.WriteLine("3. ThreeSum");
            Console.WriteLine("4. TwoSum");
            Console.WriteLine("5. RemoveElement");

            int option = Convert.ToInt32(Console.ReadLine());

            switch (option)
            {
                case 1:
                    int result = Array_Sums_Sets.ThreeSumClosest(arr, target);
                    Console.WriteLine("Result: " + result);
                    break;
                case 2:
                    var resultset = Array_Sums_Sets.FourSum(arr, target);
                    foreach(var set in resultset)
                    {
                        Console.WriteLine("Result: [" + string.Join(",", set) + "]");
                    }
                    break;
                case 3:
                    var resultset_3sum = Array_Sums_Sets.ThreeSum(arr, target);
                    foreach(var set in resultset_3sum)
                    {
                        Console.WriteLine("Result: [" + string.Join(",",set)+ "]");
                    }
                    break;
                case 4:
                    var resultset_2sum = Array_Sums_Sets.TwoSum(arr, target);
                    foreach(var set in resultset_2sum)
                    {
                        Console.Write("{" + string.Join(",",set) + "}");
                    }
                    break;
                case 5:
                    int Uniquenumberscount = Array_Sums_Sets.RemoveElement(arr, target);
                    Console.WriteLine("Unique numbers count: " + Uniquenumberscount);
                    break;
                default:
                    Console.WriteLine("Invalid operator");
                    break;
            }


        }
    }
}