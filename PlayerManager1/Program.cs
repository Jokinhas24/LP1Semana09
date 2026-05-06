using System;
using System.Collections;
using System.Security.Cryptography.X509Certificates;

namespace PlayerManager1
{
    public class Program
    {
        private static void Main(string[] args)
        {
            Console.WriteLine("Hello LP!");

            private List<Player> AllPlayers;
            public IEnumerable<Player> GetPlayersWithScoreGreaterThan(float minScore)
            {
                List<Player> betterPlayers = new();
                
                foreach (Player p in AllPlayers)
                {
                    if(p.Score > minScore)
                    {
                        betterPlayers.Add(p);
                    }
                }
                return betterPlayers;
            }
            
            //2nd exercise
            private List<Player> AllPlayers;
            public IEnumerable<Player> GetPlayersWithScoreGreaterThan(float minScore)
            {
                foreach (Player p in AllPlayers)
                {
                    if(p.Score > minScore)
                    {
                        yield return p;
                    }
                }
        }
    }
}
