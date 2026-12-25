// Services/SearchManager.cs
//
// Provides all search operations, each powered by the appropriate data structure.
//
//  Search by ID       -> Hash Table  O(1) avg
//  Search by prefix   -> Trie        O(prefix + results)
//  Search by date     -> AVL Tree    O(log n)
//  Search by category -> Linear scan through linked list O(n)
//  Search by dept     -> Linear scan through linked list O(n)
//  Search by location -> Linear scan through linked list O(n)

using System;
using TenderAlertSystem.DataStructures;
using TenderAlertSystem.Models;

namespace TenderAlertSystem.Services
{
    public class SearchManager
    {
        private TenderManager tenderManager;

        public SearchManager(TenderManager tenderManager)
        {
            this.tenderManager = tenderManager;
        }

        // --- SearchByID ---
        // Uses the hash table for O(1) average lookup.
        public void SearchByID(string tenderID)
        {
            Console.WriteLine($"\n  Searching for Tender ID: {tenderID} ...");
            Tender? result = tenderManager.HashTable.Search(tenderID);

            if (result == null)
                Console.WriteLine("  No tender found with that ID.");
            else
                result.Display();
        }

        // --- SearchByTitlePrefix ---
        // Uses the Trie to find all tenders whose title starts with the given prefix.
        public void SearchByTitlePrefix(string prefix)
        {
            Console.WriteLine($"\n  Prefix search: '{prefix}' ...\n");

            System.Collections.Generic.List<string> ids =
                tenderManager.TitleTrie.PrefixSearch(prefix);

            if (ids.Count == 0)
            {
                Console.WriteLine("  No titles found matching that prefix.");
                return;
            }

            Console.WriteLine($"  Found {ids.Count} match(es):\n");
            int rank = 1;
            foreach (string id in ids)
            {
                Tender? t = tenderManager.HashTable.Search(id);
                if (t != null)
                {
                    Console.WriteLine($"  [{rank}]");
                    t.Display();
                    rank++;
                }
            }
        }

        // --- SearchByClosingDate ---
        // Uses the AVL tree for efficient date-based search.
        public void SearchByClosingDate(DateTime date)
        {
            Console.WriteLine($"\n  Searching for tenders closing on {date:dd MMM yyyy} ...\n");

            System.Collections.Generic.List<Tender> results =
                tenderManager.DateTree.SearchByDate(date);

            if (results.Count == 0)
            {
                Console.WriteLine("  No tenders found with that closing date.");
                return;
            }

            Console.WriteLine($"  Found {results.Count} tender(s):\n");
            int rank = 1;
            foreach (Tender t in results)
            {
                Console.WriteLine($"  [{rank}]");
                t.Display();
                rank++;
            }
        }

        // --- SearchByCategory ---
        // Linear scan through the linked list.
        // O(n) is acceptable here since categories are not an index key.
        public void SearchByCategory(string category)
        {
            Console.WriteLine($"\n  Searching for category: '{category}' ...\n");

            int found  = 0;
            var current = tenderManager.TenderList.Head;
            while (current != null)
            {
                if (current.Data.Category.Equals(category, System.StringComparison.OrdinalIgnoreCase))
                {
                    found++;
                    Console.WriteLine($"  [{found}]");
                    current.Data.Display();
                }
                current = current.Next;
            }

            if (found == 0)
                Console.WriteLine("  No tenders found in that category.");
            else
                Console.WriteLine($"\n  Total: {found} tender(s) found.");
        }

        // --- SearchByDepartment ---
        public void SearchByDepartment(string department)
        {
            Console.WriteLine($"\n  Searching for department: '{department}' ...\n");

            int found  = 0;
            var current = tenderManager.TenderList.Head;
            while (current != null)
            {
                if (current.Data.Department.Equals(department, System.StringComparison.OrdinalIgnoreCase))
                {
                    found++;
                    Console.WriteLine($"  [{found}]");
                    current.Data.Display();
                }
                current = current.Next;
            }

            if (found == 0)
                Console.WriteLine("  No tenders found for that department.");
            else
                Console.WriteLine($"\n  Total: {found} tender(s) found.");
        }

        // --- SearchByLocation ---
        public void SearchByLocation(string location)
        {
            Console.WriteLine($"\n  Searching for location: '{location}' ...\n");

            int found  = 0;
            var current = tenderManager.TenderList.Head;
            while (current != null)
            {
                if (current.Data.Location.Equals(location, System.StringComparison.OrdinalIgnoreCase))
                {
                    found++;
                    Console.WriteLine($"  [{found}]");
                    current.Data.Display();
                }
                current = current.Next;
            }

            if (found == 0)
                Console.WriteLine("  No tenders found in that location.");
            else
                Console.WriteLine($"\n  Total: {found} tender(s) found.");
        }

        // --- ListCategories ---
        // Collects and prints all unique categories present in the tender list.
        public void ListUniqueCategories()
        {
            var seen = new System.Collections.Generic.HashSet<string>(
                System.StringComparer.OrdinalIgnoreCase);

            var current = tenderManager.TenderList.Head;
            while (current != null)
            {
                seen.Add(current.Data.Category);
                current = current.Next;
            }

            if (seen.Count == 0)
            {
                Console.WriteLine("  No categories found.");
                return;
            }

            Console.WriteLine("  Available categories:");
            int i = 1;
            foreach (string cat in seen)
            {
                Console.WriteLine($"    {i}. {cat}");
                i++;
            }
        }

        // --- ListDepartments ---
        public void ListUniqueDepartments()
        {
            var seen = new System.Collections.Generic.HashSet<string>(
                System.StringComparer.OrdinalIgnoreCase);

            var current = tenderManager.TenderList.Head;
            while (current != null)
            {
                seen.Add(current.Data.Department);
                current = current.Next;
            }

            Console.WriteLine("  Available departments:");
            int i = 1;
            foreach (string dept in seen)
            {
                Console.WriteLine($"    {i}. {dept}");
                i++;
            }
        }

        // --- ListLocations ---
        public void ListUniqueLocations()
        {
            var seen = new System.Collections.Generic.HashSet<string>(
                System.StringComparer.OrdinalIgnoreCase);

            var current = tenderManager.TenderList.Head;
            while (current != null)
            {
                seen.Add(current.Data.Location);
                current = current.Next;
            }

            Console.WriteLine("  Available locations:");
            int i = 1;
            foreach (string loc in seen)
            {
                Console.WriteLine($"    {i}. {loc}");
                i++;
            }
        }
    }
}
