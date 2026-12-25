// DataStructures/Trie.cs
//
// WHAT  : A Trie (also called a prefix tree).
//         Stores strings character by character, sharing common prefixes.
//         Used here for fast title-prefix searching.
//
// WHY   : Searching for all titles that start with "Comp" in a linked list
//         would require scanning every record: O(n * length).
//         In a Trie, we follow the path C-o-m-p in O(prefix length) time,
//         then collect all words underneath: O(prefix + results).
//
// HOW it works:
//         Each TrieNode has 26 children (one per lowercase letter a-z).
//         Inserting "computer" creates nodes: c -> o -> m -> p -> u -> t -> e -> r
//         The last node is marked IsEndOfWord = true.
//
//         Searching for prefix "comp":
//           - Follow c -> o -> m -> p
//           - Then do a DFS from that node, collecting all complete words below.
//
// CASE INSENSITIVITY:
//         All words are stored in lowercase.
//         Search queries are also converted to lowercase before lookup.
//
// TENDER ID MAPPING:
//         Each TrieNode stores a list of Tender IDs associated with that word.
//         When a prefix search finds complete words, we collect those IDs
//         and use the hash table to retrieve the full Tender objects.

using System;

namespace TenderAlertSystem.DataStructures
{
    // A single node in the Trie
    public class TrieNode
    {
        // 26 children, one for each letter a-z
        public TrieNode?[] Children;

        // True if a complete word ends at this node
        public bool IsEndOfWord;

        // The complete title stored at this end node (for display)
        public string? FullTitle;

        // Tender ID(s) whose title ends at this node
        // Multiple tenders can have the same title, so we keep a list.
        public System.Collections.Generic.List<string> TenderIDs;

        public TrieNode()
        {
            Children    = new TrieNode?[26];
            IsEndOfWord = false;
            FullTitle   = null;
            TenderIDs   = new System.Collections.Generic.List<string>();
        }
    }

    public class Trie
    {
        private TrieNode root; // Root node (does not represent any character)

        public Trie()
        {
            root = new TrieNode();
        }

        // --- Insert ---
        // Adds a tender title to the Trie.
        // Time Complexity: O(m) where m = length of the title.
        public void Insert(string title, string tenderID)
        {
            if (string.IsNullOrWhiteSpace(title)) return;

            string lowerTitle = title.ToLower();
            TrieNode current  = root;

            foreach (char ch in lowerTitle)
            {
                // Skip non-alphabet characters (spaces, digits, special chars)
                if (ch < 'a' || ch > 'z') continue;

                int index = ch - 'a'; // 'a'=0, 'b'=1, ..., 'z'=25

                // Create the child node if it does not exist
                if (current.Children[index] == null)
                    current.Children[index] = new TrieNode();

                current = current.Children[index]!;
            }

            // Mark the end of this word and store the tender ID
            current.IsEndOfWord = true;
            current.FullTitle   = title;              // keep original casing for display
            current.TenderIDs.Add(tenderID.ToUpper());
        }

        // --- Remove ---
        // Removes a tender's association with a title.
        // Does not delete nodes because other tenders may share the prefix.
        public void Remove(string title, string tenderID)
        {
            if (string.IsNullOrWhiteSpace(title)) return;

            string lowerTitle = title.ToLower();
            TrieNode? current  = root;

            foreach (char ch in lowerTitle)
            {
                if (ch < 'a' || ch > 'z') continue;
                int index = ch - 'a';
                if (current.Children[index] == null) return; // Not found
                current = current.Children[index]!;
            }

            // Remove just this tender's ID from the end node
            current.TenderIDs.Remove(tenderID.ToUpper());
            if (current.TenderIDs.Count == 0)
                current.IsEndOfWord = false;
        }

        // --- Search ---
        // Checks whether an exact title exists in the Trie.
        // Returns the list of Tender IDs for that title.
        // Time Complexity: O(m)
        public System.Collections.Generic.List<string> Search(string title)
        {
            var empty = new System.Collections.Generic.List<string>();
            if (string.IsNullOrWhiteSpace(title)) return empty;

            TrieNode? current = root;
            foreach (char ch in title.ToLower())
            {
                if (ch < 'a' || ch > 'z') continue;
                int index = ch - 'a';
                if (current.Children[index] == null) return empty;
                current = current.Children[index]!;
            }

            return current.IsEndOfWord ? current.TenderIDs : empty;
        }

        // --- Prefix Search ---
        // Returns all Tender IDs whose title starts with the given prefix.
        // Time Complexity: O(p + k) where p = prefix length, k = number of results.
        public System.Collections.Generic.List<string> PrefixSearch(string prefix)
        {
            var result  = new System.Collections.Generic.List<string>();
            if (string.IsNullOrWhiteSpace(prefix)) return result;

            TrieNode? current = root;

            // Step 1: Navigate to the end of the prefix
            foreach (char ch in prefix.ToLower())
            {
                if (ch < 'a' || ch > 'z') continue;
                int index = ch - 'a';
                if (current.Children[index] == null)
                    return result; // Prefix not found
                current = current.Children[index]!;
            }

            // Step 2: Collect all complete words in the subtree below this node
            CollectAllWords(current, result);
            return result;
        }

        // Depth-First Search to collect all Tender IDs under a node
        private void CollectAllWords(TrieNode node, System.Collections.Generic.List<string> result)
        {
            if (node.IsEndOfWord)
            {
                // This node marks the end of a word — add its tender IDs
                foreach (string id in node.TenderIDs)
                    result.Add(id);
            }

            // Recurse into every child
            for (int i = 0; i < 26; i++)
            {
                if (node.Children[i] != null)
                    CollectAllWords(node.Children[i]!, result);
            }
        }

        // --- HasPrefix ---
        // Returns true if any title starts with the given prefix.
        public bool HasPrefix(string prefix)
        {
            if (string.IsNullOrWhiteSpace(prefix)) return false;
            TrieNode? current = root;
            foreach (char ch in prefix.ToLower())
            {
                if (ch < 'a' || ch > 'z') continue;
                int index = ch - 'a';
                if (current.Children[index] == null) return false;
                current = current.Children[index]!;
            }
            return true;
        }
    }
}
