namespace TwoPointers;

//424
public abstract class LongestRepeatingCharacterReplacement {
    public static int CharacterReplacement(string s, int k)
    {
        int left = 0;
        int maxLen = 0;
        var dict = new Dictionary<char, int>();
        for (int right = 0; right < s.Length; right++)
        {
            var ch = s[right];
            // dict[ch] = dict.GetValueOrDefault(ch) + 1; or below if condition
            
            if (!dict.TryAdd(ch, 1))
            {
                dict[ch]++;
            }
            
            while (right - left + 1 - dict.Values.Max() > k)
            {
                dict[s[left]]--;
                left++;
            }
            
            maxLen = Math.Max(maxLen, right - left + 1);
        }
        
        return maxLen;
    }
}