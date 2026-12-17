
public class Solution {
    public bool IsAnagram(string s, string t) {
        var map = new Dictionary<char,int>();
        for(int i = 0; i< 26; ++i){
            map.Add(Convert.ToChar(i+97), 0);
        }
        foreach(char c in s){
            map[c]+=1;
        }
        foreach(char c2 in t){
            map[c2]-=1;
        }
        foreach(var (key,value) in map){
            if (map[key]!=0){
                return false;
            }
        }
        return true;
    }
}
