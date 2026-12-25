// Models/Tender.cs
using System;
// Represents a single government tender record.
// This is the core data object used by every data structure in the project.

namespace TenderAlertSystem.Models
{
    public class Tender
    {
        // Unique identifier for each tender, e.g. "TND001"
        public string TenderID { get; set; }

        // Short name describing what is being procured
        public string Title { get; set; }

        // Government department issuing the tender
        public string Department { get; set; }

        // Broad category: IT, Construction, Medical Equipment, etc.
        public string Category { get; set; }

        // City where the work or delivery is required
        public string Location { get; set; }

        // Approximate contract value in PKR
        public decimal EstimatedBudget { get; set; }

        // Date the tender was published
        public DateTime PublicationDate { get; set; }

        // Final date to submit bids. Used by AVL Tree and Min Heap.
        public DateTime ClosingDate { get; set; }

        // Longer description of the tender requirements
        public string Description { get; set; }

        // Default constructor required by System.Text.Json deserialization
        public Tender()
        {
            TenderID        = string.Empty;
            Title           = string.Empty;
            Department      = string.Empty;
            Category        = string.Empty;
            Location        = string.Empty;
            Description     = string.Empty;
            PublicationDate = DateTime.Today;
            ClosingDate     = DateTime.Today.AddDays(30);
        }

        // Main constructor used when creating a tender programmatically
        public Tender(string id, string title, string department,
                      string category, string location, decimal budget,
                      DateTime pubDate, DateTime closeDate, string description)
        {
            // Basic validation so we never store obviously wrong data
            if (string.IsNullOrWhiteSpace(id))
                throw new ArgumentException("Tender ID cannot be empty.");

            if (string.IsNullOrWhiteSpace(title))
                throw new ArgumentException("Title cannot be empty.");

            if (budget < 0)
                throw new ArgumentException("Budget cannot be negative.");

            if (closeDate < pubDate)
                throw new ArgumentException("Closing date cannot be earlier than publication date.");

            TenderID        = id.Trim().ToUpper();
            Title           = title.Trim();
            Department      = department.Trim();
            Category        = category.Trim();
            Location        = location.Trim();
            EstimatedBudget = budget;
            PublicationDate = pubDate;
            ClosingDate     = closeDate;
            Description     = description.Trim();
        }

        // Prints a formatted summary of this tender to the console
        public void Display()
        {
            Console.WriteLine("-------------------------------------");
            Console.WriteLine($"  Tender ID   : {TenderID}");
            Console.WriteLine($"  Title       : {Title}");
            Console.WriteLine($"  Department  : {Department}");
            Console.WriteLine($"  Category    : {Category}");
            Console.WriteLine($"  Location    : {Location}");
            Console.WriteLine($"  Budget (PKR): {EstimatedBudget:N0}");
            Console.WriteLine($"  Published   : {PublicationDate:dd MMM yyyy}");
            Console.WriteLine($"  Closing     : {ClosingDate:dd MMM yyyy}");
            Console.WriteLine($"  Description : {Description}");
            Console.WriteLine("-------------------------------------");
        }
    }
}
