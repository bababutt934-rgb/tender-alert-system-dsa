// DataStructures/CustomLinkedList.cs
//
// WHAT  : A singly linked list.
//         Each element (Node) holds a piece of data and a pointer to the
//         next Node. The list keeps a Head (first node) and Tail (last node).
//
// WHY   : Arrays have a fixed size. A linked list grows and shrinks at
//         runtime without wasting memory. We use it to store Tender records
//         as the primary collection and also to store user subscriptions.
//
// HOW the operations work:
//   AddAtEnd   - Create a new node. If list is empty, Head = Tail = node.
//                Otherwise, Tail.Next = node, then update Tail.
//   Delete     - Walk from Head. Keep track of the previous node so we can
//                skip over the target node when we find it.
//   Search     - Walk from Head, compare each node's data until found.
//   Display    - Walk from Head to null, print each node.
//   Count      - Walk the whole list counting nodes.

using System;

namespace TenderAlertSystem.DataStructures
{
    // A single element in the linked list.
    // T is a generic type parameter so we can reuse this list for
    // both Tender objects and plain strings (subscriptions).
    public class ListNode<T>
    {
        public T Data;              // The actual value stored in this node
        public ListNode<T>? Next;   // Pointer to the next node (null = end of list)

        public ListNode(T data)
        {
            Data = data;
            Next = null;
        }
    }

    public class CustomLinkedList<T>
    {
        // Head points to the first node; Tail to the last.
        // Both are null when the list is empty.
        public ListNode<T>? Head { get; private set; }
        public ListNode<T>? Tail { get; private set; }

        public CustomLinkedList()
        {
            Head = null;
            Tail = null;
        }

        // --- AddAtEnd ---
        // Adds a new node at the end of the list.
        // Time Complexity: O(1) because we have a Tail reference.
        public void AddAtEnd(T data)
        {
            ListNode<T> newNode = new ListNode<T>(data);

            if (Head == null)
            {
                // List was empty: the new node is both Head and Tail
                Head = newNode;
                Tail = newNode;
            }
            else
            {
                // Link the current last node to the new node
                Tail!.Next = newNode;
                // Update Tail to point to the new last node
                Tail = newNode;
            }
        }

        // --- Delete ---
        // Removes the first node whose Data equals the given value.
        // Uses Equals() so it works for strings, ints, and objects.
        // Time Complexity: O(n) — may need to scan the whole list.
        public bool Delete(T data)
        {
            if (Head == null)
                return false; // Empty list, nothing to delete

            // Special case: the node to delete is the Head
            if (Head.Data!.Equals(data))
            {
                Head = Head.Next;
                if (Head == null)
                    Tail = null; // List is now empty
                return true;
            }

            // General case: walk the list looking for the node
            ListNode<T>? previous = Head;
            ListNode<T>? current  = Head.Next;

            while (current != null)
            {
                if (current.Data!.Equals(data))
                {
                    // Skip over the current node by linking previous to current's next
                    previous.Next = current.Next;
                    if (current.Next == null)
                        Tail = previous; // We deleted the Tail; update it
                    return true;
                }
                previous = current;
                current  = current.Next;
            }

            return false; // Not found
        }

        // --- Search ---
        // Returns the node containing the given data, or null if not found.
        // Time Complexity: O(n)
        public ListNode<T>? Search(T data)
        {
            ListNode<T>? current = Head;
            while (current != null)
            {
                if (current.Data!.Equals(data))
                    return current;
                current = current.Next;
            }
            return null;
        }

        // --- Display ---
        // Prints all elements, one per line, with their position index.
        public void Display(string header = "")
        {
            if (!string.IsNullOrEmpty(header))
                Console.WriteLine(header);

            if (Head == null)
            {
                Console.WriteLine("  (list is empty)");
                return;
            }

            ListNode<T>? current = Head;
            int index = 1;
            while (current != null)
            {
                Console.WriteLine($"  [{index}] {current.Data}");
                index++;
                current = current.Next;
            }
        }

        // --- Count ---
        // Returns how many nodes are in the list.
        // Time Complexity: O(n)
        public int Count()
        {
            int count = 0;
            ListNode<T>? current = Head;
            while (current != null)
            {
                count++;
                current = current.Next;
            }
            return count;
        }

        // Returns true when the list has no nodes
        public bool IsEmpty()
        {
            return Head == null;
        }

        // Returns all data values as a plain array.
        // Useful when we need to iterate with an index or pass data to JSON.
        public T[] ToArray()
        {
            var result = new System.Collections.Generic.List<T>();
            ListNode<T>? current = Head;
            while (current != null)
            {
                result.Add(current.Data);
                current = current.Next;
            }
            return result.ToArray();
        }
    }
}
