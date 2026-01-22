namespace JsonSeedingDatasetsExam.Models;

public class Post
{
    public required string Id { get; set; }
    public required string UserId { get; set; }
    public required string Content { get; set; }
    public required string Image { get; set; }
    public DateTime CreatedAt { get; set; }

    public required User User { get; set; }
}
