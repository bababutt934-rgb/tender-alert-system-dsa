// Services/AlertManager.cs
//
// Checks whether a newly added tender matches any user's subscriptions
// and generates notifications for matching users.
//
// Called automatically every time AddTender succeeds in TenderManager.

using System;
using TenderAlertSystem.Models;

namespace TenderAlertSystem.Services
{
    public class AlertManager
    {
        private UserManager         userManager;
        private NotificationManager notificationManager;

        public AlertManager(UserManager userManager, NotificationManager notificationManager)
        {
            this.userManager         = userManager;
            this.notificationManager = notificationManager;
        }

        // --- CheckAndNotify ---
        // For a newly added tender, finds all users subscribed to its category
        // and creates a notification for each one.
        public void CheckAndNotify(Tender tender)
        {
            System.Collections.Generic.List<User> subscribers =
                userManager.GetUsersSubscribedTo(tender.Category);

            if (subscribers.Count == 0) return; // No subscribers for this category

            Console.WriteLine($"\n  Generating notifications for {subscribers.Count} subscriber(s)...");

            foreach (User user in subscribers)
            {
                Notification notification = new Notification(
                    user.UserID,
                    user.Name,
                    tender.TenderID,
                    tender.Title,
                    tender.Category,
                    tender.ClosingDate
                );

                notificationManager.AddNotification(notification, user.UserID);

                // Print the notification banner immediately so the admin
                // can see that alerts were triggered.
                notification.Display();
            }
        }
    }
}
