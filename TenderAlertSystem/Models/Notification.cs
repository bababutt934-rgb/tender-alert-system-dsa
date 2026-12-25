// Models/Notification.cs
using System;
// Represents a notification sent to a user when a matching tender is added.
// Notifications are stored in a custom circular queue (pending)
// and in a plain list inside each user's notification history.

namespace TenderAlertSystem.Models
{
    public class Notification
    {
        // Which user this notification belongs to
        public string UserID      { get; set; }
        public string UserName    { get; set; }

        // The tender that triggered this notification
        public string TenderID    { get; set; }
        public string TenderTitle { get; set; }
        public string Category    { get; set; }
        public DateTime ClosingDate { get; set; }

        // When the notification was created
        public DateTime CreatedAt { get; set; }

        // Whether the user has already seen this notification
        public bool IsRead        { get; set; }

        // Default constructor for JSON deserialization
        public Notification()
        {
            UserID      = string.Empty;
            UserName    = string.Empty;
            TenderID    = string.Empty;
            TenderTitle = string.Empty;
            Category    = string.Empty;
            CreatedAt   = DateTime.Now;
            IsRead      = false;
        }

        public Notification(string userId, string userName,
                            string tenderId, string tenderTitle,
                            string category, DateTime closingDate)
        {
            UserID      = userId;
            UserName    = userName;
            TenderID    = tenderId;
            TenderTitle = tenderTitle;
            Category    = category;
            ClosingDate = closingDate;
            CreatedAt   = DateTime.Now;
            IsRead      = false;
        }

        // Prints the notification in the banner format required by the spec
        public void Display()
        {
            Console.WriteLine("\n=====================================");
            Console.WriteLine("           NEW NOTIFICATION          ");
            Console.WriteLine("=====================================");
            Console.WriteLine($"\n  Hello {UserName}!");
            Console.WriteLine("\n  A new tender matches your subscription.\n");
            Console.WriteLine($"  Tender ID   : {TenderID}");
            Console.WriteLine($"  Title       : {TenderTitle}");
            Console.WriteLine($"  Category    : {Category}");
            Console.WriteLine($"  Closing Date: {ClosingDate:dd MMMM yyyy}");
            Console.WriteLine($"  Created At  : {CreatedAt:dd MMM yyyy HH:mm}");
            Console.WriteLine($"  Status      : {(IsRead ? "Read" : "Unread")}");
            Console.WriteLine("=====================================\n");
        }
    }
}
