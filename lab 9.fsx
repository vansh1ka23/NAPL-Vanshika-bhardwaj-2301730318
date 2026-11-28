#r "nuget: Microsoft.Data.Sqlite"
open System
open System.IO
open Microsoft.Data.Sqlite

type Status =
    | Available
    | Borrowed of string         

type Book = { Id: int; Title: string; Author: string; Year: int; Status: Status }


let describe b =    
    match b.Status with
    | Available   -> sprintf "%s by %s (%d) - available" b.Title b.Author b.Year
    | Borrowed who -> sprintf "%s by %s (%d) - borrowed by %s" b.Title b.Author b.Year who

let isAvailable b = match b.Status with Available -> true | _ -> false


let cs = "Data Source=library.db"

let borrowerValue s =
    match s with
    | Available -> box DBNull.Value
    | Borrowed who -> box who


let execute (sql: string) (ps: (string * obj) list) = async {
    use conn = new SqliteConnection(cs)
    do! conn.OpenAsync() |> Async.AwaitTask
    use cmd = conn.CreateCommand()
    cmd.CommandText <- sql
    for (k, v) in ps do cmd.Parameters.AddWithValue(k, v) |> ignore
    return! cmd.ExecuteNonQueryAsync() |> Async.AwaitTask
}

let addBook b =
    execute "INSERT INTO Books (Title, Author, Year, Borrower) VALUES ($t, $a, $y, $b)"
            [ "$t", box b.Title; "$a", box b.Author; "$y", box b.Year; "$b", borrowerValue b.Status ]

let getAll () = async {
    use conn = new SqliteConnection(cs)
    do! conn.OpenAsync() |> Async.AwaitTask
    use cmd = conn.CreateCommand()
    cmd.CommandText <- "SELECT Id, Title, Author, Year, Borrower FROM Books"
    use! r = cmd.ExecuteReaderAsync() |> Async.AwaitTask
    let books = ResizeArray<Book>()
    while r.Read() do
        books.Add { Id = r.GetInt32 0
                    Title = r.GetString 1
                    Author = r.GetString 2
                    Year = r.GetInt32 3
                    Status = if r.IsDBNull 4 then Available else Borrowed(r.GetString 4) }
    return List.ofSeq books
}


let updateStatus id status =
    execute "UPDATE Books SET Borrower = $b WHERE Id = $id"
            [ "$b", borrowerValue status; "$id", box id ]

// DELETE
let deleteBook id = execute "DELETE FROM Books WHERE Id = $id" [ "$id", box id ]


let main = async {
    if File.Exists "library.db" then File.Delete "library.db"
    do! execute "CREATE TABLE Books (Id INTEGER PRIMARY KEY AUTOINCREMENT, Title TEXT, Author TEXT, Year INTEGER, Borrower TEXT)" [] |> Async.Ignore

    
    let seed =
        [ { Id = 0; Title = "Expert F#";        Author = "Don Syme";       Year = 2007; Status = Available }
          { Id = 0; Title = "Sapiens";          Author = "Y. N. Harari";   Year = 2011; Status = Borrowed "Ravi" }
          { Id = 0; Title = "1984";             Author = "George Orwell";  Year = 1949; Status = Available } ]
    for b in seed do do! addBook b |> Async.Ignore

    
    let! books = getAll ()
    printfn "--- All books ---"
    books |> List.map describe |> List.iter (printfn "%s")

    printfn "\n--- Available titles (filter + map) ---"
    books |> List.filter isAvailable |> List.map (fun b -> b.Title) |> List.iter (printfn "%s")


    do! updateStatus 1 (Borrowed "Asha") |> Async.Ignore

    do! deleteBook 3 |> Async.Ignore

    let! after = getAll ()
    printfn "\n--- After update & delete ---"
    after |> List.map describe |> List.iter (printfn "%s")
}

Async.RunSynchronously main