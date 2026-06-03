namespace BookLibrary.Entities;

public class Category
{
    public int Id { get; set; }
    public required string Name { get; init; }

    public string? Description { get; init; }

    public virtual ICollection<Book> Books {get; set;} = [];
}

Remember all the Rules i mentioned before and lets make a Layered Architecture Project with all the rules that are followed but make sure not to make it too much modular for now 
Take it slow as we are going from Console to 