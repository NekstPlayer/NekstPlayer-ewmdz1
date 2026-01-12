using System.Collections.Generic;

public class User
{
    public string Id { get; }
    private string _name;
    private List<Book> _borrowedBooks;

    public User(string id, string name)
    {
        Id = id;
        _name = name;
        _borrowedBooks = new List<Book>();
    }

    public bool BorrowBook(Book book)
    {
        if (book == null || !book.IsAvailable)
            return false;

        _borrowedBooks.Add(book);
        book.SetAvailability(false);
        return true;
    }

    public bool ReturnBook(Book book)
    {
        if (!_borrowedBooks.Contains(book))
            return false;

        _borrowedBooks.Remove(book);
        book.SetAvailability(true);
        return true;
    }

    public List<Book> BorrowedBooks => _borrowedBooks;
}