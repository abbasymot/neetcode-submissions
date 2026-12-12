public class Solution {
    public bool IsAnagram(string s, string t) {
        if (s.Length != t.Length)
            return false;

        Dictionary<char, int> counts = new();

        foreach (var item in s) {
            if (!counts.TryGetValue(item, out int c))
                counts.Add(item, 1);
            else
                counts[item]++;
        }

        foreach (var item in t) {
            if (!counts.TryGetValue(item, out int c))
                return false;

            counts[item]--;
        }

        return counts.Values.All(x => x == 0);
    }
}
