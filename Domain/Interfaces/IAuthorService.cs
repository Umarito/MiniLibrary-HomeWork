namespace Domain;
public interface IAuthorService
{
    public  void AddAuthor(Author author);
    public string? UpdateAuthor(int authorId,string? newDes)                           ;
    public string? DeleteAUthor(int authorId);
    public List<Author> GetAllAuthors();
    public Author? GetAuthorById(int id);
}