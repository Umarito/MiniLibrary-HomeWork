namespace Domain;
public interface IBookService
{
    public  void AddBook(Book book);
    public string? UpdateBook(int bookId,string? title)                           ;
    public string? DeleteBook(int bookId);
    public List<Book> GetAllBooks();
    public Book? GetBookById(int id);
}