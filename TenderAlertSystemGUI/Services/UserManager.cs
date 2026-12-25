// Services/UserManager.cs
//
// Manages registered users and their subscriptions.
// Users are stored in a plain dictionary for quick ID-based lookup.
// Each user's subscriptions are stored in a custom linked list.

using System;
using TenderAlertSystem.DataStructures;
using TenderAlertSystem.Models;

namespace TenderAlertSystem.Services
{
    public class UserManager
    {
        // We use a plain Dictionary here because the DSA requirement for
        // linked lists is fulfilled by User.Subscriptions.
        // Using another hash table here would add complexity without benefit.
        private System.Collections.Generic.Dictionary<string, User> users;

        public UserManager()
        {
            users = new System.Collections.Generic.Dictionary<string, User>(
                System.StringComparer.OrdinalIgnoreCase);
        }

        // --- RegisterUser ---
        public bool RegisterUser(User user)
        {
            if (users.ContainsKey(user.UserID))
            {
                Console.WriteLine($"  Error: User ID '{user.UserID}' already exists.");
                return false;
            }
            users[user.UserID] = user;
            Console.WriteLine($"  User '{user.Name}' registered successfully.");
            return true;
        }

        // --- GetUser ---
        public User? GetUser(string userID)
        {
            users.TryGetValue(userID, out User? user);
            return user;
        }

        // --- GetAllUsers ---
        public User[] GetAllUsers()
        {
            var list = new System.Collections.Generic.List<User>(users.Values);
            return list.ToArray();
        }

        // --- Subscribe ---
        public bool Subscribe(string userID, string category)
        {
            User? user = GetUser(userID);
            if (user == null)
            {
                Console.WriteLine($"  Error: User '{userID}' not found.");
                return false;
            }
            if (user.IsSubscribedTo(category))
            {
                Console.WriteLine($"  You are already subscribed to '{category}'.");
                return false;
            }
            user.Subscribe(category);
            Console.WriteLine($"  Subscribed to '{category}' successfully.");
            return true;
        }

        // --- Unsubscribe ---
        public bool Unsubscribe(string userID, string category)
        {
            User? user = GetUser(userID);
            if (user == null) return false;
            user.Unsubscribe(category);
            Console.WriteLine($"  Unsubscribed from '{category}'.");
            return true;
        }

        // --- GetUsersSubscribedTo ---
        // Returns every user who has subscribed to the given category.
        // Used by AlertManager when a new tender is added.
        public System.Collections.Generic.List<User> GetUsersSubscribedTo(string category)
        {
            var result = new System.Collections.Generic.List<User>();
            foreach (var user in users.Values)
            {
                if (user.IsSubscribedTo(category))
                    result.Add(user);
            }
            return result;
        }

        // --- DisplayAllUsers ---
        public void DisplayAllUsers()
        {
            if (users.Count == 0)
            {
                Console.WriteLine("  No users registered.");
                return;
            }
            int i = 1;
            foreach (var user in users.Values)
            {
                Console.WriteLine($"\n  [{i}] {user.UserID} — {user.Name} ({user.Email})");
                user.DisplaySubscriptions();
                i++;
            }
        }

        // --- UserExists ---
        public bool UserExists(string userID) => users.ContainsKey(userID);

        // --- LoadFromArray ---
        // Rebuilds the users dictionary from a saved array (called at startup).
        public void LoadFromArray(User[] savedUsers)
        {
            users.Clear();
            foreach (var u in savedUsers)
                users[u.UserID] = u;
        }

        public int Count() => users.Count;
    }
}
