public class Solution {
    public bool hasDuplicate(int[] nums) {
        var map = new Dictionary<int,int>();
        foreach(var num in nums){
            try{
                map.Add(num, num);
            }
            catch(Exception e){
                return true;
            }
        }
        return false;
    }
}