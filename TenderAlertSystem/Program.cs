// Program.cs
using System;
using System.Globalization;
using TenderAlertSystem.Models;
using TenderAlertSystem.Services;

namespace TenderAlertSystem
{
    class Program
    {
        // ----- Application-wide service instances -----
        static TenderManager       tenderManager       = new TenderManager();
        static UserManager         userManager         = new UserManager();
        static NotificationManager notificationManager = new NotificationManager();
        static AlertManager        alertManager        = new AlertManager(userManager, notificationManager);
        static SearchManager       searchManager       = new SearchManager(tenderManager);

        static void Main(string[] args)
        {
            Console.Title = "Tender Alert System — DSA Project";
            Console.OutputEncoding = System.Text.Encoding.UTF8;

            DataStore.EnsureDataFolder();
            LoadAllData();

            // Show the main menu in a loop until the user chooses Exit
            bool running = true;
            while (running)
            {
                ShowMainMenu();
                string choice = Console.ReadLine()?.Trim() ?? "";
                switch (choice)
                {
                    case "1": ShowAdminPanel();    break;
                    case "2": ShowUserPanel();     break;
                    case "3": BrowseAllTenders();  break;
                    case "4": ShowSearchMenu();    break;
                    case "5": ShowUpcomingDeadlines(); break;
                    case "6": ShowAllNotifications(); break;
                    case "7": running = false;     break;
                    default:  InvalidChoice();     break;
                }
            }

            SaveAllData();
            Console.WriteLine("\n  Data saved. Goodbye!\n");
        }

        // ============================================================
        //  DATA LOAD / SAVE
        // ============================================================

        static void LoadAllData()
        {
            Console.WriteLine("\n  Loading data...");

            Tender[]      savedTenders       = DataStore.LoadTenders();
            User[]        savedUsers         = DataStore.LoadUsers();
            Notification[] savedNotifications = DataStore.LoadNotifications();

            if (savedTenders.Length == 0 && savedUsers.Length == 0)
            {
                // First run: seed with sample data
                Console.WriteLine("  No data found. Loading sample data...\n");
                SeedSampleData();
            }
            else
            {
                tenderManager.LoadFromList(savedTenders);
                userManager.LoadFromArray(savedUsers);
                notificationManager.LoadFromArray(savedNotifications);
                Console.WriteLine($"  Loaded {savedTenders.Length} tender(s), " +
                                  $"{savedUsers.Length} user(s), " +
                                  $"{savedNotifications.Length} notification(s).");
            }
        }

        static void SaveAllData()
        {
            DataStore.SaveTenders(tenderManager.GetAllTenders());
            DataStore.SaveUsers(userManager.GetAllUsers());
            DataStore.SaveNotifications(notificationManager.GetAllNotifications());
        }

        static void SeedSampleData()
        {
            // Load 15 sample tenders
            Tender[] sampleTenders = SampleData.GetSampleTenders();
            foreach (var t in sampleTenders)
                tenderManager.AddTender(t);

            // Load 3 sample users with subscriptions
            var (sampleUsers, subscriptions) = SampleData.GetSampleUsers();
            for (int i = 0; i < sampleUsers.Length; i++)
            {
                userManager.RegisterUser(sampleUsers[i]);
                foreach (string cat in subscriptions[i])
                    userManager.Subscribe(sampleUsers[i].UserID, cat);
            }

            Console.WriteLine($"  Seeded {sampleTenders.Length} tenders and {sampleUsers.Length} users.");
            SaveAllData();
        }

        // ============================================================
        //  MAIN MENU
        // ============================================================

        static void ShowMainMenu()
        {
            Console.WriteLine("\n=====================================");
            Console.WriteLine("       TENDER ALERT SYSTEM           ");
            Console.WriteLine("=====================================");
            Console.WriteLine("  1. Admin Panel");
            Console.WriteLine("  2. User Panel");
            Console.WriteLine("  3. Browse All Tenders");
            Console.WriteLine("  4. Search Tenders");
            Console.WriteLine("  5. Upcoming Tender Deadlines");
            Console.WriteLine("  6. View Notifications");
            Console.WriteLine("  7. Exit");
            Console.Write("\n  Enter choice: ");
        }

        // ============================================================
        //  ADMIN PANEL
        // ============================================================

