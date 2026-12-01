public class Solution {
    public List<List<string>> GroupAnagrams(string[] strs) {
        List<List<string>> result = new();
        Dictionary<string, List<string>> groups = new();
        foreach(string s in strs) {
            var curr = string.Concat(s.Order());
            if (groups.ContainsKey(curr)) {
                groups[curr].Add(s);
            }
            else {
                groups[curr] = [s];
            }
        }
        foreach(KeyValuePair<string, List<string>> kvp in groups) {
            result.Add(kvp.Value);
        }
        return result;
    }
}
