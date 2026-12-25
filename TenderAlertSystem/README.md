# Tender Alert System
### C# Data Structures and Algorithms — Semester Project

> **Disclaimer:** All tender records, department names, user names and budget
> figures in this project are entirely fictional and created for academic
> demonstration only.

---

## Project Location

```
C:\Users\Ajwa\.kiro\crew\workspace\TenderAlertSystem\
```

Solution file: `TenderAlertSystem.csproj` (open in Visual Studio Community).

---

## How to Open and Run in Visual Studio Community

1. Open **Visual Studio Community**.
2. Click **Open a project or solution**.
3. Navigate to `C:\Users\Ajwa\.kiro\crew\workspace\TenderAlertSystem\`.
4. Select `TenderAlertSystem.csproj` and click **Open**.
5. Press **F5** (or **Ctrl+F5**) to build and run.

To run from the command line:
```bash
cd C:\Users\Ajwa\.kiro\crew\workspace\TenderAlertSystem
dotnet run
```

---

## Project Structure

```
TenderAlertSystem/
│
├── Program.cs                      ← Entry point and all menus
│
├── Models/
│   ├── Tender.cs                   ← Core tender data model
│   ├── User.cs                     ← User with linked-list subscriptions
│   └── Notification.cs             ← Notification record
│
├── DataStructures/
│   ├── CustomLinkedList.cs         ← Singly linked list (generic)
│   ├── CustomHashTable.cs          ← Hash table with separate chaining
│   ├── AVLTree.cs                  ← Self-balancing BST by closing date
│   ├── MinHeap.cs                  ← Array-based min-heap for deadlines
│   ├── Trie.cs                     ← Prefix tree for title search
│   └── CustomQueue.cs              ← Circular queue for notifications
│
├── Services/
│   ├── TenderManager.cs            ← Coordinates all 5 data structures
│   ├── UserManager.cs              ← User registration and subscriptions
│   ├── SearchManager.cs            ← All search operations
│   ├── AlertManager.cs             ← Subscription matching + notification trigger
│   ├── NotificationManager.cs      ← Notification queue and history
│   ├── DataStore.cs                ← JSON read/write (System.Text.Json)
│   └── SampleData.cs              ← 15 fictional tenders + 3 sample users
│
└── Data/
    ├── Tenders.json
    ├── Users.json
    └── Notifications.json
```

---

## Implemented Data Structures

| # | Data Structure | File | Purpose |
|---|---------------|------|---------|
| 1 | Singly Linked List | `CustomLinkedList.cs` | Primary tender store; user subscriptions |
| 2 | Hash Table (separate chaining) | `CustomHashTable.cs` | O(1) tender lookup by ID |
| 3 | AVL Tree | `AVLTree.cs` | Tenders sorted by closing date |
| 4 | Min Heap | `MinHeap.cs` | Upcoming deadline priority queue |
| 5 | Trie | `Trie.cs` | Title prefix search |
| 6 | Circular Queue | `CustomQueue.cs` | Pending notification FIFO queue |

---

## Time Complexity Analysis

### Linked List (`CustomLinkedList<T>`)

| Operation | Time Complexity | Note |
|-----------|----------------|------|
| Insert at end | O(1) | Tail pointer kept |
| Search | O(n) | Sequential scan |
| Delete | O(n) | Must find node first |
| Traversal | O(n) | Visit every node |

### Hash Table (`CustomHashTable`)

| Operation | Average Case | Worst Case | Note |
|-----------|-------------|-----------|------|
| Insert | O(1) | O(n) | All keys hash to same bucket |
| Search | O(1) | O(n) | Chain scan in one bucket |
| Delete | O(1) | O(n) | Chain scan in one bucket |

The worst case O(n) happens only if every key produces the same hash index — extremely unlikely with a good hash function and a prime table size (101 buckets used here).

### AVL Tree (`AVLTree`)

| Operation | Time Complexity | Note |
|-----------|----------------|------|
| Insert | O(log n) | At most one or two rotations |
| Search by ID | O(log n) | Binary search property |
| Search by date | O(log n + k) | k = results on that date |
| Delete | O(log n) | Rotations rebalance on way up |
| In-order traversal | O(n) | Visits all nodes once |

The height of an AVL Tree is always ≤ 1.44 × log₂(n), guaranteeing O(log n) for all operations.

### Min Heap (`MinHeap`)

| Operation | Time Complexity | Note |
|-----------|----------------|------|
| Insert | O(log n) | Heapify up |
| Extract minimum | O(log n) | Heapify down |
| Peek | O(1) | Root is always minimum |
| Display (non-destructive) | O(n log n) | Copies heap then extracts all |

**Parent/child index formulas** (0-based array):
- Parent of `i` = `(i - 1) / 2`
- Left child of `i` = `2 * i + 1`
- Right child of `i` = `2 * i + 2`

### Trie (`Trie`)

| Operation | Time Complexity | Note |
|-----------|----------------|------|
| Insert | O(m) | m = title length |
| Exact search | O(m) | Follow one path |
| Prefix search | O(p + k) | p = prefix length, k = results |

### Circular Queue (`CustomQueue`)

| Operation | Time Complexity | Note |
|-----------|----------------|------|
| Enqueue | O(1) | Move rear pointer |
| Dequeue | O(1) | Move front pointer |
| Peek | O(1) | Read front index |
| Display (n items) | O(n) | No removal |

---

## Main Functionalities

- **Admin Panel** — Add, update, delete tenders; display by ID or closing date.
- **User Panel** — Register, subscribe to categories, view notifications.
- **Browse All Tenders** — Full linked list traversal.
- **Search Menu** — Hash table (ID), Trie (prefix), AVL tree (date), linear scan (category/dept/location).
- **Upcoming Deadlines** — Min heap display ordered by nearest closing date with urgency markers.
- **Notifications** — Automatically generated when a tender's category matches a subscriber; stored in circular queue and per-user history.
- **Data Persistence** — JSON files in `Data/` folder; rebuilt into in-memory structures on startup.

---

## Sample Data

On first run the application seeds:

- **15 fictional tenders** across Health, Education, IT, Communication and Works, Local Government, Punjab Police, and Public Procurement departments.
- **3 sample users** with different subscription combinations:
  - `USR001` Ali Hassan — IT, Construction
  - `USR002` Ahmed Raza — IT, Medical Equipment, Transportation
  - `USR003` Fatima Malik — Medical Equipment, Office Supplies, Electrical Equipment

---

## Build and Test Status

- Build: **PASSED** (0 errors, 0 warnings)
- Sample data seeding: **PASSED**
- Add tender + notification generation: **PASSED**
- Trie prefix search ("Comp" → returns matching titles): **PASSED**
- Hash table ID lookup: **PASSED**
- Upcoming deadlines (Min Heap display): **PASSED**
- JSON persistence across restarts: **PASSED**
- Menu navigation and input validation: **PASSED**

---

## Notes for Students

Each data structure file contains detailed educational comments explaining:
- What the structure is and why it is used here.
- How each operation works, step by step.
- Time and space complexity.
- Edge cases handled (empty list, full queue, duplicate IDs, etc.).

Read the comments in the source files alongside this README when preparing for your evaluation.