        static void ShowAdminPanel()
        {
            bool back = false;
            while (!back)
            {
                Console.WriteLine("\n=====================================");
                Console.WriteLine("           ADMIN PANEL               ");
                Console.WriteLine("=====================================");
                Console.WriteLine("  1. Add New Tender");
                Console.WriteLine("  2. Update Tender");
                Console.WriteLine("  3. Delete Tender");
                Console.WriteLine("  4. Display All Tenders");
                Console.WriteLine("  5. Search Tender by ID");
                Console.WriteLine("  6. Display Tenders by Closing Date");
                Console.WriteLine("  7. Return to Main Menu");
                Console.Write("\n  Enter choice: ");

                string choice = Console.ReadLine()?.Trim() ?? "";
                switch (choice)
                {
                    case "1": AdminAddTender();              break;
                    case "2": AdminUpdateTender();           break;
                    case "3": AdminDeleteTender();           break;
                    case "4": tenderManager.DisplayAll();    break;
                    case "5": AdminSearchByID();             break;
                    case "6": tenderManager.DisplayByClosingDate(); break;
                    case "7": back = true;                   break;
                    default:  InvalidChoice();               break;
                }
            }
        }

        static void AdminAddTender()
        {
            Console.WriteLine("\n  === Add New Tender ===\n");

            string id = ReadNonEmpty("  Tender ID (e.g. TND016): ").ToUpper();
            if (tenderManager.GetTenderByID(id) != null)
            {
                Console.WriteLine($"  Error: Tender ID '{id}' already exists.");
                return;
            }

            string title      = ReadNonEmpty("  Title: ");
            string department = ReadNonEmpty("  Department: ");
            string category   = ReadNonEmpty("  Category: ");
            string location   = ReadNonEmpty("  Location: ");
            decimal budget    = ReadDecimal("  Estimated Budget (PKR): ");

            DateTime pubDate  = ReadDate("  Publication Date (dd/MM/yyyy): ");
            DateTime closeDate;
            while (true)
            {
                closeDate = ReadDate("  Closing Date (dd/MM/yyyy): ");
                if (closeDate >= pubDate) break;
                Console.WriteLine("  Closing date cannot be before publication date. Try again.");
            }

            string description = ReadNonEmpty("  Description: ");

            try
            {
                Tender tender = new Tender(id, title, department, category,
                                           location, budget, pubDate, closeDate, description);
                bool added = tenderManager.AddTender(tender);
                if (added)
                {
                    Console.WriteLine($"\n  Tender '{id}' added successfully.");
                    // Check subscriptions and generate notifications
                    alertManager.CheckAndNotify(tender);
                    SaveAllData();
                }
            }
            catch (ArgumentException ex)
            {
                Console.WriteLine($"  Validation error: {ex.Message}");
            }
        }

        static void AdminUpdateTender()
        {
            Console.WriteLine("\n  === Update Tender ===\n");
            string id = ReadNonEmpty("  Enter Tender ID to update: ").ToUpper();

            Tender? existing = tenderManager.GetTenderByID(id);
            if (existing == null)
            {
                Console.WriteLine($"  Tender '{id}' not found.");
                return;
            }

            Console.WriteLine($"\n  Current details for {id}:");
            existing.Display();
            Console.WriteLine("  Enter new details (press Enter to keep current value):\n");

            string title      = ReadOptional($"  Title [{existing.Title}]: ", existing.Title);
            string department = ReadOptional($"  Department [{existing.Department}]: ", existing.Department);
            string category   = ReadOptional($"  Category [{existing.Category}]: ", existing.Category);
            string location   = ReadOptional($"  Location [{existing.Location}]: ", existing.Location);
            decimal budget    = ReadOptionalDecimal($"  Budget [{existing.EstimatedBudget:N0}]: ", existing.EstimatedBudget);

            string pubStr   = $"  Publication Date [{existing.PublicationDate:dd/MM/yyyy}]: ";
            DateTime pubDate = ReadOptionalDate(pubStr, existing.PublicationDate);

            string clStr     = $"  Closing Date [{existing.ClosingDate:dd/MM/yyyy}]: ";
            DateTime closeDate = ReadOptionalDate(clStr, existing.ClosingDate);

            string description = ReadOptional($"  Description [{existing.Description}]: ", existing.Description);

            try
            {
                Tender updated = new Tender(id, title, department, category,
                                            location, budget, pubDate, closeDate, description);
                bool ok = tenderManager.UpdateTender(id, updated);
                if (ok)
                {
                    Console.WriteLine($"\n  Tender '{id}' updated successfully.");
                    SaveAllData();
                }
            }
            catch (ArgumentException ex)
            {
                Console.WriteLine($"  Validation error: {ex.Message}");
            }
        }

        static void AdminDeleteTender()
        {
            Console.WriteLine("\n  === Delete Tender ===\n");
            string id = ReadNonEmpty("  Enter Tender ID to delete: ").ToUpper();
            Console.Write($"  Are you sure you want to delete '{id}'? (yes/no): ");
            string confirm = Console.ReadLine()?.Trim().ToLower() ?? "no";
            if (confirm != "yes" && confirm != "y")
            {
                Console.WriteLine("  Deletion cancelled.");
                return;
            }
            bool deleted = tenderManager.DeleteTender(id);
            if (deleted) SaveAllData();
        }

