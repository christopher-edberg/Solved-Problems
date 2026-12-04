public class Solution
{
    public int FirstMatchingIndex(string s)
    {
        int end = s.Length - 1;
        for (int i = 0; i <= s.Length / 2; i++)
        {
            if (s[i] == s[end]) return i;
            end--;
        }
        return -1;
    }
}
