using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace LeetCodes.String_Input
{
    public static class LengthOfLongestSubstring
    {
        public static int LengthOfLongestSubstrings(string s)
        {
            List<char> sets = new List<char>();
            int right =0, length =0;

            for(int left =0; left <s.Length; left++)
            {
                while(sets.Contains(s[left]))
                {
                    sets.Remove(s[right]);
                    right++;
                }

                sets.Add(s[left]);
                length = Math.Max(length, sets.Count);
            }
            return length;
        }
    }
}