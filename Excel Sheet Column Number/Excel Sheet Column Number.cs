public class Solution {
    public int TitleToNumber(string columnTitle) {
        int res = 0;
        for(int i = 0; i<columnTitle.Length; i++)
            res = res*26 +(columnTitle[i]-'A'+1); //every new letter means another 26 in value
        return res;
    }
}