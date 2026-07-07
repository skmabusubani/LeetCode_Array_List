using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace LeetCodes.Array_input
{
    public static class Array_Sums_Sets
    {
        // 3Sum Closest
        public static int ThreeSumClosest(int[] nums, int target)
        {
            Array.Sort(nums);

            if(nums.Length < 3) return 0;

            int closestSum = nums[0] + nums[1] + nums[2];

            for(int i=0; i<nums.Length; i++)
            {
                if(i>0 && nums[i] == nums[i-1]) continue;

                int left  = i+1;
                int right = nums.Length -1;

                while(left < right)
                {
                    int sum = nums[i] + nums[left] + nums[right];

                    if(sum > target) return sum;

                    if(Math.Abs(target - sum) < Math.Abs(target - closestSum))
                    {
                        closestSum = sum;
                    }

                    if(sum < target)
                    {
                        left++;
                    }
                    else
                    {
                        right--;
                    }


                }
            }
            return closestSum;
        }

        // 4Sum
        public static IList<IList<int>> FourSum(int[] nums, int target)
        {
            Array.Sort(nums);
            List<IList<int>> result = new List<IList<int>>();

            for(int i=0; i<nums.Length-3; i++)
            {
                if(i>0 && nums[i] == nums[i-1]) continue;

                for(int j = i+1; j<nums.Length-2; j++)
                {
                    if(j> i+1 && nums[j] == nums[j-1]) continue;

                    int left = j+1;
                    int right = nums.Length-1;

                    while(left < right)
                    {
                        long sum =  (long) nums[i] + nums[j] + nums[left] + nums[right];

                        if(sum == target)
                        {
                            result.Add(new List<int>{nums[i], nums[j], nums[left], nums[right]});
                            left++;
                            right--;
                            while(left < right && nums[left] == nums[left-1]) left++;
                            while(left <right && nums[right] == nums[right+1]) right--;
                        }
                        else if(sum < target)
                        {
                            left++;
                        }
                        else
                        {
                            right--;
                        }
                    }
                }
            }
            return result;

        }

        // 3Sum
        public static IList<IList<int>> ThreeSum(int[] nums, int target)
        {
            Array.Sort(nums);
            List<IList<int>> result = new List<IList<int>> ();

            for(int i=0; i<nums.Length-2; i++)
            {
                if(i>0 && nums[i] == nums[i-1]) continue;

                int left = i+1;
                int right = nums.Length-1;

                while(left < right)
                {
                    int sum = nums[i] + nums[left] + nums[right];

                    if(sum == target)
                    {
                        result.Add(new List<int> {nums[i], nums[left], nums[right]});
                        left++;
                        right--;
                        while(left<right && nums[left] == nums[left-1]) left++;
                        while(left<right && nums[right] == nums[right+1]) right--;
                    }else if(sum <target)
                    {
                        left++;
                    }
                    else
                    {
                        right--;
                    }
                }
            }
            return result;
        }

        // 2Sum
        public static int[] TwoSum(int[] nums, int target)
        {
            Dictionary<int, int> result = new Dictionary<int,int>();
            result[nums[0]]= 0;

            for(int i =1; i<nums.Length;i++)
            {
                int second = target - nums[i];

                if (result.ContainsKey(second))
                {
                    return new int[] {result[second],i};
                }
                result[nums[i]]= i;
            }
            return new int[]{};
        }

        //RemoveElement
        public static int RemoveElement(int[] nums, int val)
        {
            int left =0, right = nums.Length-1;

            while(left <= right)
            {
                if(nums[left] == val)
                {
                    nums[left] = nums[right];
                    right--;
                }
                else
                {
                    left++;
                }
            }
            return left;
        }

        // RemoveDuplicates

        public static int RemoveDuplicates(int[] nums)
        {
            int k = 1, count = 1;

            while(count < nums.Length)
            {
                if(nums[count] != nums[count - 1])
                {
                    nums[k] = nums[count];
                    k++;
                }
                count++;
            }
            return k;
        }

    }
    
}