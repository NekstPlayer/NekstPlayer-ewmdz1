public interface ILoanManagement
{
    bool BorrowBook(User user, Book book);
    bool ReturnBook(Book book);
    bool CheckAvailability(Book book);
}