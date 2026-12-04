using System;
public class FizBuzz {
    public static void Main(string[] args){
        string[] s = Console.ReadLine().Split(' ');
        int x = int.Parse(s[0]);
        int y = int.Parse(s[1]);
        int n = int.Parse(s[2]);
        
        for(int i = 1; i<=n; i++){
            Console.WriteLine(
                i % x == 0 && i % y == 0 ?  "FizzBuzz" :
                    i % x == 0 ? "Fizz" : 
                        i % y == 0 ? "Buzz" : i.ToString()
                
                );
        }
    }
}