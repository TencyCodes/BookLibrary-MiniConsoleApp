namespace BookLibrary.Entities;

public class Book
{
    public int Id { get; set; }
    public required string Title { get; init; }
    public required string ISBN { get; init; }
    public required int Pages { get; init; }
    public required DateTime PublishedOn { get; init; }
    public required int AuthorId { get; init; }
    public Author? Author { get; init; }
    public required int CategoryId { get; init; }
    public virtual Category? Category { get; init; }
    

}
