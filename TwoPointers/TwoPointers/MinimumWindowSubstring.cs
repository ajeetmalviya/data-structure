namespace TwoPointers;

public abstract class MinimumWindowSubstring
{
    public static string MinWindow(string s, string t) 
    {
        if (t.Length == 0 || t.Length > s.Length)
            return "";
        
        int left = 0;
        int minLen = int.MaxValue;
        int startIndex = 0;

        var requiredFreq = new Dictionary<char, int>();
        var windowFreq = new Dictionary<char, int>();
        
        foreach (var c in t)
        {
            requiredFreq[c] = requiredFreq.GetValueOrDefault(c) + 1;
        }

        for (int right = 0; right < s.Length; right++)
        {
            var c = s[right];
            windowFreq[c] = windowFreq.GetValueOrDefault(c) + 1;
            
            while (IsValid(requiredFreq, windowFreq))
            {
                if (right - left + 1 < minLen)
                {
                    minLen = right - left + 1;
                    startIndex = left;
                }

                var leftChar = s[left];
                windowFreq[leftChar]--;
                left++;
            }
        }

        return minLen == int.MaxValue ? "" : s.Substring(startIndex, minLen);
    }

    private static bool IsValid(
        Dictionary<char, int> requiredFreq,
        Dictionary<char, int> windowFreq)
    {
        foreach (var kvp in requiredFreq)
        {
            if (!windowFreq.ContainsKey(kvp.Key) || windowFreq[kvp.Key] < kvp.Value)
                return false;
        }

        return true;
    }
}