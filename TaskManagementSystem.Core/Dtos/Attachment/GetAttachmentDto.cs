// Get by any repository and can be used globally.

namespace TaskManagementSystem.Core.Dtos.Attachment;

public sealed class GetAttachmentDto
{
    public int Id { get; set; }
    public string FileName { get; set; } = null!;
    public string OriginalFileName { get; set; } = null!;
    public string FilePath { get; set; } = null!;
}
