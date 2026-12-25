// Services/TenderManager.cs
//
// Central coordinator for all tender operations.
// Owns the four data structures that store tender data and keeps them in sync:
//   1. CustomLinkedList  — primary store; holds every tender
//   2. CustomHashTable   — fast lookup by Tender ID
//   3. AVLTree           — tenders sorted by closing date
//   4. MinHeap           — tenders prioritized by nearest closing date
//   5. Trie              — title prefix search index

using System;
using TenderAlertSystem.DataStructures;
using TenderAlertSystem.Models;

namespace TenderAlertSystem.Services
{
    public class TenderManager
    {
        // ----- Data Structures -----
        public CustomLinkedList<Tender> TenderList   { get; private set; }
        public CustomHashTable          HashTable     { get; private set; }
        public AVLTree                  DateTree      { get; private set; }
        public MinHeap                  DeadlineHeap  { get; private set; }
        public Trie                     TitleTrie     { get; private set; }

        public TenderManager()
        {
            TenderList  = new CustomLinkedList<Tender>();
            HashTable   = new CustomHashTable();
            DateTree    = new AVLTree();
            DeadlineHeap= new MinHeap();
            TitleTrie   = new Trie();
        }

        // --- AddTender ---
        // Inserts a tender into all five data structures.
        // Returns false and prints a message if the ID already exists.
        public bool AddTender(Tender tender)
        {
            // Check for duplicate Tender ID using the hash table (O(1) avg)
            if (HashTable.Contains(tender.TenderID))
            {
                Console.WriteLine($"  Error: Tender ID '{tender.TenderID}' already exists.");
                return false;
            }

            TenderList.AddAtEnd(tender);    // O(1) — tail reference
            HashTable.Insert(tender);        // O(1) avg
            DateTree.Insert(tender);         // O(log n)
            DeadlineHeap.Insert(tender);     // O(log n)
            TitleTrie.Insert(tender.Title, tender.TenderID); // O(title length)

            return true;
        }

        // --- UpdateTender ---
        // Replaces an existing tender's details while preserving its ID.
        // We delete from all structures and re-insert with new data.
        public bool UpdateTender(string tenderID, Tender updatedTender)
        {
            Tender? existing = HashTable.Search(tenderID);
            if (existing == null)
            {
                Console.WriteLine($"  Error: Tender ID '{tenderID}' not found.");
                return false;
            }

            // Remove old records from all structures
            RemoveFromAllStructures(existing);

            // Insert the updated tender
            updatedTender.TenderID.ToString(); // ensure ID unchanged
            AddTender(updatedTender);

            return true;
        }

        // --- DeleteTender ---
        // Removes a tender from every data structure.
        public bool DeleteTender(string tenderID)
        {
            Tender? tender = HashTable.Search(tenderID);
            if (tender == null)
            {
                Console.WriteLine($"  Error: Tender ID '{tenderID}' not found.");
                return false;
            }

            RemoveFromAllStructures(tender);
            Console.WriteLine($"  Tender '{tenderID}' deleted successfully.");
            return true;
        }

        // Helper: removes a tender from all five structures
        private void RemoveFromAllStructures(Tender tender)
        {
            TenderList.Delete(tender);
            HashTable.Delete(tender.TenderID);
            DateTree.Delete(tender.TenderID);
            TitleTrie.Remove(tender.Title, tender.TenderID);

            // The Min Heap does not support arbitrary deletion efficiently.
            // We rebuild it from the linked list instead.
            RebuildHeap();
        }

        // Rebuilds the Min Heap from the current linked list.
        // Called after a deletion so the heap stays consistent.
        private void RebuildHeap()
        {
            DeadlineHeap = new MinHeap();
            var current = TenderList.Head;
            while (current != null)
            {
                DeadlineHeap.Insert(current.Data);
                current = current.Next;
            }
        }

        // --- GetTenderByID ---
        // Retrieves a tender by ID using the hash table (O(1) avg).
        public Tender? GetTenderByID(string tenderID)
        {
            return HashTable.Search(tenderID);
        }

        // --- DisplayAll ---
        // Prints every tender in the linked list.
        public void DisplayAll()
        {
            if (TenderList.IsEmpty())
            {
                Console.WriteLine("  No tenders found.");
                return;
            }

            int count  = 0;
            var current = TenderList.Head;
            while (current != null)
            {
                count++;
                Console.WriteLine($"\n  [{count}]");
                current.Data.Display();
                current = current.Next;
            }
            Console.WriteLine($"\n  Total: {count} tender(s).");
        }

        // --- DisplayByClosingDate ---
        // Uses the AVL tree's in-order traversal (sorted by date).
        public void DisplayByClosingDate()
        {
            DateTree.InOrderDisplay();
        }

        // --- LoadFromList ---
        // Rebuilds all data structures from a plain array of tenders.
        // Called at application startup after reading from JSON.
        public void LoadFromList(Tender[] tenders)
        {
            // Clear existing data
            TenderList   = new CustomLinkedList<Tender>();
            HashTable    = new CustomHashTable();
            DateTree     = new AVLTree();
            DeadlineHeap = new MinHeap();
            TitleTrie    = new Trie();

            foreach (var t in tenders)
            {
                TenderList.AddAtEnd(t);
                HashTable.Insert(t);
                DateTree.Insert(t);
                DeadlineHeap.Insert(t);
                TitleTrie.Insert(t.Title, t.TenderID);
            }
        }

        // Returns all tenders as a plain array (for JSON serialization)
        public Tender[] GetAllTenders()
        {
            return TenderList.ToArray();
        }

        // Returns total count of tenders
        public int Count() => TenderList.Count();
    }
}
