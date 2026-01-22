namespace JsonSeedingDatasetsExam.DTOs;

public class FollowerDetailDto
{
    public required string Id { get; set; }
    public required string FollowerId { get; set; }
    public required string FollowingId { get; set; }
    public DateTime CreatedAt { get; set; }
    public required UserDto FollowerUser { get; set; }
    public required UserDto FollowingUser { get; set; }
}
