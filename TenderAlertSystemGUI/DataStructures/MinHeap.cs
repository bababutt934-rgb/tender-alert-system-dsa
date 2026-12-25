// DataStructures/MinHeap.cs
//
// WHAT  : A Min Heap implemented using an array.
//         A heap is a complete binary tree where the parent is always
//         smaller than (or equal to) its children.
//         The minimum element is always at index 0 (the root).
//
// WHY   : We want to quickly find the tender with the nearest closing date.
//         Extracting the minimum from a Min Heap takes O(log n) time,
//         which is much faster than scanning an unsorted list O(n).
//
// ARRAY REPRESENTATION of a binary tree:
//         Parent of node at index i  = (i - 1) / 2
//         Left child of node at i    = 2 * i + 1
//         Right child of node at i   = 2 * i + 2
//
//   Example for array [A, B, C, D, E]:
//              A(0)
//             /    \
//           B(1)   C(2)
//           / \
//         D(3) E(4)
//
// HEAPIFY UP (after Insert):
//         New element is placed at the end of the array.
//         If it is smaller than its parent, swap them.
//         Repeat until the element is in the correct position.
//
// HEAPIFY DOWN (after Extract Min):
//         The root is removed. The last element is moved to index 0.
//         If it is larger than either child, swap with the smaller child.
//         Repeat until it is in the correct position.

using System;
using TenderAlertSystem.Models;

namespace TenderAlertSystem.DataStructures
{
    public class MinHeap
    {
        // Internal array storing the heap elements
        private Tender[] heapArray;

        // Current number of elements in the heap
        public int Size { get; private set; }

        // Maximum number of elements this heap can hold
        private int capacity;

        // Growth factor: when full, we double the capacity
        private const int INITIAL_CAPACITY = 64;

        public MinHeap()
        {
            capacity  = INITIAL_CAPACITY;
            heapArray = new Tender[capacity];
            Size      = 0;
        }

        // --- Index helpers ---
        private int ParentIndex(int i)    => (i - 1) / 2;
        private int LeftChildIndex(int i) => 2 * i + 1;
        private int RightChildIndex(int i)=> 2 * i + 2;

        // Swaps two elements in the array
        private void Swap(int i, int j)
        {
            Tender temp    = heapArray[i];
            heapArray[i]   = heapArray[j];
            heapArray[j]   = temp;
        }

        // Returns -1, 0, or +1 comparing two tenders by closing date.
        // Earlier date = smaller. Same date -> compare by TenderID.
        private int Compare(Tender a, Tender b)
        {
            int cmp = a.ClosingDate.CompareTo(b.ClosingDate);
            if (cmp != 0) return cmp;
            return string.Compare(a.TenderID, b.TenderID, StringComparison.OrdinalIgnoreCase);
        }

        // Doubles the array when it is full (dynamic resizing)
        private void Resize()
        {
            capacity *= 2;
            Tender[] newArray = new Tender[capacity];
            for (int i = 0; i < Size; i++)
                newArray[i] = heapArray[i];
            heapArray = newArray;
        }

        // --- Insert ---
        // Adds a tender and restores the heap property.
        // Time Complexity: O(log n)
        public void Insert(Tender tender)
        {
            if (Size == capacity)
                Resize();

            // Place the new element at the next available position
            heapArray[Size] = tender;
            Size++;

            // Bubble it up to its correct position
            HeapifyUp(Size - 1);
        }

        // --- Heapify Up ---
        // Starting at the given index, swap with parent as long as the
        // element is smaller than its parent.
        private void HeapifyUp(int index)
        {
            while (index > 0)
            {
                int parent = ParentIndex(index);
                if (Compare(heapArray[index], heapArray[parent]) < 0)
                {
                    Swap(index, parent);
                    index = parent; // Move up and continue checking
                }
                else
                {
                    break; // Parent is already smaller; heap property satisfied
                }
            }
        }

        // --- Extract Minimum ---
        // Removes and returns the tender with the earliest closing date.
        // Time Complexity: O(log n)
        public Tender? ExtractMin()
        {
            if (Size == 0)
            {
                Console.WriteLine("  Heap is empty.");
                return null;
            }

            Tender min = heapArray[0]; // The minimum is always at the root (index 0)

            // Move the last element to the root position
            heapArray[0] = heapArray[Size - 1];
            Size--;

            // Push the new root down to restore the heap property
            if (Size > 0)
                HeapifyDown(0);

            return min;
        }

        // --- Heapify Down ---
        // Starting at the given index, swap with the smaller child as long
        // as this element is larger than a child.
        private void HeapifyDown(int index)
        {
            while (true)
            {
                int left     = LeftChildIndex(index);
                int right    = RightChildIndex(index);
                int smallest = index; // Assume current is smallest

                // Check if left child is smaller
                if (left < Size && Compare(heapArray[left], heapArray[smallest]) < 0)
                    smallest = left;

                // Check if right child is even smaller
                if (right < Size && Compare(heapArray[right], heapArray[smallest]) < 0)
                    smallest = right;

                if (smallest == index)
                    break; // Current element is already the smallest; done

                Swap(index, smallest);
                index = smallest; // Continue checking from the swapped position
            }
        }

        // --- Peek ---
        // Returns the minimum element without removing it.
        // Time Complexity: O(1)
        public Tender? Peek()
        {
            if (Size == 0) return null;
            return heapArray[0];
        }

        // --- Display (non-destructive) ---
        // Shows all tenders in deadline order WITHOUT modifying the original heap.
        // We copy the heap array into a temporary heap and extract from that.
        public void DisplayByDeadline()
        {
            if (Size == 0)
            {
                Console.WriteLine("  No upcoming tenders in the heap.");
                return;
            }

            // Create a copy so we do not destroy the original heap
            MinHeap tempHeap = new MinHeap();
            for (int i = 0; i < Size; i++)
                tempHeap.Insert(heapArray[i]);

            Console.WriteLine($"\n  Showing {Size} tender(s) ordered by closing date:\n");
            int rank = 1;
            while (tempHeap.Size > 0)
            {
                Tender? t = tempHeap.ExtractMin();
                if (t != null)
                {
                    int daysLeft = (t.ClosingDate.Date - DateTime.Today).Days;
                    string urgency = daysLeft <= 0   ? "  *** EXPIRED ***" :
                                     daysLeft <= 7   ? "  *** URGENT ***"  :
                                     daysLeft <= 30  ? "  (closing soon)"  : "";
                    Console.WriteLine($"  [{rank}] {t.TenderID} | {t.Title}");
                    Console.WriteLine($"       Closing: {t.ClosingDate:dd MMM yyyy}  ({daysLeft} days left) {urgency}");
                    Console.WriteLine($"       Dept: {t.Department}  |  Category: {t.Category}");
                    Console.WriteLine();
                    rank++;
                }
            }
        }

        // Returns true when the heap contains no elements
        public bool IsEmpty() => Size == 0;
    }
}
