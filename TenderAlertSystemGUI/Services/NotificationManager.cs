// Services/NotificationManager.cs
//
// Manages notifications using two separate stores:
//
//   1. PendingQueue — a custom circular queue holding notifications
//      that have not been shown to the user yet (global).
//
//   2. UserHistory  — a dictionary mapping UserID -> list of all
//      notifications ever generated for that user.
//      Used for "View My Notifications" in the User Panel.

using System;
using TenderAlertSystem.DataStructures;
using TenderAlertSystem.Models;

namespace TenderAlertSystem.Services
{
    public class NotificationManager
    {
        // The circular queue holds all unread pending notifications.
        public CustomQueue PendingQueue { get; private set; }

        // Per-user notification history (read + unread)
        private System.Collections.Generic.Dictionary<string, System.Collections.Generic.List<Notification>>
            userHistory;

        public NotificationManager()
        {
            PendingQueue = new CustomQueue(200);
            userHistory  = new System.Collections.Generic.Dictionary<string, System.Collections.Generic.List<Notification>>(
                System.StringComparer.OrdinalIgnoreCase);
        }

        // --- AddNotification ---
        // Adds to both the queue and the user's personal history.
        public void AddNotification(Notification notification, string userID)
        {
            PendingQueue.Enqueue(notification);

            if (!userHistory.ContainsKey(userID))
                userHistory[userID] = new System.Collections.Generic.List<Notification>();

            userHistory[userID].Add(notification);
        }

        // --- ViewPendingNotifications ---
        // Shows all notifications in the queue without removing them.
        public void ViewPendingNotifications()
        {
            Console.WriteLine("\n  === PENDING NOTIFICATIONS ===\n");
            PendingQueue.Display();
        }

        // --- ProcessNextNotification ---
        // Dequeues and displays the oldest pending notification.
        public void ProcessNextNotification()
        {
            Notification? n = PendingQueue.Dequeue();
            if (n != null)
            {
                n.IsRead = true;
                n.Display();
            }
        }

        // --- ViewUserNotifications ---
        // Shows all notifications (pending + read) for a specific user.
        public void ViewUserNotifications(string userID, string userName)
        {
            if (!userHistory.ContainsKey(userID) || userHistory[userID].Count == 0)
            {
                Console.WriteLine($"\n  No notifications for {userName}.");
                return;
            }

            var list = userHistory[userID];
            Console.WriteLine($"\n  === Notifications for {userName} ({list.Count} total) ===\n");
            int i = 1;
            foreach (var n in list)
            {
                Console.WriteLine($"  [{i}] {(n.IsRead ? "[READ]" : "[UNREAD]")}");
                n.Display();
                n.IsRead = true; // Mark as read after displaying
                i++;
            }
        }

        // --- GetUnreadCount ---
        public int GetUnreadCount(string userID)
        {
            if (!userHistory.ContainsKey(userID)) return 0;
            int count = 0;
            foreach (var n in userHistory[userID])
                if (!n.IsRead) count++;
            return count;
        }

        // --- GetAllNotifications ---
        // Returns every notification across all users (for JSON persistence).
        public Notification[] GetAllNotifications()
        {
            var all = new System.Collections.Generic.List<Notification>();
            foreach (var list in userHistory.Values)
                all.AddRange(list);
            return all.ToArray();
        }

        // --- LoadFromArray ---
        // Restores notification history and pending queue from saved JSON data.
        public void LoadFromArray(Notification[] notifications)
        {
            userHistory  = new System.Collections.Generic.Dictionary<string,
                System.Collections.Generic.List<Notification>>(
                System.StringComparer.OrdinalIgnoreCase);

            PendingQueue = new CustomQueue(200);

            foreach (var n in notifications)
            {
                // Rebuild user history
                if (!userHistory.ContainsKey(n.UserID))
                    userHistory[n.UserID] = new System.Collections.Generic.List<Notification>();
                userHistory[n.UserID].Add(n);

                // Restore to queue only if it was unread (still pending)
                if (!n.IsRead)
                    PendingQueue.Enqueue(n);
            }
        }
    }
}
