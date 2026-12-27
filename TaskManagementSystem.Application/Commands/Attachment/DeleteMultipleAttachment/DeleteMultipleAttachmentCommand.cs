namespace TaskManagementSystem.Application.Commands.Attachment.DeleteMultipleAttachment;

public class DeleteMultipleAttachmentCommand : BaseRequest, ICommand
{
    public List<int> Ids { get; set; } = [];
}
