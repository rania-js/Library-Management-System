// ================================================================
//  Book.fs  -  Person 1
//  Definition of Book and Loan, the Map used for storage,
//  and the small shared helpers used by the other files.
//
//  Immutable data only: Record + Discriminated Union + Map.
// ================================================================
module Types

open System

/// A loan = the information recorded when a book is borrowed.
type Loan = { BorrowDate: DateTime }

/// A book is either Available, or Borrowed (with its Loan).
type BookStatus =
    | Available
    | Borrowed of Loan

/// Immutable record describing one book.
type Book =
    { Id: int
      Title: string
      Author: string
      Genre: string
      Status: BookStatus }

/// Storage method: a Map from book Id to Book.
type Library = Map<int, Book>

/// Everything the application "remembers" (also immutable).
type AppState =
    { Books: Library
      Filter: string }   // current search text, "" means show all

// ---------------------- shared helpers ----------------------

/// Trim a string (and treat null as empty).
let clean (s: string) : string =
    if isNull s then "" else s.Trim()

/// Next free Id for a new book.
let nextId (library: Library) : int =
    library |> Map.toSeq |> Seq.map fst |> Seq.fold max 0 |> (+) 1

let isAvailable (book: Book) : bool =
    match book.Status with
    | Available -> true
    | Borrowed _ -> false

/// All books as a list ordered by Id.
let allBooks (library: Library) : Book list =
    library |> Map.toList |> List.map snd

/// Generic update: find a book, transform it with the given function
/// (a first-class function) and return a NEW library.
let updateBook
    (id: int)
    (transform: Book -> Result<Book, string>)
    (library: Library)
    : Result<Library, string> =
    match Map.tryFind id library with
    | None -> Error "Book not found."
    | Some book ->
        transform book
        |> Result.map (fun updated -> Map.add id updated library)

// ---------------------- sample data ----------------------

let seedLibrary : Library =
    [ (1, "Clean Code", "Robert C. Martin", "Programming", Available)
      (2, "The Pragmatic Programmer", "Andrew Hunt", "Programming", Available)
      (3, "Introduction to Algorithms", "Thomas H. Cormen", "Computer Science",
       Borrowed { BorrowDate = DateTime.Today.AddDays(-3.0) })
      (4, "Artificial Intelligence: A Modern Approach", "Stuart Russell", "Artificial Intelligence", Available)
      (5, "Real World Functional Programming", "Tomas Petricek", "Functional Programming", Available)
      (6, "Atomic Habits", "James Clear", "Self-Development", Available) ]
    |> List.map (fun (id, title, author, genre, status) ->
        id,
        { Id = id
          Title = title
          Author = author
          Genre = genre
          Status = status })
    |> Map.ofList
