// DataStructures/CustomHashTable.cs
//
// WHAT  : A hash table with separate chaining.
//         Maps a Tender ID (string key) to a Tender object quickly.
//
// WHY   : Looking up a tender by ID using a linked list would take O(n)
//         time in the worst case. The hash table turns that into O(1)
//         on average by computing an index from the key directly.
//
// HOW the hash function works:
//   We iterate over every character in the Tender ID string.
//   For each character we do:
//       hash = (hash * 31 + character's ASCII value) % TABLE_SIZE
//   The number 31 is a commonly used prime that spreads keys evenly.
//   The result is a bucket index between 0 and TABLE_SIZE-1.
//
// HOW collisions are handled (separate chaining):
//   Two different keys can produce the same bucket index — this is a
//   collision. We handle it by keeping a small linked list at each bucket.
//   When a collision occurs, the new entry is simply appended to that
//   bucket's list. Searching then scans only the nodes in one bucket.

using System;
using TenderAlertSystem.Models;

namespace TenderAlertSystem.DataStructures
{
    // One entry inside a bucket's chain
    public class HashNode
    {
        public string Key;       // Tender ID
        public Tender Value;     // The tender object
        public HashNode? Next;   // Next node in this bucket's chain

        public HashNode(string key, Tender value)
        {
            Key   = key;
            Value = value;
            Next  = null;
        }
    }

    public class CustomHashTable
    {
        // Number of buckets in the table.
        // A prime number reduces clustering of keys.
        private const int TABLE_SIZE = 101;

        // The array of bucket heads.
        // Each element is the head of a small linked list (chain).
        private HashNode?[] buckets;

        public CustomHashTable()
        {
            buckets = new HashNode?[TABLE_SIZE];
        }

        // --- Hash Function ---
        // Converts a string key into a valid array index (0 to TABLE_SIZE-1).
        // Time Complexity: O(k) where k = length of the key string.
        private int ComputeHash(string key)
        {
            int hash = 0;
            string upperKey = key.ToUpper(); // Normalize to avoid case issues

            foreach (char ch in upperKey)
            {
                // Multiply current hash by prime 31, add character value,
                // then keep within table size using modulo.
                hash = (hash * 31 + ch) % TABLE_SIZE;
            }
            return hash;
        }

        // --- Insert ---
        // Adds a tender to the hash table.
        // If the key already exists, the value is updated (no duplicates).
        // Time Complexity: O(1) average, O(n) worst case (all keys collide).
        public void Insert(Tender tender)
        {
            int index = ComputeHash(tender.TenderID);
            HashNode? current = buckets[index];

            // Walk the chain at this bucket to check for an existing key
            while (current != null)
            {
                if (current.Key.Equals(tender.TenderID, StringComparison.OrdinalIgnoreCase))
                {
                    // Key already exists — update the value
                    current.Value = tender;
                    return;
                }
                current = current.Next;
            }

            // Key not found in chain — insert a new node at the front of the chain.
            // Inserting at the front is O(1) and avoids traversing the whole chain.
            HashNode newNode = new HashNode(tender.TenderID.ToUpper(), tender);
            newNode.Next      = buckets[index];
            buckets[index]    = newNode;
        }

        // --- Search ---
        // Finds a tender by its ID. Returns null if not found.
        // Time Complexity: O(1) average.
        public Tender? Search(string tenderID)
        {
            int index = ComputeHash(tenderID);
            HashNode? current = buckets[index];

            // Walk the chain at this bucket
            while (current != null)
            {
                if (current.Key.Equals(tenderID, StringComparison.OrdinalIgnoreCase))
                    return current.Value; // Found!
                current = current.Next;
            }

            return null; // Not found
        }

        // --- Delete ---
        // Removes a tender from the hash table by its ID.
        // Time Complexity: O(1) average.
        public bool Delete(string tenderID)
        {
            int index = ComputeHash(tenderID);
            HashNode? current  = buckets[index];
            HashNode? previous = null;

            while (current != null)
            {
                if (current.Key.Equals(tenderID, StringComparison.OrdinalIgnoreCase))
                {
                    if (previous == null)
                        buckets[index] = current.Next; // Removing the head node
                    else
                        previous.Next = current.Next;  // Skip over the found node
                    return true;
                }
                previous = current;
                current  = current.Next;
            }

            return false; // Not found
        }

        // --- Display ---
        // Prints every bucket that contains at least one entry.
        public void Display()
        {
            bool anyFound = false;
            for (int i = 0; i < TABLE_SIZE; i++)
            {
                if (buckets[i] != null)
                {
                    anyFound = true;
                    Console.Write($"  Bucket[{i,3}] -> ");
                    HashNode? current = buckets[i];
                    while (current != null)
                    {
                        Console.Write($"[{current.Key}]");
                        if (current.Next != null) Console.Write(" -> ");
                        current = current.Next;
                    }
                    Console.WriteLine();
                }
            }
            if (!anyFound)
                Console.WriteLine("  Hash table is empty.");
        }

        // Returns true if the given Tender ID already exists in the table
        public bool Contains(string tenderID)
        {
            return Search(tenderID) != null;
        }

        // Returns all tenders stored in the hash table as an array
        public Tender[] GetAllTenders()
        {
            var result = new System.Collections.Generic.List<Tender>();
            for (int i = 0; i < TABLE_SIZE; i++)
            {
                HashNode? current = buckets[i];
                while (current != null)
                {
                    result.Add(current.Value);
                    current = current.Next;
                }
            }
            return result.ToArray();
        }
    }
}
