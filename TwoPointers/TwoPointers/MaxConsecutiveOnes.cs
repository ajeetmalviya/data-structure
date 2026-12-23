namespace TwoPointers;

public abstract class MaxConsecutiveOnes
{
    public static int FindMaxConsecutiveOnes(int[] nums, int k)
    {
        int left = 0;
        int maxLen = 0;
        int zeroCount = 0;

        for (int right = 0; right < nums.Length; right++)
        {
            if (nums[right] == 0)
            {
                zeroCount++;
            }
            
            while (zeroCount > k)
            {
                if (nums[left] == 0)
                {
                    zeroCount--;
                }
                left++;
            }
            
            maxLen = Math.Max(maxLen, right - left + 1);
        }

        return maxLen;
    }
}