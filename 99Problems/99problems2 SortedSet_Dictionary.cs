using System;
using System.Collections.Generic;
using System.Text;
using System.IO;
public class problems {
    static byte[] input; // bytearray for the input to prevent reading line by line
    static int index = 0; //index to increase our position in our bytearray after retreiving a value. 
    
    static int parser(){
        while(index<input.Length && input[index]< 48)
            index++;
        
        int nr = 0; //Our number to create from bytestream.
        while(index <input.Length && input[index]> 47 && input[index]<58){
            nr = nr * 10 + input[index]-48; // *10 to shift for 2nd number,3rd etc, -48 to move from ascii value to real value.
            index++;
        }  
        return nr;
    }
    
    
    
    public static void Main(string[] args){
        //string[] s= Console.ReadLine().Split();
        var stream = Console.OpenStandardInput();
        var ms = new MemoryStream();
        stream.CopyTo(ms);
        input = ms.ToArray();
        int n = parser();//int.Parse(s[0]);
        int q = parser();//int.Parse(s[1]);
        
        //SortedList<int,int> problems = new SortedList<int,int>();
        Dictionary<int,int> problems = new Dictionary<int,int>();
        SortedSet<int> keysRemaining = new SortedSet<int>();
        //string[] diff = Console.ReadLine().Split();
        
        for(int i = 0; i<n; i++){
            int d = parser();//int.Parse(diff[i]); //Reads in the problem difficulty.
            problems[d] = problems.GetValueOrDefault(d, 0) + 1; //If it doesnt exisst, set to 1 otherwise set 0 and increase;
            keysRemaining.Add(d);
        }
        StringBuilder output = new StringBuilder();
        for(int i = 0; i<q; i++){ //handle all queries i.e. deletions
            //string[] query = Console.ReadLine().Split();
            int t = parser();//int.Parse(query[0]);
            int boundary = parser();//int.Parse(query[1]);
            //Commented out since we need to use binary search for if the key doesnt exist anyway.
            //int ind = problems.IndexOfKey(boundary);//Since we are allowed to access ssortedlist by index and by key, we can find our current index fast by searching its key
            //index and then incrementing it to find the next key larger or decrement to find lower.
            //Select t = 1 or t=2
            int ans = -1;
            if(t == 1){
                
                //int ind = binarySearch(problems, boundary); 
                int view = keysRemaining.GetViewBetween(boundary+1, int.MaxValue).Min;
                if(view != 0) ans = view;
            }
            else{
                int view = keysRemaining.GetViewBetween(0, boundary).Max;
                if(view != 0) ans = view;
                
            }
            if(ans != -1){
                problems[ans]--;
                if(problems[ans] == 0) keysRemaining.Remove(ans);
            }
            output.AppendLine(ans.ToString());
        }
        Console.Write(output);
    }
}