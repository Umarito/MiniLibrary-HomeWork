using Domain;
using Npgsql;
using Dapper;
namespace Infrastructure;
public class BookService(ApplicationDB_ context) : IBookService
{
    public  void AddBook(Book book)
    {
        string? query = "insert into books(title,pages,published_year) values(@title,@pages,@p_y)";
        using var conn = context.Connection();
        conn.Open();
        conn.Execute(query,new{title = book.Title,pages = book.Pages,p_y = book.PublishedYear});
    }
    public string? UpdateBook(int bookId,string? title)                           
    {
        string? query = "update books set title = @t where id=@id";
        using var conn = context.Connection();
        conn.Open();
        var res = conn.Execute(query,new{t = title,id = bookId});
        return res==0?"Book was updated successfully":"Couldn't update book";
    }
    public string? DeleteBook(int bookId)
    {
        string? query = "delete from books where id=@id";
        using var conn = context.Connection();
        conn.Open();
        var res = conn.Execute(query,new{id = bookId});
        return res==0?"Book was deleted successfully":"Couldn't delete book";
    }
    public List<Book> GetAllBooks()
    {
        string? query = "select * from books";
        using var conn = context.Connection();
        var res = conn.Query<Book>(query);
        return res.ToList();
    }
    public Book? GetBookById(int id)
    {
        string? query = "select * from books where id = @id";
        using var conn = context.Connection();
        return conn.QueryFirstOrDefault<Book>(query,new{id = id});
    }
}