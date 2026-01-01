using Npgsql;

namespace Infrastructure;
public class ApplicationDB_
{
    public readonly string? connString = "Host=localhost;Port=5432;Database=Second_lesson4;Username=postgres;Password=1234;";
    public NpgsqlConnection Connection() => new NpgsqlConnection(connString);
}