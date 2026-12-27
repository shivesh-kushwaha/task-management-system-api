using Microsoft.AspNetCore.Http;

namespace TaskManagementSystem.Application.Commands.Attachment.UploadMultipleAttachment;

public class UploadMultipleAttachmentCommand: BaseRequest, ICommand
{
    public List<IFormFile> Files { get; set; } = [];
    public TypeEnum Type { get; set; }
    public int TypeId { get; set; }
}
