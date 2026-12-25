// DataStructures/AVLTree.cs
//
// WHAT  : An AVL Tree (self-balancing Binary Search Tree).
//         Organizes tenders by their ClosingDate so we can display
//         them in chronological order and quickly find tenders by date.
//
// WHY use AVL instead of a plain BST?
//         In a plain BST, inserting already-sorted data creates a
//         "skewed tree" that degrades to O(n) performance — as bad as
//         a linked list. An AVL Tree maintains balance automatically
//         so all operations stay O(log n).
//
// BALANCE FACTOR:
//         balance = height(left subtree) - height(right subtree)
//         If balance is -1, 0, or +1 the node is balanced.
//         If balance is -2 or +2 a rotation is needed.
//
// ROTATIONS — why they're needed:
//         Imagine inserting 5, 10, 15 into a plain BST:
//             5
//              \
//              10
//                \
//                15   <-- skewed right, height = 2, balance at root = -2
//         A Left Rotation on 5 produces:
//              10
//             /  \
//            5   15   <-- balanced, height = 1, balance = 0
//
// ORDERING KEY:
//         Primary key  = ClosingDate (earlier date = "smaller")
//         Secondary key = TenderID (alphabetical) to handle same-date tenders.

using System;
using System.Collections.Generic;
using TenderAlertSystem.Models;

namespace TenderAlertSystem.DataStructures
{
    // A single node in the AVL Tree
    public class AVLNode
    {
        public Tender Tender;       // The tender stored at this node
        public AVLNode? Left;       // Left child (earlier closing date)
        public AVLNode? Right;      // Right child (later closing date)
        public int Height;          // Height of this subtree (leaf = 1)

        public AVLNode(Tender tender)
        {
            Tender = tender;
            Left   = null;
            Right  = null;
            Height = 1; // A newly inserted node is always a leaf
        }
    }

    public class AVLTree
    {
        private AVLNode? root; // The root of the entire tree

        public AVLTree()
        {
            root = null;
        }

        // --- Height helper ---
        // Returns 0 for null nodes; avoids null checks everywhere.
        private int Height(AVLNode? node)
        {
            return node == null ? 0 : node.Height;
        }

        // --- Balance Factor ---
        // Positive means left-heavy; negative means right-heavy.
        private int BalanceFactor(AVLNode? node)
        {
            return node == null ? 0 : Height(node.Left) - Height(node.Right);
        }

        // Recalculates the stored height of a node based on its children
        private void UpdateHeight(AVLNode node)
        {
            node.Height = 1 + Math.Max(Height(node.Left), Height(node.Right));
        }

        // --- Right Rotation ---
        // Used when the left subtree is too tall (balance factor = +2).
        //
        //       y                x
        //      / \              / \
        //     x   T3    =>    T1   y
        //    / \                  / \
        //   T1  T2               T2  T3
        //
        // y's left child (x) moves up; y becomes x's right child.
        private AVLNode RotateRight(AVLNode y)
        {
            AVLNode x  = y.Left!;    // x will become the new root of this subtree
            AVLNode? T2 = x.Right;  // T2 moves from x's right to y's left

            // Perform the rotation
            x.Right = y;
            y.Left  = T2;

            // Update heights bottom-up (y first because it's now lower)
            UpdateHeight(y);
            UpdateHeight(x);

            return x; // x is the new subtree root
        }

        // --- Left Rotation ---
        // Used when the right subtree is too tall (balance factor = -2).
        //
        //     x                  y
        //    / \                / \
        //   T1   y     =>      x   T3
        //       / \           / \
        //      T2  T3        T1  T2
        //
        private AVLNode RotateLeft(AVLNode x)
        {
            AVLNode y   = x.Right!;
            AVLNode? T2 = y.Left;

            y.Left  = x;
            x.Right = T2;

            UpdateHeight(x);
            UpdateHeight(y);

            return y;
        }

        // Rebalances a node after insertion or deletion.
        // The four cases are: Left-Left, Left-Right, Right-Right, Right-Left.
        private AVLNode Rebalance(AVLNode node)
        {
            UpdateHeight(node);
            int balance = BalanceFactor(node);

            // Left-Left case: single right rotation
            if (balance > 1 && BalanceFactor(node.Left) >= 0)
                return RotateRight(node);

            // Left-Right case: left rotate left child, then right rotate node
            if (balance > 1 && BalanceFactor(node.Left) < 0)
            {
                node.Left = RotateLeft(node.Left!);
                return RotateRight(node);
            }

            // Right-Right case: single left rotation
            if (balance < -1 && BalanceFactor(node.Right) <= 0)
                return RotateLeft(node);

            // Right-Left case: right rotate right child, then left rotate node
            if (balance < -1 && BalanceFactor(node.Right) > 0)
            {
                node.Right = RotateRight(node.Right!);
                return RotateLeft(node);
            }

            return node; // Already balanced
        }

        // Comparison function for ordering nodes.
        // Returns negative if a < b, positive if a > b, zero if equal.
        private int Compare(Tender a, Tender b)
        {
            int dateCmp = a.ClosingDate.CompareTo(b.ClosingDate);
            if (dateCmp != 0) return dateCmp;
            // Same closing date: use Tender ID as tiebreaker
            return string.Compare(a.TenderID, b.TenderID, StringComparison.OrdinalIgnoreCase);
        }

