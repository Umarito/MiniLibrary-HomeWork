namespace Domain;
public class Book : BaseEntity
{
    public string? Title{get;set;}
    public int PublishedYear{get;set;}
    public int Pages{get;set;}
}