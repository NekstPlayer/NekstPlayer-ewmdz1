public class LoanManager : ILoanManagement
{
    public bool BorrowBook(User user, Book book)
    {
        return user.BorrowBook(book);
    }

    public bool ReturnBook(Book book)
    {
        if (book == null)
            return false;

        book.SetAvailability(true);
        return true;
    }

    public bool CheckAvailability(Book book)
    {
        return book != null && book.IsAvailable;
    }
}