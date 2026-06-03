namespace BookLibrary.Entities;

public class Author
{  
    public int Id{ get; set; }
    public required string FirstName { get; init; } 
    public required string LastName { get; init; }
    public DateTime? BirthDate { get; init; }
    public string? Bio { get; init; }
    public virtual ICollection<Book> Books{ get; set; } = [];
}