        // --- Insert (public entry point) ---
        public void Insert(Tender tender)
        {
            root = InsertRecursive(root, tender);
        }

        // --- Insert (recursive helper) ---
        // Walks down the tree to find the correct position, inserts there,
        // then rebalances on the way back up (after recursion unwinds).
        private AVLNode InsertRecursive(AVLNode? node, Tender tender)
        {
            // Base case: empty spot found — create a new node here
            if (node == null)
                return new AVLNode(tender);

            int cmp = Compare(tender, node.Tender);

            if (cmp < 0)
                node.Left  = InsertRecursive(node.Left,  tender);
            else if (cmp > 0)
                node.Right = InsertRecursive(node.Right, tender);
            else
                node.Tender = tender; // Same key: update value

            // Rebalance this node now that a child changed
            return Rebalance(node);
        }

        // --- Delete (public entry point) ---
        public void Delete(string tenderID)
        {
            root = DeleteRecursive(root, tenderID);
        }

        // --- Delete (recursive helper) ---
        private AVLNode? DeleteRecursive(AVLNode? node, string tenderID)
        {
            if (node == null) return null; // Not found

            int cmp = string.Compare(tenderID, node.Tender.TenderID, StringComparison.OrdinalIgnoreCase);

            if (cmp < 0)
                node.Left  = DeleteRecursive(node.Left,  tenderID);
            else if (cmp > 0)
                node.Right = DeleteRecursive(node.Right, tenderID);
            else
            {
                // Found the node to delete

                // Case 1: Node has no children (leaf) — just remove it
                if (node.Left == null && node.Right == null)
                    return null;

                // Case 2: Node has one child — replace node with that child
                if (node.Left == null)  return node.Right;
                if (node.Right == null) return node.Left;

                // Case 3: Node has two children.
                // Find the in-order successor (smallest node in right subtree).
                // Replace current node's data with successor's data,
                // then delete the successor from the right subtree.
                AVLNode successor = FindMinNode(node.Right);
                node.Tender = successor.Tender;
                node.Right  = DeleteRecursive(node.Right, successor.Tender.TenderID);
            }

            return Rebalance(node);
        }

        // Returns the node with the smallest key in the given subtree
        private AVLNode FindMinNode(AVLNode node)
        {
            while (node.Left != null)
                node = node.Left;
            return node;
        }

        // --- Search ---
        // Finds a tender by its ID. Returns null if not found.
        public Tender? Search(string tenderID)
        {
            return SearchRecursive(root, tenderID);
        }

        private Tender? SearchRecursive(AVLNode? node, string tenderID)
        {
            if (node == null) return null;

            int cmp = string.Compare(tenderID, node.Tender.TenderID, StringComparison.OrdinalIgnoreCase);
            if (cmp == 0)  return node.Tender;
            if (cmp < 0)   return SearchRecursive(node.Left,  tenderID);
            return SearchRecursive(node.Right, tenderID);
        }

        // --- In-Order Traversal ---
        // Visits Left -> Root -> Right, which produces ascending closing-date order.
        public void InOrderDisplay()
        {
            if (root == null)
            {
                Console.WriteLine("  No tenders in the tree.");
                return;
            }
            int count = 0;
            InOrderRecursive(root, ref count);
            Console.WriteLine($"\n  Total: {count} tender(s) shown in closing-date order.");
        }

        private void InOrderRecursive(AVLNode? node, ref int count)
        {
            if (node == null) return;
            InOrderRecursive(node.Left,  ref count);
            count++;
            Console.WriteLine($"\n  [{count}]");
            node.Tender.Display();
            InOrderRecursive(node.Right, ref count);
        }

        // --- GetAllInOrder ---
        // Returns all tenders sorted by closing date as a list.
        // Used by other services without printing to the console.
        public System.Collections.Generic.List<Tender> GetAllInOrder()
        {
            var result = new System.Collections.Generic.List<Tender>();
            CollectInOrder(root, result);
            return result;
        }

        private void CollectInOrder(AVLNode? node, System.Collections.Generic.List<Tender> result)
        {
            if (node == null) return;
            CollectInOrder(node.Left,  result);
            result.Add(node.Tender);
            CollectInOrder(node.Right, result);
        }

        // --- SearchByDate ---
        // Returns all tenders whose ClosingDate equals the given date.
        public System.Collections.Generic.List<Tender> SearchByDate(DateTime date)
        {
            var result = new System.Collections.Generic.List<Tender>();
            SearchByDateRecursive(root, date, result);
            return result;
        }

        private void SearchByDateRecursive(AVLNode? node, DateTime date,
                                            System.Collections.Generic.List<Tender> result)
        {
            if (node == null) return;
            int cmp = date.Date.CompareTo(node.Tender.ClosingDate.Date);
            if (cmp < 0)
            {
                SearchByDateRecursive(node.Left, date, result);
            }
            else if (cmp > 0)
            {
                SearchByDateRecursive(node.Right, date, result);
            }
            else
            {
                // Exact match — also check both subtrees because same date
                // can appear in both (secondary key = TenderID)
                SearchByDateRecursive(node.Left,  date, result);
                result.Add(node.Tender);
                SearchByDateRecursive(node.Right, date, result);
            }
        }

        // Returns true when the tree has no nodes
        public bool IsEmpty()
        {
            return root == null;
        }
    }
}
