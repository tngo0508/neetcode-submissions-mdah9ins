public class Solution {
    public int[] ProductExceptSelf(int[] nums) {
        var leftArr = new List<int>();
        leftArr.Add(1);
        int prefixProduct = 1;
        for (int i = 0; i < nums.Length; i++) {
            prefixProduct *= nums[i];
            leftArr.Add(prefixProduct);
        }
        var rightArr = new List<int>();
        rightArr.Add(1);
        prefixProduct = 1;
        for (int i = nums.Length - 1; i >= 0; i--) {
            prefixProduct *= nums[i];
            rightArr.Add(prefixProduct);
        }
        rightArr.Reverse();

        var result = new List<int>();
        for (int i = 0; i < nums.Length; i++) {
            var curr = leftArr[i] * rightArr[i + 1];
            result.Add(curr);
        }
        return result.ToArray();
    }
}
