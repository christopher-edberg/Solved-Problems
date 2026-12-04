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
    
    static int binarySearch(SortedList<int,int> problems, int d){
        int l = 0, r = problems.Count;
        while(l<r){
            int mid = l + (r-l)/2;
            if(problems.Keys[mid] <= d){
                l = mid+1;
            } else{
                r = mid;
            }
        }
        return l;
    }
    
    
    public static void Main(string[] args){
        //string[] s= Console.ReadLine().Split();
        var stream = Console.OpenStandardInput();
        var ms = new MemoryStream();
        stream.CopyTo(ms);
        input = ms.ToArray();
        int n = parser();//int.Parse(s[0]);
        int q = parser();//int.Parse(s[1]);
        
        SortedList<int,int> problems = new SortedList<int,int>();
        
        //string[] diff = Console.ReadLine().Split();
        
        for(int i = 0; i<n; i++){
            int d = parser();//int.Parse(diff[i]); //Reads in the problem difficulty.
            problems[d] = problems.GetValueOrDefault(d, 0) + 1; //If it doesnt exisst, set to 1 otherwise set 0 and increase;
        }
        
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
                
                //if(ind == -1 || ind+1 >= problems.Count){
                //    Console.WriteLine(-1);
                //    continue;
                //}
                int ind = binarySearch(problems, boundary); 
                
                for(int j = ind; j<problems.Count; j++){
                    if(problems.Values[j] > 0 ){ //If our selected difficulty has remaining problems. if they are all removed, we try the next one.
                        ans = problems.Keys[j];
                        //Console.WriteLine(ans); //Write answer to the query.
                        problems[ans]--; //Apparantly you cant modify values accessed by index instead of key.
                        break;
                    }
                }
            }
            else{
                int ind = binarySearch(problems, boundary)-1;
                
                for(int j = ind; j >=0; j--){
                    if(problems.Values[j] > 0 ){ //If our selected difficulty has remaining problems. if they are all removed, we try the next one.
                        ans = problems.Keys[j];
                        //Console.WriteLine(ans); //Write answer to the query.
                        problems[ans]--; //Apparantly you cant modify values accessed by index instead of key.
                        break;
                    }
                }
            }
            Console.WriteLine(ans);
        }
    }
}