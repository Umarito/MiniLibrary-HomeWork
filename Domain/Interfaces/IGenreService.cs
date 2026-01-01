namespace Domain;
public interface IGenreService
{
    public  void AddGenre(Genre genre);
    public string? UpdateGenre(int GenreId,string? newName);
    public string? DeleteGenre(int GenreId);
    public List<Genre> GetAllGenres();
    public Genre? GetGenreById(int id);
}