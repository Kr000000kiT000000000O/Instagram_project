namespace JsonSeedingDatasetsExam.DTOs;

public class MessageDto
{
    public required string Id { get; set; }
    public required string SenderId { get; set; }
    public required string ReceiverId { get; set; }
    public required string Content { get; set; }
    public DateTime CreatedAt { get; set; }
    public bool Read { get; set; }
}
