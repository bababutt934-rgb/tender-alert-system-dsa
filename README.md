# Tender Alert System 🏛
### C# Data Structures & Algorithms — University Semester Project

> **Disclaimer:** All tender records, departments, users and budgets are entirely fictional — created for academic demonstration only.

---

## 📌 Project Overview

The **Tender Alert System** is a full-stack government procurement management application built as a semester project to demonstrate practical implementation of **Data Structures and Algorithms** in C#.

It consists of three parts:

| Part | Technology | Description |
|------|-----------|-------------|
| Console App | C# .NET 9 | Menu-driven terminal application |
| Desktop App | C# WinForms .NET 9 | Graphical desktop GUI |
| Web Frontend | HTML / CSS / JavaScript | Modern browser-based UI |

---

## 🗂 Project Structure

```
Tender Alert DSA/
│
├── TenderAlertSolution/        ← Open this in Visual Studio
│   └── TenderAlertComplete.sln
│
├── TenderAlertSystem/          ← Console Application
│   ├── Models/
│   │   ├── Tender.cs
│   │   ├── User.cs
│   │   └── Notification.cs
│   ├── DataStructures/
│   │   ├── CustomLinkedList.cs
│   │   ├── CustomHashTable.cs
│   │   ├── AVLTree.cs
│   │   ├── MinHeap.cs
│   │   ├── Trie.cs
│   │   └── CustomQueue.cs
│   ├── Services/
│   │   ├── TenderManager.cs
│   │   ├── UserManager.cs
│   │   ├── SearchManager.cs
│   │   ├── AlertManager.cs
│   │   ├── NotificationManager.cs
│   │   ├── DataStore.cs
│   │   └── SampleData.cs
│   └── Program.cs
│
├── TenderAlertSystemGUI/       ← WinForms Desktop App
│   ├── Forms/
│   │   ├── MainForm.cs
│   │   ├── DashboardPanel.cs
│   │   ├── TendersPanel.cs
│   │   ├── AddTenderPanel.cs
│   │   ├── SearchPanel.cs
│   │   ├── DeadlinesPanel.cs
│   │   ├── UsersPanel.cs
│   │   ├── NotificationsPanel.cs
│   │   ├── ColorPalette.cs
│   │   └── UIHelper.cs
│   └── (shared Models, DataStructures, Services)
│
└── TenderAlertWeb/             ← HTML/CSS/JS Web Frontend
    ├── index.html
    ├── style.css
    └── app.js
```

---

## 🧮 Data Structures Implemented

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

### Console App
```bash
cd TenderAlertSystem
dotnet run
```

### WinForms Desktop App
```bash
cd TenderAlertSystemGUI
dotnet run
```
Or open `TenderAlertSolution/TenderAlertComplete.sln` in **Visual Studio Community** and press **F5**.

### Web Frontend
Open `TenderAlertWeb/index.html` in any browser (Chrome, Edge, Firefox).

---

## ✅ Features

- Browse all 50 fictional government tenders
- Add, edit, delete tender records
- Search by ID (Hash Table), title prefix (Trie), date (AVL Tree), category, location
- View upcoming deadlines ordered by Min Heap
- Register users and manage category subscriptions
- Automatic notifications when matching tenders are added
- JSON data persistence between sessions

---

## 🔒 Security Notes

- No hardcoded credentials, API keys, or passwords anywhere in the codebase
- Local JSON files only — no external APIs or databases
- All input validated before processing
- `.gitignore` excludes local data files and build artifacts

---

## 👨‍💻 Developer

**Obaid U Ashfaq**
- GitHub: [github.com/bababutt934](https://github.com/bababutt934)

---

## 📚 Academic Context

This project was developed as a **Data Structures and Algorithms** semester project for a third-semester Software Engineering program. Every data structure is manually implemented without using built-in .NET collections as replacements.
