public class Solution {
    public int MajorityElement(int[] nums) {
        int n = nums.Length;
        Dictionary<int,int> d = new Dictionary<int,int>();
        int n2 = n/2;
        for(int i = 0; i<n; i++){
            int curr = nums[i];
            d[curr] =d.GetValueOrDefault(curr, 0) + 1;
           if(d[curr] > n2) return curr;
        }
        return 1;
    }
}