        static void AdminSearchByID()
        {
            string id = ReadNonEmpty("  Enter Tender ID: ").ToUpper();
            searchManager.SearchByID(id);
        }

        // ============================================================
        //  USER PANEL
        // ============================================================

        static void ShowUserPanel()
        {
            bool back = false;
            while (!back)
            {
                Console.WriteLine("\n=====================================");
                Console.WriteLine("           USER PANEL                ");
                Console.WriteLine("=====================================");
                Console.WriteLine("  1. Register New User");
                Console.WriteLine("  2. View All Tenders");
                Console.WriteLine("  3. Search Tenders");
                Console.WriteLine("  4. Subscribe to Category");
                Console.WriteLine("  5. Unsubscribe from Category");
                Console.WriteLine("  6. View My Subscriptions");
                Console.WriteLine("  7. View My Notifications");
                Console.WriteLine("  8. View All Users");
                Console.WriteLine("  9. Return to Main Menu");
                Console.Write("\n  Enter choice: ");

                string choice = Console.ReadLine()?.Trim() ?? "";
                switch (choice)
                {
                    case "1": UserRegister();            break;
                    case "2": tenderManager.DisplayAll(); break;
                    case "3": ShowSearchMenu();           break;
                    case "4": UserSubscribe();            break;
                    case "5": UserUnsubscribe();          break;
                    case "6": UserViewSubscriptions();    break;
                    case "7": UserViewNotifications();    break;
                    case "8": userManager.DisplayAllUsers(); break;
                    case "9": back = true;                break;
                    default:  InvalidChoice();            break;
                }
            }
        }

        static void UserRegister()
        {
            Console.WriteLine("\n  === Register New User ===\n");
            string id    = ReadNonEmpty("  User ID (e.g. USR004): ");
            string name  = ReadNonEmpty("  Full Name: ");
            string email = ReadNonEmpty("  Email: ");

            try
            {
                User user = new User(id, name, email);
                bool ok = userManager.RegisterUser(user);
                if (ok) SaveAllData();
            }
            catch (ArgumentException ex)
            {
                Console.WriteLine($"  Error: {ex.Message}");
            }
        }

        static void UserSubscribe()
        {
            Console.WriteLine("\n  === Subscribe to Category ===\n");
            searchManager.ListUniqueCategories();
            string userID   = ReadNonEmpty("\n  Your User ID: ");
            string category = ReadNonEmpty("  Category to subscribe: ");
            bool ok = userManager.Subscribe(userID, category);
            if (ok) SaveAllData();
        }

        static void UserUnsubscribe()
        {
            Console.WriteLine("\n  === Unsubscribe from Category ===\n");
            string userID   = ReadNonEmpty("  Your User ID: ");
            string category = ReadNonEmpty("  Category to unsubscribe: ");
            bool ok = userManager.Unsubscribe(userID, category);
            if (ok) SaveAllData();
        }

        static void UserViewSubscriptions()
        {
            string userID = ReadNonEmpty("  Your User ID: ");
            User? user = userManager.GetUser(userID);
            if (user == null) { Console.WriteLine("  User not found."); return; }
            user.DisplaySubscriptions();
        }

        static void UserViewNotifications()
        {
            string userID = ReadNonEmpty("  Your User ID: ");
            User? user = userManager.GetUser(userID);
            if (user == null) { Console.WriteLine("  User not found."); return; }
            notificationManager.ViewUserNotifications(userID, user.Name);
            SaveAllData();
        }

        // ============================================================
        //  BROWSE ALL TENDERS
        // ============================================================

        static void BrowseAllTenders()
        {
            Console.WriteLine("\n  === All Tenders ===");
            tenderManager.DisplayAll();
        }

        // ============================================================
        //  SEARCH MENU
        // ============================================================

        static void ShowSearchMenu()
        {
            bool back = false;
            while (!back)
            {
                Console.WriteLine("\n=====================================");
                Console.WriteLine("           SEARCH TENDERS            ");
                Console.WriteLine("=====================================");
                Console.WriteLine("  1. Search by Tender ID     (Hash Table)");
                Console.WriteLine("  2. Search by Title Prefix  (Trie)");
                Console.WriteLine("  3. Search by Closing Date  (AVL Tree)");
                Console.WriteLine("  4. Search by Category");
                Console.WriteLine("  5. Search by Department");
                Console.WriteLine("  6. Search by Location");
                Console.WriteLine("  7. Return");
                Console.Write("\n  Enter choice: ");

                string choice = Console.ReadLine()?.Trim() ?? "";
                switch (choice)
                {
                    case "1":
                        searchManager.SearchByID(ReadNonEmpty("  Tender ID: ").ToUpper());
                        break;
                    case "2":
                        searchManager.SearchByTitlePrefix(ReadNonEmpty("  Enter title prefix: "));
                        break;
                    case "3":
                        searchManager.SearchByClosingDate(ReadDate("  Closing date (dd/MM/yyyy): "));
                        break;
                    case "4":
                        searchManager.ListUniqueCategories();
                        searchManager.SearchByCategory(ReadNonEmpty("  Category: "));
                        break;
                    case "5":
                        searchManager.ListUniqueDepartments();
                        searchManager.SearchByDepartment(ReadNonEmpty("  Department: "));
                        break;
                    case "6":
                        searchManager.ListUniqueLocations();
                        searchManager.SearchByLocation(ReadNonEmpty("  Location: "));
                        break;
                    case "7":
                        back = true;
                        break;
                    default:
                        InvalidChoice();
                        break;
                }
            }
        }

