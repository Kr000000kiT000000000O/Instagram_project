namespace JsonSeedingDatasetsExam.DTOs;

public class FollowerDto
{
    public required string Id { get; set; }
    public required string FollowerId { get; set; }
    public required string FollowingId { get; set; }
    public DateTime CreatedAt { get; set; }
}
