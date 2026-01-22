namespace JsonSeedingDatasetsExam.DTOs;

public class PostDetailDto
{
    public required string Id { get; set; }
    public required string UserId { get; set; }
    public required string Content { get; set; }
    public required string Image { get; set; }
    public DateTime CreatedAt { get; set; }
    public required UserDto User { get; set; }
}
