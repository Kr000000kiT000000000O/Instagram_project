namespace JsonSeedingDatasetsExam.Models;

public class Follower
{
    public required string Id { get; set; }
    public required string FollowerId { get; set; }
    public required string FollowingId { get; set; }
    public DateTime CreatedAt { get; set; }

    public required User FollowerUser { get; set; }
    public required User FollowingUser { get; set; }
}
