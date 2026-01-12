using System.Collections.Generic;

public interface ISearchable
{
    List<Book> SearchByTitle(string title);
    List<Book> SearchByAuthor(string author);
    Book SearchByISBN(string isbn);
    List<Book> SearchByKeyword(string keyword);
}