namespace TwoPointers;

public abstract class LengthOfLongestSubstringClass
{
    //abcabcbb
    //abc, bca, cba
    public static int LengthOfLongestSubstring(string s)
    {
        int n = s.Length;
        int left = 0;
        int maxLen = 0;
        
        var dict = new Dictionary<char, int>();
        for (int right = 0; right < n; right++)
        {
            var ch = s[right];
            if (!dict.ContainsKey(ch))
            {
                dict[ch] = right;
            }
            else
            {
                left = Math.Max(left, dict[ch] + 1);
                dict[ch] = right;
            }

            maxLen = Math.Max(maxLen, right - left + 1);
        }
        return maxLen;
    }

    public static int LengthOfLongestSubstringUsingWhile(string s)
    {

        int left = 0;
        int maxLen = 0;

        var dict = new Dictionary<char, int>();

        for (int right = 0; right < s.Length; right++)
        {
            char ch = s[right];

            // Count the incoming character
            if (!dict.ContainsKey(ch))
            {
                dict[ch] = 1;
            }
            else
            {
                dict[ch]++;
            }

            // Shrink the window until the duplicate is removed
            while (dict[ch] > 1)
            {
                dict[s[left]]--;
                left++;
            }

            // Calculate the maximum valid window length
            maxLen = Math.Max(maxLen, right - left + 1);
        }

        return maxLen;
    }
}