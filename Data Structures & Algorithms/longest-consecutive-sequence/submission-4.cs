public class Solution {
    public int LongestConsecutive(int[] nums) {
        if (nums.Length == 0)
            return 0;
        HashSet<int> setNum = new(nums);
        int result = 0;
        int max = nums.Max();
        for (int i = 0; i < nums.Length; i++) {
            int count = 0;
            int curr = nums[i];
            if (setNum.Contains(curr - 1))
                continue; // not the start of a run
            while (curr <= max && setNum.Contains(curr)) {
                curr += 1;
                count += 1;
            }
            result = Math.Max(count, result);
        }

        return result;
    }
}
