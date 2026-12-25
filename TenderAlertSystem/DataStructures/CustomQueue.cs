// DataStructures/CustomQueue.cs
//
// WHAT  : A circular queue (ring buffer) using a fixed-size array.
//         Stores Notification objects that are waiting to be shown to users.
//
// WHY   : Notifications should be processed in FIFO order (First In First Out):
//         the first notification generated should be shown first.
//         A circular queue achieves this without shifting elements:
//         both Enqueue and Dequeue run in O(1) time.
//
// HOW the circular layout works:
//         We keep two pointers:
//           front = index of the next element to dequeue
//           rear  = index where the next element will be enqueued
//         After every enqueue, rear moves right: rear = (rear + 1) % CAPACITY
//         After every dequeue, front moves right: front = (front + 1) % CAPACITY
//         "Circular" means when we reach the end of the array, we wrap to index 0.
//
//         Example with CAPACITY = 5:
//           Enqueue A: front=0, rear=1  [A, _, _, _, _]
//           Enqueue B: front=0, rear=2  [A, B, _, _, _]
//           Dequeue  : front=1, rear=2  [_, B, _, _, _]  returns A
//           Enqueue C: front=1, rear=3  [_, B, C, _, _]
//
//         FULL condition : (rear + 1) % CAPACITY == front
//         EMPTY condition: front == rear

using System;
using TenderAlertSystem.Models;

namespace TenderAlertSystem.DataStructures
{
    public class CustomQueue
    {
        private Notification[] data;
        private int front;      // Index of the element to be dequeued next
        private int rear;       // Index where the next element will be inserted
        private int count;      // Current number of elements
        private int capacity;   // Maximum capacity

        public CustomQueue(int capacity = 100)
        {
            this.capacity = capacity;
            data  = new Notification[capacity];
            front = 0;
            rear  = 0;
            count = 0;
        }

        // --- IsEmpty ---
        public bool IsEmpty() => count == 0;

        // --- IsFull ---
        public bool IsFull() => count == capacity;

        // --- Enqueue ---
        // Adds a notification to the rear of the queue.
        // Time Complexity: O(1)
        public bool Enqueue(Notification notification)
        {
            if (IsFull())
            {
                Console.WriteLine("  Notification queue is full. Cannot add more notifications.");
                return false;
            }

            data[rear] = notification;
            rear       = (rear + 1) % capacity; // Wrap around if needed
            count++;
            return true;
        }

        // --- Dequeue ---
        // Removes and returns the notification at the front of the queue.
        // Time Complexity: O(1)
        public Notification? Dequeue()
        {
            if (IsEmpty())
            {
                Console.WriteLine("  Notification queue is empty.");
                return null;
            }

            Notification notification = data[front];
            front = (front + 1) % capacity; // Advance front pointer
            count--;
            return notification;
        }

        // --- Peek ---
        // Returns the front notification WITHOUT removing it.
        public Notification? Peek()
        {
            if (IsEmpty()) return null;
            return data[front];
        }

        // --- Count ---
        public int Count() => count;

        // --- Display ---
        // Shows all pending notifications without removing them.
        public void Display()
        {
            if (IsEmpty())
            {
                Console.WriteLine("  No pending notifications.");
                return;
            }

            Console.WriteLine($"\n  Pending notifications: {count}\n");
            int index = front;
            for (int i = 0; i < count; i++)
            {
                data[index].Display();
                index = (index + 1) % capacity;
            }
        }

        // Returns all notifications as an array (without removing them)
        public Notification[] ToArray()
        {
            Notification[] result = new Notification[count];
            int index = front;
            for (int i = 0; i < count; i++)
            {
                result[i] = data[index];
                index = (index + 1) % capacity;
            }
            return result;
        }

        // Loads notifications from an array (used when restoring from JSON)
        public void LoadFromArray(Notification[] notifications)
        {
            front = 0;
            rear  = 0;
            count = 0;
            foreach (var n in notifications)
                Enqueue(n);
        }
    }
}
