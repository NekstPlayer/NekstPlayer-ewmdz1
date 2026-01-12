public class Book
{
    public string Id { get; }
    public string Isbn { get; }

    private string _title;
    private string _author;
    private int _publicationYear;
    private bool _isAvailable;

    public Book(string id, string title, string author, string isbn, int publicationYear)
    {
        Id = id;
        Isbn = isbn;
        _title = title;
        _author = author;
        _publicationYear = publicationYear;
        _isAvailable = true;
    }

    public bool IsAvailable => _isAvailable;

    public void SetAvailability(bool value)
    {
        _isAvailable = value;
    }

    public string GetInfo()
    {
        return $"{_title} by {_author}, {_publicationYear} (ISBN: {Isbn})";
    }

    public string Title => _title;
    public string Author => _author;
}