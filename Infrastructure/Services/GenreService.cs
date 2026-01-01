using Domain;
using Npgsql;
using Dapper;
namespace Infrastructure;
public class GenreService(ApplicationDB_ context) : IGenreService
{
    public  void AddGenre(Genre genre)
    {
        string? query = "insert into genres(name) values(@name)";
        using var conn = context.Connection();
        conn.Open();
        conn.Execute(query,new{name = genre.Name});
    }
    public string? UpdateGenre(int GenreId,string? newName)                           
    {
        string? query = "update genres set name = @t where id=@id";
        using var conn = context.Connection();
        conn.Open();
        var res = conn.Execute(query,new{t = newName,id = GenreId});
        return res==0?"Genre was updated successfully":"Couldn't update genre";
    }
    public string? DeleteGenre(int GenreId)
    {
        string? query = "delete from genres where id=@id";
        using var conn = context.Connection();
        conn.Open();
        var res = conn.Execute(query,new{id = GenreId});
        return res==0?"Genre was deleted successfully":"Couldn't delete genre";
    }
    public List<Genre> GetAllGenres()
    {
        string? query = "select * from genres";
        using var conn = context.Connection();
        var res = conn.Query<Genre>(query);
        return res.ToList();
    }
    public Genre? GetGenreById(int id)
    {
        string? query = "select * from genres where id = @id";
        using var conn = context.Connection();
        return conn.QueryFirstOrDefault<Genre>(query,new{id = id});
    }
}