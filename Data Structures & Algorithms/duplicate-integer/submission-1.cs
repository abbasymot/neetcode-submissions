public class Solution {
    public bool hasDuplicate(int[] nums) {
        // Dictionary<int, int> dict = new();

        // for (int i = 0; i < nums.Length; i++) {
        //     var dup = 0;
        //     if (dict.TryGetValue(nums[i], out dup)) {
        //         return true;
        //     }
        //     dict.Add(nums[i], 1);
        // }

        // return false;

        for (int i = 0; i < nums.Length; i++) {
            for (int j = i + 1; j < nums.Length; j++) {
                if (nums[i] == nums[j])
                    return true;
            }
        }

        return false;
    }
}