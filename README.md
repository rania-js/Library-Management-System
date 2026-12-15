#  Library Management System

A desktop application for managing a small library, built with **F#** and **Windows Forms**. It lets you add, search, borrow, return and delete books, and it saves everything to a local file so your data is still there the next time you open the app.

The project is written in a **functional style**: immutable records, discriminated unions, `Map` for storage, and `Result` for error handling. The only mutable value in the whole app is a single reference cell in the GUI that holds the current (immutable) state.

---

##  Features

- **Add books** with title, author and genre (all required, duplicates blocked)
- **Search** by title, author, genre, status (`Available` / `Borrowed`) or book ID. The search is case-insensitive and matches partial text
- **Borrow** a book (records the borrow date; a book can't be borrowed twice)
- **Return** a borrowed book
- **Delete** a book (with a confirmation dialog; borrowed books can't be deleted)
- **Live counters** for total, available and borrowed books
- **Colour-coded rows**: green for available, red for borrowed
- **Auto-save / auto-load** to `library_data.txt`
- **Sample data**: six books are loaded the first time you run the app

---

##  Requirements

| Requirement | Details |
|---|---|
| OS | Windows (uses Windows Forms) |
| SDK | [.NET SDK 10](https://dotnet.microsoft.com/download) (`net10.0-windows`) |

---

##  Getting Started

```bash
# 1. Go to the project folder
cd LibraryManagementSystem

# 2. Build
dotnet build

# 3. Run
dotnet run
```

You can also open the `.fsproj` in **Visual Studio** or **JetBrains Rider** and press **Run**.

---

##  How to Use

| Action | Steps |
|---|---|
| **Add a book** | Fill in *Title*, *Author* and *Genre* in the left panel, then click **Add Book** |
| **Search** | Type in the search box and press **Enter** or click **Search**. Click **Show All** to reset |
| **Borrow** | Select a book in the list, then click **Borrow** (today's date is recorded) |
| **Return** | Select a borrowed book, then click **Return** |
| **Delete** | Select an available book, click **Delete**, and confirm |

Messages about the result of every action appear in the status bar at the bottom of the window.

---

##  Project Structure

```
LibraryManagementSystem/
├── Book.fs          # Types (Book, Loan, BookStatus, Library, AppState), helpers, seed data
├── AddBook.fs       # addBook: validation + duplicate check
├── SearchBook.fs    # search: filter books by text
├── BorrowBook.fs    # borrowBook: mark a book as borrowed
├── ReturnBook.fs    # returnBook: mark a book as available again
├── DeleteBook.fs    # deleteBook: remove a book (if not borrowed)
├── DisplayBooks.fs  # display helpers + save/load to file
├── GUI.fs           # Windows Forms UI and event wiring
├── Program.fs       # Entry point
└── LibraryManagementSystem.fsproj
```

Files are compiled in the order listed in the `.fsproj`, so each module only depends on the ones above it.

---

##  Design Overview

### Data model (`Book.fs`)

```fsharp
type Loan = { BorrowDate: DateTime }

type BookStatus =
    | Available
    | Borrowed of Loan

type Book =
    { Id: int; Title: string; Author: string; Genre: string; Status: BookStatus }

type Library  = Map<int, Book>               // Id -> Book
type AppState = { Books: Library; Filter: string }
```

### Logic functions

Every operation is a **pure function** that takes the current library and returns a **new** one, or an error message:

```fsharp
addBook    : string -> string -> string -> Library -> Result<Library, string>
borrowBook : int -> DateTime -> Library -> Result<Library, string>
returnBook : int -> Library -> Result<Library, string>
deleteBook : int -> Library -> Result<Library, string>
search     : string -> Library -> Book list
```

The GUI runs them through a single `apply` function: on `Ok` it replaces the state, saves the file and refreshes the screen; on `Error` it shows the message.

### Validation rules

- Title, author and genre cannot be empty
- A book with the same title **and** author (case-insensitive) can't be added twice
- A borrowed book can't be borrowed again
- A book that isn't borrowed can't be returned
- A borrowed book can't be deleted

---

##  Data Storage

Books are stored in a tab-separated text file named **`library_data.txt`**, created next to the executable (inside `bin/.../` when running from source).

Format (one book per line):

```
<Id>	<Title>	<Author>	<Genre>	<Available|Borrowed>	<yyyy-MM-dd or ->
```

- Damaged lines are skipped when loading
- If the file is missing or has no valid lines, the sample data is loaded
- To reset the app to the sample data, close it and delete `library_data.txt`

> **Note:** because fields are separated by tabs, avoid typing tab characters into the text boxes.

---

##  Team

| Member | Responsibility |
|---|---|
| Mohamed Khalid | `Book.fs` |
| Hania Zaher | `AddBook.fs` |
| Noha Ahmed | `SearchBook.fs` |
| Rania Ahmed | `BorrowBook.fs` & `DeleteBook.fs` |
| Samir Ahmed | `ReturnBook.fs` |
| Rawan Ahmed | `DisplayBooks.fs` |
| Amira Hassan | `GUI.fs` & `Program.fs` |


