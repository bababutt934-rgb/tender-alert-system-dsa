// Models/User.cs
using System;
using TenderAlertSystem.DataStructures;

namespace TenderAlertSystem.Models
{
    public class User
    {
        public string UserID   { get; set; }
        public string Name     { get; set; }
        public string Email    { get; set; }

        // Custom linked list that holds category names the user subscribed to.
        // Example: "IT", "Construction", "Medical Equipment"
        // We use our own linked list here to satisfy the DSA requirement.
        public CustomLinkedList<string> Subscriptions { get; set; }

        // Default constructor for JSON deserialization
        public User()
        {
            UserID        = string.Empty;
            Name          = string.Empty;
            Email         = string.Empty;
            Subscriptions = new CustomLinkedList<string>();
        }

        public User(string userId, string name, string email)
        {
            if (string.IsNullOrWhiteSpace(userId))
                throw new ArgumentException("User ID cannot be empty.");
            if (string.IsNullOrWhiteSpace(name))
                throw new ArgumentException("Name cannot be empty.");

            UserID        = userId.Trim();
            Name          = name.Trim();
            Email         = email.Trim();
            Subscriptions = new CustomLinkedList<string>();
        }

        // Returns true if the user has subscribed to the given category
        public bool IsSubscribedTo(string category)
        {
            // Walk through the subscription linked list to check
            var current = Subscriptions.Head;
            while (current != null)
            {
                if (current.Data.Equals(category, StringComparison.OrdinalIgnoreCase))
                    return true;
                current = current.Next;
            }
            return false;
        }

        // Adds a category subscription if not already present
        public void Subscribe(string category)
        {
            if (!IsSubscribedTo(category))
                Subscriptions.AddAtEnd(category);
        }

        // Removes a category subscription
        public void Unsubscribe(string category)
        {
            Subscriptions.Delete(category);
        }

        // Prints all subscriptions neatly
        public void DisplaySubscriptions()
        {
            Console.WriteLine($"\n  Subscriptions for {Name}:");
            if (Subscriptions.IsEmpty())
            {
                Console.WriteLine("  (none)");
                return;
            }
            var current = Subscriptions.Head;
            int index = 1;
            while (current != null)
            {
                Console.WriteLine($"  {index}. {current.Data}");
                index++;
                current = current.Next;
            }
        }

        // Returns subscriptions as a plain string array for JSON serialization.
        // We cannot serialize the linked list nodes directly.
        public string[] GetSubscriptionsArray()
        {
            var list = new System.Collections.Generic.List<string>();
            var current = Subscriptions.Head;
            while (current != null)
            {
                list.Add(current.Data);
                current = current.Next;
            }
            return list.ToArray();
        }

        // Loads subscriptions from a plain array (used when reading from JSON)
        public void LoadSubscriptionsFromArray(string[] categories)
        {
            Subscriptions = new CustomLinkedList<string>();
            if (categories == null) return;
            foreach (var cat in categories)
                Subscriptions.AddAtEnd(cat);
        }
    }
}
