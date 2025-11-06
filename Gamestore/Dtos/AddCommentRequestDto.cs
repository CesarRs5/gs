namespace Gamestore.Dtos;

public class AddCommentRequestDto
{
    public required CommentDto Comment { get; set; }

    public Guid? ParentId { get; set; }

    public string? Action { get; set; }
}
