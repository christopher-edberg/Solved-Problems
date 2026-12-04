public class Solution {
    public int MyAtoi(string s) {
        if(s.Length == 0) return 0;
        long nr = 0;
        char[] charsToTrim = { ' ', '_'};
        s= s.Trim(charsToTrim);
        int sign = 1;
        int start = 0;
        if(s.Length == 0) return 0;
        if(s[0] == '-') {sign = -1; start++;}
        if(s[0] == '+') {sign = 1; start++;}
        for(int i = start; i<s.Length; i++){
            if(s[i] >=48 && s[i]<58){
                nr = nr *10 + s[i]-48;
                if(nr*sign >= Int32.MaxValue) {
                    return Int32.MaxValue;
                } else if(nr*sign<=Int32.MinValue){
                    return Int32.MinValue;
                }
            }
            else break;
        }

        return (int)nr*sign;
    }
}