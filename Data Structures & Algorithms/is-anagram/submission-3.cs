public class Solution {
    public bool IsAnagram(string s, string t) {
        if (s.Length != t.Length)
            return false;

        Dictionary<char, byte> counts = new();

        foreach (var item in s) {
            if (!counts.TryGetValue(item, out byte value))
                counts.Add(item, 1);
            else
                counts[item]++;
        }

        foreach (var i in t) {
            if (!counts.TryGetValue(i, out byte value))
                return false;
            else
                counts[i]--;
        }

        return counts.Values.All(x => x == 0);
    }
}
