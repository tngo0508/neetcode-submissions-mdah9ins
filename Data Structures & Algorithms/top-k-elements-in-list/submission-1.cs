public class Solution {
    public int[] TopKFrequent(int[] nums, int k) {
        var pq = new PriorityQueue<int, int>();
        var map = new Dictionary<int, int>();
        var res = new List<int>();
        for(int i = 0; i < nums.Length; i++) {
            map[nums[i]] = map.GetValueOrDefault(nums[i], 0) + 1;
        }

        foreach(var (x, y) in map) {
            pq.Enqueue(x, y);
            if (pq.Count > k) {
                pq.Dequeue();
            }
        }

        while (pq.Count > 0) {
            res.Add(pq.Dequeue());
        }
       
        return res.ToArray();
    }
}
