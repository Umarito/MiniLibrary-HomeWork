using Domain;
using Dapper;
using Npgsql;
namespace Infrastructure;
public class AuthorService(ApplicationDB_ context) : IAuthorService
{
    public  void AddAuthor(Author author)
    {
        string? query = "insert into authors(fullname,description,birth_year) values(@name,@des,@b_y)";
        using var conn = context.Connection();
        conn.Open();
        conn.Execute(query,new{name = author.FullName,des = author.Description,b_y = author.BirthYear});
    }
    public string? UpdateAuthor(int authorId,string? newDes)                           
    {
        string? query = "update authors set description = @des where id=@id";
        using var conn = context.Connection();
        conn.Open();
        var res = conn.Execute(query,new{des = newDes,id = authorId});
        return res==0?"Author was updated successfully":"Couldn't update author";
    }
    public string? DeleteAUthor(int authorId)
    {
        string? query = "delete from books where id=@id";
        using var conn = context.Connection();
        conn.Open();
        var res = conn.Execute(query,new{id = authorId});
        return res==0?"Author was deleted successfully":"Couldn't delete author";
    }
    public List<Author> GetAllAuthors()
    {
        string? query = "select * from authors";
        using var conn = context.Connection();
        var res = conn.Query<Author>(query);
        return res.ToList();
    }
    public Author? GetAuthorById(int id)
    {
        string? query = "select * from authors where id = @id";
        using var conn = context.Connection();
        return conn.QueryFirstOrDefault<Author>(query,new{id = id});
    }
}