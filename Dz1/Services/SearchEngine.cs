using System.Collections.Generic;
using System.Linq;

public class SearchEngine : ISearchable
{
    private List<Book> _books;

    public SearchEngine(List<Book> books)
    {
        _books = books;
    }

    public List<Book> SearchByTitle(string title)
    {
        return _books.Where(b => b.Title.Contains(title)).ToList();
    }

    public List<Book> SearchByAuthor(string author)
    {
        return _books.Where(b => b.Author.Contains(author)).ToList();
    }

    public Book SearchByISBN(string isbn)
    {
        return _books.FirstOrDefault(b => b.Isbn == isbn);
    }

    public List<Book> SearchByKeyword(string keyword)
    {
        return _books.Where(b =>
            b.Title.Contains(keyword) || b.Author.Contains(keyword))
            .ToList();
    }
}