namespace Leetcode.Problems;


public class P0003_LengthOfLongestSubstring()
{
    public int LengthOfLongestSubstring(string s)
    {
        if (string.IsNullOrEmpty(s))
            return 0;

        if (s.Length == 1)
            return 1;

        HashSet<char> set = new HashSet<char>();
        int left = 0;
        int right = 1;
        int maxLength = 1;

        set.Add(s[left]);

        while (left <= right && right < s.Length)
        {
            if (!set.Contains(s[right]))
            {
                set.Add(s[right]);
                right++;
                maxLength = Math.Max(maxLength, set.Count);
            }
            else
            {
                set.Remove(s[left]);
                left++;
            }

            Console.WriteLine(string.Join(", ", set));
        }

        return maxLength;
    }
}