namespace JsonSeedingDatasetsExam.DTOs;

public class UserDetailDto
{
    public required string Id { get; set; }
    public required string Username { get; set; }
    public required string Email { get; set; }
    public required string Avatar { get; set; }
    public required string Bio { get; set; }
    public DateTime CreatedAt { get; set; }
    public int PostCount { get; set; }
    public int FollowerCount { get; set; }
    public int FollowingCount { get; set; }
}
