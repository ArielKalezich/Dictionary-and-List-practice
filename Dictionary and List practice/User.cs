using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Dictionary_and_List_practice
{
    public class User
    {
        public string Username { get; set; }
        public List<string> Friends { get; private set; }

        public User(string username)
        {
            this.Username = username;
            Friends = new List<string>();
        }
        public bool AddFriend(string friendName)
        {
            if (!friendName.Contains("@"))
            {
                return false;
            }
            if (Friends.Contains(friendName))
            {
                return false;
            }
            Friends.Add(friendName);
            Console.WriteLine(this.Username + "added" + friendName);
            return true;
        }
        public bool RemoveFriend(string friendName)
        {
            if (!Friends.Contains(friendName))
            {
                return false;
            }
            Friends.Remove(friendName);
            Console.WriteLine(this.Username + "removed" + friendName);
            return true;
        }
        public void PrintFriends()
        {
            Console.WriteLine(this.Username + "'s friends");
            foreach (string friendName in Friends)
            {
                Console.WriteLine(friendName);
            }
        }
        public Dictionary<string, List<string>> GetFriendsOfFriends(Dictionary<string, User> network)
        {
            Dictionary<string, List<string>> FriendsOfFriends = new Dictionary<string, List<string>>();
            foreach (string friendName in this.Friends)
            {
                if (network.TryGetValue(friendName, out var friend))
                {
                    FriendsOfFriends.Add(friendName, friend.Friends);
                }
                else
                {
                    Console.WriteLine("Could not find user for" + friendName);
                }
            }
            return FriendsOfFriends;
        }

    }
}
