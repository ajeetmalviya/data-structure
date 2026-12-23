namespace TwoPointers;

public abstract class PermutationInString
{
    public static bool CheckInclusion(string s1, string s2)
    {
        if (s1.Length > s2.Length)
        {
            return false;
        }

        var requiredFreq = new Dictionary<char, int>();
        var windowFreq = new Dictionary<char, int>();

        // Store the character frequencies of s1.
        foreach (char c in s1)
        {
            requiredFreq[c] = requiredFreq.GetValueOrDefault(c) + 1;
        }

        int left = 0;
        for (int right = 0; right < s2.Length; right++)
        {
            var c = s2[right];
            windowFreq[c] = windowFreq.GetValueOrDefault(c) + 1;

            while (right - left > s1.Length)
            {
                var outgoingChar = s2[left];
                windowFreq[outgoingChar]--;
                
                // Remove the key if its frequency becomes zero.
                if (windowFreq[outgoingChar] == 0)
                {
                    windowFreq.Remove(outgoingChar);
                }
                left++;
            }
            // Compare frequencies when the window size is correct.
            if (right - left + 1 == s1.Length)
            {
                if (AreEqual(requiredFreq, windowFreq))
                {
                    return true;
                }
            }
        }
        return false;
    }

    private static bool AreEqual(Dictionary<char, int> requiredFreq,
        Dictionary<char, int> windowFreq)
    {
        // return requiredFreq.Count == windowFreq.Count && requiredFreq.All(item => windowFreq.ContainsKey(item.Key) && windowFreq[item.Key] == item.Value);
        
        if (requiredFreq.Count != windowFreq.Count)
        {
            return false;
        }

        foreach (var item in requiredFreq)
        {
            if (!windowFreq.ContainsKey(item.Key) ||
                windowFreq[item.Key] != item.Value)
            {
                return false;
            }
        }
        return true;
    }
}