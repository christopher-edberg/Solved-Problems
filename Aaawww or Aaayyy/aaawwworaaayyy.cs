using System;
using System.Collections.Generic;
using System.Linq;
public class Aaawww {
    
    class Team{
        public int rank;
        public int pending;
        public bool target;
        
        public Team(int r, int p, bool t){
            rank = r;
            pending = p;
            target = t;
        }
    }
    
    
    public static void Main(string[] args){
        
        string[] s = Console.ReadLine().Split();
        int n = int.Parse(s[0]); //number of teams
        int m = int.Parse(s[1]); //num problems
        int r = int.Parse(s[2]); // original rank of favorite team
        int rank = 1;
        int lower = r-1; //original amount of teams beneath our favorite.
        //var teams = new PriorityQueue<Team, int>();
        List<Team> teams = new List<Team>();
        int totalTurns = 0;
        for(int i = 0; i<n; i++){
            string submissions = Console.ReadLine();
            int count = submissions.Count(c => c == 'P');
            teams.Add(new Team(rank, count, rank == r)); 
            totalTurns += count;
            rank++;
        }
        
        for(int turn = 0; turn<totalTurns; turn++){
            string[] reaction = Console.ReadLine().Split();
            int count = reaction[1].Count(c => c == 'y')-3; //-3 since its 3 and then an extra for each team passed. 
            int idx = teams.FindLastIndex(t=>t.pending > 0); // Finds last index of occurance i.e. who has submissions left.  
            Team team = teams[idx]; //team who is last and has ungraded submissions.

            if(count> 0){
                team.pending--;
                teams.RemoveAt(idx); //Removes team so we can move it to the new ranking.
                int newidx = Math.Max(0, idx-count);
                team.rank = newidx+1;
                teams.Insert(newidx,team); //insert att new ranking.
            } else {
                team.pending--;
            }
            if(team.target && team.pending == 0 && team.rank == n){
                Console.WriteLine(n);
                return;
            }
            
        }
        
        
        Console.WriteLine(teams.FindIndex(t=> t.target ==true)+1);
        
        
        
    }
}