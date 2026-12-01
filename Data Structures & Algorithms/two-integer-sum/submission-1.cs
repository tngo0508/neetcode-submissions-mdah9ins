public class Solution {
    public int[] TwoSum(int[] nums, int target) {
        int res = 0;
        Dictionary<int, int> map = new();
        for(int i = 0; i < nums.Length; i++) {
            int comp = target - nums[i];
            if (map.ContainsKey(comp)) {
                return [map[comp], i];
            }
            map[nums[i]] = i;
        }
        return [-1,-1];
    }
}
