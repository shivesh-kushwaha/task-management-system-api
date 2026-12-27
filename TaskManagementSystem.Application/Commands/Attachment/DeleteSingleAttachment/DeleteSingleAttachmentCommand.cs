namespace TaskManagementSystem.Application.Commands.Attachment.DeleteSingleAttachment;

public class DeleteSingleAttachmentCommand : BaseRequest, ICommand
{
    public int Id { get; set; }
}
