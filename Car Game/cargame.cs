using System;
using System.Text;
public class CarGame{
    public static void Main(string[] args){
        string[] s = Console.ReadLine().Split();
        
        int n = int.Parse(s[0]);
        int m = int.Parse(s[1]);
        
        string[] dict = new string[17756]; // Possible kombinations of plates, 26*26*26 = 17756, we can preprocess the words to remember sequence of letters.
        //resemblign how you would recreate an int from a string. number *10 every number we add etc. 123 is 1 then 10 then 100 after we add 2 *10 and 3
        //We get 26*26* ascii value of first letter for first letter index, 26* ascii value of 2nd letter, and ascii value of final letter. we shift these ascii
        // to get 0 indexed by letter-'a' 
        //For example ABC gives 0*676 + 26*1 + 2 which is the index that we have saved the word to, same word can be saved to multiple indexes for each letter sequence.
        
        for(int eachWord = 0; eachWord<n; eachWord++){ //cant do foreach since we havent saved the words yet but we know the number of words.
            string curr = Console.ReadLine(); //current word to process.
            bool[] seen = new bool[26]; //Original solution too slow, we now optimize by marking off letters we have seen. we dont need to check the letter again
            // aab for example we dont need to check position one for both a'S
            for(int i = 0; i<curr.Length; i++){//First Letter
                if(seen[curr[i]-'a']) continue; //Following 3 Lines is to avoid repeat check of letter to reduce time complexity.
                seen[curr[i]-'a'] = true;
                bool[] seen2 = new bool[26];
                
                for(int j = i+1; j<curr.Length; j++){ //Second letter
                    if(seen2[curr[j]-'a']) continue;//Following 3 Lines is to avoid repeat check of letter to reduce time complexity.
                    seen2[curr[j]-'a'] = true;
                    bool[] seen3 = new bool[26];
                    
                    for(int k = j+1; k<curr.Length; k++){//Third letter
                        if(seen3[curr[k]-'a']) continue;//Passed without this check but adding for symmetry and consistency.
                        seen3[curr[k]-'a'] = true;
                        int index = (curr[i]-'a')*26*26 + (curr[j]-'a')*26 + curr[k]-'a'; //26*26 shift, 26 shift and 0 shift
                        if(dict[index] == null) dict[index] = curr; //We dont want to update our word if we already have an earlier word that fits.
                    }
                }
            }
        }
        StringBuilder sb = new StringBuilder(); //Improve IO by buffering output
        for(int i = 0; i<m; i++){
            string plate = Console.ReadLine();
            string result = dict[(plate[0]-65)*26*26+(plate[1]-65)*26 + (plate[2]-65)]; //-65 is to shift from uppercase to lowercase
            if(result == null) sb.AppendLine("No Valid Word"); //We dont have a matching word
            else sb.AppendLine(result); //Adding result to output buffer.
        }
        Console.Write(sb);
        
        
    }
}