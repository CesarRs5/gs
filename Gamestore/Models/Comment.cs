using System.Text.Json.Serialization;

namespace Gamestore.Models;

public class Comment
{
    public required Guid Id { get; set; }

    public required string Name { get; set; }

    public required string Body { get; set; }

    public Guid? ParentCommentId { get; set; }

    public required Guid GameId { get; set; }

    // Navigation properties
    [JsonIgnore]
    public Comment ParentComment { get; set; }

    public List<Comment>? ChildComments { get; set; }

    [JsonIgnore]
    public Game Game { get; set; }
}
