# Tender Alert System 🏛
### C# Data Structures & Algorithms — University Semester Project

> **Disclaimer:** All tender records, departments, users and budgets are entirely fictional — created for academic demonstration only.

---

## 📌 Project Overview

The **Tender Alert System** is a government procurement management application built as a semester project to demonstrate practical implementation of **Data Structures and Algorithms** in C#.

It consists of two parts:

| Part | Technology | Description |
|------|-----------|-------------|
| Desktop App | C# WinForms .NET 9 | Graphical desktop GUI — full backend DSA implementation |
| Web Frontend | HTML / CSS / JavaScript | Modern browser-based UI — open `index.html` in any browser |

---

## 🗂 Project Structure

```
Tender Alert DSA/
│
├── TenderAlertSolution/           ← Open this .sln in Visual Studio
│   ├── TenderAlertComplete.sln
│   └── Frontend/
│       ├── index.html
│       ├── style.css
│       └── app.js
│
├── TenderAlertSystemGUI/          ← WinForms Desktop App (C# backend + GUI)
│   ├── Models/
│   │   ├── Tender.cs
│   │   ├── User.cs
│   │   └── Notification.cs
│   ├── DataStructures/
│   │   ├── CustomLinkedList.cs    ← Singly Linked List
│   │   ├── CustomHashTable.cs     ← Hash Table (separate chaining)
│   │   ├── AVLTree.cs             ← Self-balancing BST
│   │   ├── MinHeap.cs             ← Array-based Min Heap
│   │   ├── Trie.cs                ← Prefix Tree
│   │   └── CustomQueue.cs        ← Circular Queue
│   ├── Forms/
│   │   ├── MainForm.cs
│   │   ├── DashboardPanel.cs
│   │   ├── TendersPanel.cs
│   │   ├── AddTenderPanel.cs
│   │   ├── SearchPanel.cs
│   │   ├── DeadlinesPanel.cs
│   │   ├── UsersPanel.cs
│   │   └── NotificationsPanel.cs
│   └── Services/
│       ├── TenderManager.cs
│       ├── UserManager.cs
│       ├── SearchManager.cs
│       ├── AlertManager.cs
│       ├── NotificationManager.cs
│       ├── DataStore.cs
│       └── SampleData.cs
│
└── TenderAlertWeb/                ← Web Frontend (HTML/CSS/JS)
    ├── index.html
    ├── style.css
    └── app.js
```

---

## 🧮 Data Structures Implemented (in C# — manually, no built-in replacements)

| # | Data Structure | File | Purpose |
|---|---------------|------|---------|
| 1 | Singly Linked List | `CustomLinkedList.cs` | Primary tender store; user subscriptions |
| 2 | Hash Table (separate chaining) | `CustomHashTable.cs` | O(1) tender lookup by ID |
| 3 | AVL Tree (self-balancing BST) | `AVLTree.cs` | Tenders sorted by closing date |
| 4 | Min Heap (array-based) | `MinHeap.cs` | Upcoming deadline priority queue |
| 5 | Trie (prefix tree) | `Trie.cs` | Title prefix search |
| 6 | Circular Queue | `CustomQueue.cs` | Pending notifications (FIFO) |

---

## ⏱ Time Complexity

| Structure | Operation | Average | Worst |
|-----------|-----------|---------|-------|
| Linked List | Insert/Delete/Search | O(n) | O(n) |
| Hash Table | Insert/Search/Delete | O(1) | O(n) |
| AVL Tree | Insert/Search/Delete | O(log n) | O(log n) |
| Min Heap | Insert/Extract-Min | O(log n) | O(log n) |
| Trie | Insert/Prefix Search | O(m) | O(m) |
| Circular Queue | Enqueue/Dequeue | O(1) | O(1) |

*m = length of string*

---

## 🚀 How to Run

### Web Frontend (easiest)
Open `TenderAlertWeb/index.html` in Chrome, Edge, or Firefox. No install needed.

### WinForms Desktop App
```bash
cd TenderAlertSystemGUI
dotnet run
```
Or open `TenderAlertSolution/TenderAlertComplete.sln` in **Visual Studio Community** → press **F5**.

---

## ✅ Features

- Browse 50 fictional government tenders
- Add, edit, delete tender records
- Search by ID (Hash Table), title prefix (Trie), date (AVL Tree), category, location
- View upcoming deadlines ordered by Min Heap
- Register users and manage category subscriptions
- Automatic notifications when matching tenders are added
- JSON data persistence between sessions

---

## 🔒 Security

- No hardcoded credentials, API keys, or secrets anywhere in the code
- Local JSON files only — no external APIs or databases
- All input validated before processing

---

## 👨‍💻 Developer

**Obaid U Ashfaq**
GitHub: [github.com/bababutt934-rgb](https://github.com/bababutt934-rgb)

---

## 📚 Academic Context

Built as a **Data Structures and Algorithms** semester project — 3rd semester Software Engineering. Every data structure is manually implemented from scratch.
