using Domain;
using Infrastructure;
namespace lesson5;
class Program
{
    static void Main(string[] args)
    {
        ApplicationDB_ context  = new ApplicationDB_();
        AuthorService authorService = new AuthorService(context);
        BookService bookService = new BookService(context);
        GenreService genreService = new GenreService(context);
        while(true){
        System.Console.WriteLine(@"Choose an operation: ");
        System.Console.WriteLine(@"
1 - Add author
2 - Update author's description
3 - Delete an author
4 - Get all authors
5 - Get author by id
6 - Add book
7 - Update book's title
8 - Delete a book
9 - Get all books
10 - Get book by id
11 - Add Genre
12 - Update genre's name
13 - Delete a genre
14 - Get all genres
15 - Get genre by id
16 - Exit");
        string? a = Console.ReadLine();
        switch (a)
        {
            
            case "1":
            System.Console.WriteLine("Enter author's Fullname:");
            string? name = Console.ReadLine();
            System.Console.WriteLine("Enter author's biography(description):");
            string? des = Console.ReadLine();
            System.Console.WriteLine("Enter author's birth year:");
            int b_y = Convert.ToInt32(Console.ReadLine());
            Author author = new Author(){FullName = name,Description = des,BirthYear = b_y};
            authorService.AddAuthor(author);
            break;

            case "2":
            System.Console.WriteLine("Enter id of which author's description you want to update:");
            int id = Convert.ToInt32(Console.ReadLine());
            System.Console.WriteLine("Enter new description:");
            string? des2 = Console.ReadLine();
            authorService.UpdateAuthor(id,des2);
            break;

            case "3":
            System.Console.WriteLine("Enter id of author you want to delete:");
            int id2 = Convert.ToInt32(Console.ReadLine());
            authorService.DeleteAUthor(id2);
            break;

            case "4":
            var o = authorService.GetAllAuthors();
            foreach (var item in o)
            {
                System.Console.WriteLine($@"
                -----------------------------
                Id: {item.Id}
                Full Name: {item.FullName}
                Biography(description): {item.Description}
                Birth Year: {item.BirthYear}
                Created at: {item.Created_at}
                ----------------------------");
            }
            break;

            case "5":
            System.Console.WriteLine("Enter id of which author you want to see:");
            int id3 = Convert.ToInt32(Console.ReadLine());
            authorService.GetAuthorById(id3);
            break;

            case "6":
            System.Console.WriteLine("Enter book's title:");
            string? title = Console.ReadLine();
            System.Console.WriteLine("Enter book's amount of pages:");
            int pages = Convert.ToInt32(Console.ReadLine());
            System.Console.WriteLine("Enter book's published year:");
            int p_y = Convert.ToInt32(Console.ReadLine());
            Book book = new Book(){Title = title,Pages = pages,PublishedYear = p_y};
            bookService.AddBook(book);
            break;

            case "7":
            System.Console.WriteLine("Enter id of which book's title you want to update:");
            int id4 = Convert.ToInt32(Console.ReadLine());
            System.Console.WriteLine("Enter new description:");
            string? title2 = Console.ReadLine();
            bookService.UpdateBook(id4,title2);
            break;

            case "8":
            System.Console.WriteLine("Enter id of book you want to delete:");
            int id5 = Convert.ToInt32(Console.ReadLine());
            bookService.DeleteBook(id5);
            break;

            case "9":
            var o2 = bookService.GetAllBooks();
            foreach (var item in o2)
            {
                System.Console.WriteLine($@"
                -----------------------------
                Id: {item.Id}
                Title: {item.Title}
                Amount of pages: {item.Pages}
                Published Year: {item.PublishedYear}
                Created at: {item.Created_at}
                ----------------------------");
            }
            break;

            case "10":
            System.Console.WriteLine("Enter id of which book you want to see:");
            int id6 = Convert.ToInt32(Console.ReadLine());
            bookService.GetBookById(id6);
            break;

            case "11":
            System.Console.WriteLine("Enter genre's name:");
            string? name2 = Console.ReadLine();
            Genre genre = new Genre(){Name = name2};
            genreService.AddGenre(genre);
            break;

            case "12":
            System.Console.WriteLine("Enter id of which genre's name you want to update:");
            int id7 = Convert.ToInt32(Console.ReadLine());
            System.Console.WriteLine("Enter new description:");
            string? name3 = Console.ReadLine();
            genreService.UpdateGenre(id7,name3);
            break;

            case "13":
            System.Console.WriteLine("Enter id of genre you want to delete:");
            int id8 = Convert.ToInt32(Console.ReadLine());
            genreService.DeleteGenre(id8);
            break;

            case "14":
            var o3 = genreService.GetAllGenres();
            foreach (var item in o3)
            {
                System.Console.WriteLine($@"
                -----------------------------
                Id: {item.Id}
                Title: {item.Name}
                Created at: {item.Created_at}
                ----------------------------");
            }
            break;

            case "15":
            System.Console.WriteLine("Enter id of which genre you want to see:");
            int id9 = Convert.ToInt32(Console.ReadLine());
            genreService.GetGenreById(id9);
            break;

            case "16":
            return;
            
        }
      }
    }
}