        // ============================================================
        //  UPCOMING DEADLINES (Min Heap)
        // ============================================================

        static void ShowUpcomingDeadlines()
        {
            Console.WriteLine("\n=====================================");
            Console.WriteLine("       UPCOMING TENDER DEADLINES      ");
            Console.WriteLine("=====================================");
            Console.WriteLine("  (Ordered by nearest closing date — Min Heap)\n");
            tenderManager.DeadlineHeap.DisplayByDeadline();
        }

        // ============================================================
        //  NOTIFICATIONS
        // ============================================================

        static void ShowAllNotifications()
        {
            Console.WriteLine("\n=====================================");
            Console.WriteLine("          NOTIFICATIONS               ");
            Console.WriteLine("=====================================");
            Console.WriteLine("  1. View All Pending Notifications");
            Console.WriteLine("  2. Process Next Notification");
            Console.WriteLine("  3. Return");
            Console.Write("\n  Enter choice: ");

            string choice = Console.ReadLine()?.Trim() ?? "";
            switch (choice)
            {
                case "1":
                    notificationManager.ViewPendingNotifications();
                    break;
                case "2":
                    notificationManager.ProcessNextNotification();
                    SaveAllData();
                    break;
                case "3":
                    break;
                default:
                    InvalidChoice();
                    break;
            }
        }

        // ============================================================
        //  INPUT HELPERS
        // ============================================================

        // Reads a non-empty string; re-prompts if empty
        static string ReadNonEmpty(string prompt)
        {
            while (true)
            {
                Console.Write(prompt);
                string? input = Console.ReadLine()?.Trim();
                if (!string.IsNullOrEmpty(input))
                    return input;
                Console.WriteLine("  Input cannot be empty. Please try again.");
            }
        }

        // Returns defaultValue if the user presses Enter
        static string ReadOptional(string prompt, string defaultValue)
        {
            Console.Write(prompt);
            string? input = Console.ReadLine()?.Trim();
            return string.IsNullOrEmpty(input) ? defaultValue : input;
        }

        // Reads a valid decimal; re-prompts on invalid input
        static decimal ReadDecimal(string prompt)
        {
            while (true)
            {
                Console.Write(prompt);
                string? input = Console.ReadLine()?.Trim();
                if (decimal.TryParse(input, out decimal value) && value >= 0)
                    return value;
                Console.WriteLine("  Please enter a valid non-negative number.");
            }
        }

        static decimal ReadOptionalDecimal(string prompt, decimal defaultValue)
        {
            Console.Write(prompt);
            string? input = Console.ReadLine()?.Trim();
            if (string.IsNullOrEmpty(input)) return defaultValue;
            if (decimal.TryParse(input, out decimal value) && value >= 0) return value;
            Console.WriteLine("  Invalid input. Keeping current value.");
            return defaultValue;
        }

        // Reads a date in dd/MM/yyyy format; re-prompts on invalid input
        static DateTime ReadDate(string prompt)
        {
            while (true)
            {
                Console.Write(prompt);
                string? input = Console.ReadLine()?.Trim();
                if (DateTime.TryParseExact(input, "dd/MM/yyyy",
                    System.Globalization.CultureInfo.InvariantCulture,
                    System.Globalization.DateTimeStyles.None, out DateTime date))
                    return date;
                Console.WriteLine("  Invalid date. Use format dd/MM/yyyy (e.g. 31/12/2026).");
            }
        }

        static DateTime ReadOptionalDate(string prompt, DateTime defaultValue)
        {
            Console.Write(prompt);
            string? input = Console.ReadLine()?.Trim();
            if (string.IsNullOrEmpty(input)) return defaultValue;
            if (DateTime.TryParseExact(input, "dd/MM/yyyy",
                System.Globalization.CultureInfo.InvariantCulture,
                System.Globalization.DateTimeStyles.None, out DateTime date))
                return date;
            Console.WriteLine("  Invalid date. Keeping current value.");
            return defaultValue;
        }

        static void InvalidChoice()
        {
            Console.WriteLine("  Invalid choice. Please enter a number from the menu.");
        }
    }
}
