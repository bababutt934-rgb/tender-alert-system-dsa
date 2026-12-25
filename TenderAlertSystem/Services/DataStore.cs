// Services/DataStore.cs
//
// Handles reading and writing JSON files for persistence.
// We serialize plain model objects (Tender, User, Notification),
// NOT the internal nodes of data structures.
//
// Files:
//   Data/Tenders.json       — array of Tender objects
//   Data/Users.json         — array of UserDTO objects (ID, name, email, subscriptions)
//   Data/Notifications.json — array of Notification objects

using System;
using System.Text.Json;
using TenderAlertSystem.Models;

namespace TenderAlertSystem.Services
{
    // A DTO (Data Transfer Object) for User so we can serialize subscriptions
    // as a plain string array without needing to serialize linked list nodes.
    public class UserDTO
    {
        public string   UserID        { get; set; } = "";
        public string   Name          { get; set; } = "";
        public string   Email         { get; set; } = "";
        public string[] Subscriptions { get; set; } = System.Array.Empty<string>();
    }

    public class DataStore
    {
        private static readonly string DataFolder         = "Data";
        private static readonly string TendersFile        = System.IO.Path.Combine(DataFolder, "Tenders.json");
        private static readonly string UsersFile          = System.IO.Path.Combine(DataFolder, "Users.json");
        private static readonly string NotificationsFile  = System.IO.Path.Combine(DataFolder, "Notifications.json");

        // Pretty-print JSON so the files are readable by students
        private static readonly JsonSerializerOptions Options = new JsonSerializerOptions
        {
            WriteIndented = true,
            PropertyNameCaseInsensitive = true
        };

        // ---- Ensure the Data folder exists ----
        public static void EnsureDataFolder()
        {
            if (!System.IO.Directory.Exists(DataFolder))
                System.IO.Directory.CreateDirectory(DataFolder);
        }

        // ---- TENDERS ----

        public static Tender[] LoadTenders()
        {
            if (!System.IO.File.Exists(TendersFile))
                return System.Array.Empty<Tender>();
            try
            {
                string json = System.IO.File.ReadAllText(TendersFile);
                if (string.IsNullOrWhiteSpace(json)) return System.Array.Empty<Tender>();
                return JsonSerializer.Deserialize<Tender[]>(json, Options)
                       ?? System.Array.Empty<Tender>();
            }
            catch
            {
                Console.WriteLine("  Warning: Could not read Tenders.json. Starting fresh.");
                return System.Array.Empty<Tender>();
            }
        }

        public static void SaveTenders(Tender[] tenders)
        {
            EnsureDataFolder();
            string json = JsonSerializer.Serialize(tenders, Options);
            System.IO.File.WriteAllText(TendersFile, json);
        }

        // ---- USERS ----

        public static User[] LoadUsers()
        {
            if (!System.IO.File.Exists(UsersFile))
                return System.Array.Empty<User>();
            try
            {
                string json = System.IO.File.ReadAllText(UsersFile);
                if (string.IsNullOrWhiteSpace(json)) return System.Array.Empty<User>();

                UserDTO[]? dtos = JsonSerializer.Deserialize<UserDTO[]>(json, Options);
                if (dtos == null) return System.Array.Empty<User>();

                // Convert DTOs back into User objects with linked list subscriptions
                User[] users = new User[dtos.Length];
                for (int i = 0; i < dtos.Length; i++)
                {
                    users[i] = new User(dtos[i].UserID, dtos[i].Name, dtos[i].Email);
                    users[i].LoadSubscriptionsFromArray(dtos[i].Subscriptions);
                }
                return users;
            }
            catch
            {
                Console.WriteLine("  Warning: Could not read Users.json. Starting fresh.");
                return System.Array.Empty<User>();
            }
        }

        public static void SaveUsers(User[] users)
        {
            EnsureDataFolder();

            // Convert users to DTOs so we serialize plain arrays, not linked list nodes
            UserDTO[] dtos = new UserDTO[users.Length];
            for (int i = 0; i < users.Length; i++)
            {
                dtos[i] = new UserDTO
                {
                    UserID        = users[i].UserID,
                    Name          = users[i].Name,
                    Email         = users[i].Email,
                    Subscriptions = users[i].GetSubscriptionsArray()
                };
            }

            string json = JsonSerializer.Serialize(dtos, Options);
            System.IO.File.WriteAllText(UsersFile, json);
        }

        // ---- NOTIFICATIONS ----

        public static Notification[] LoadNotifications()
        {
            if (!System.IO.File.Exists(NotificationsFile))
                return System.Array.Empty<Notification>();
            try
            {
                string json = System.IO.File.ReadAllText(NotificationsFile);
                if (string.IsNullOrWhiteSpace(json)) return System.Array.Empty<Notification>();
                return JsonSerializer.Deserialize<Notification[]>(json, Options)
                       ?? System.Array.Empty<Notification>();
            }
            catch
            {
                Console.WriteLine("  Warning: Could not read Notifications.json. Starting fresh.");
                return System.Array.Empty<Notification>();
            }
        }

        public static void SaveNotifications(Notification[] notifications)
        {
            EnsureDataFolder();
            string json = JsonSerializer.Serialize(notifications, Options);
            System.IO.File.WriteAllText(NotificationsFile, json);
        }
    }
}
