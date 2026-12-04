public class Solution {
    public int LongestConsecutive(int[] nums) {
        HashSet<int> set = new(nums);
        int result = 0;

        foreach (int num in set) {
            if (set.Contains(num - 1))
                continue; // not the start of a run

            int length = 1;
            while (set.Contains(num + length))
                length++;

            result = Math.Max(result, length);
        }

        return result;
    }
}