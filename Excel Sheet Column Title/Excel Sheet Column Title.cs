public class Solution {
    public string ConvertToTitle(int columnNumber) {
        string res = "";
        while(columnNumber > 0){
            columnNumber--; 
            res = res+(char)((columnNumber%26) + 'A');
            columnNumber = columnNumber/26;
        }
        char[] arr = res.ToString().ToCharArray();
        Array.Reverse(arr);
        return new string(arr);
    }
}