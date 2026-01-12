using System.Collections.Generic;

public class Library
{
    private List<Book> _books;
    private List<User> _users;

    public LoanManager LoanManager { get; }
    public SearchEngine SearchEngine { get; }

    public Library(LoanManager loanManager, SearchEngine searchEngine)
    {
        _books = new List<Book>();
        _users = new List<User>();
        LoanManager = loanManager;
        SearchEngine = searchEngine;
    }

    public void AddBook(Book book)
    {
        _books.Add(book);
    }

    public void RemoveBook(Book book)
    {
        _books.Remove(book);
    }

    public void RegisterUser(User user)
    {
        _users.Add(user);
    }

    public List<Book> Books => _books;
    public List<User> Users => _users;
}