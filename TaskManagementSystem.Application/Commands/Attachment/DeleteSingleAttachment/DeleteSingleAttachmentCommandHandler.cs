namespace TaskManagementSystem.Application.Commands.Attachment.DeleteSingleAttachment;

internal sealed class DeleteSingleAttachmentCommandHandler(IAttachmentService attachmentService)
    : ICommandHandler<DeleteSingleAttachmentCommand>
{
    public async Task Handle(DeleteSingleAttachmentCommand request, CancellationToken cancellationToken)
    {
        await attachmentService.DeleteRangeAsync([request.Id], request.UserId ?? 0, cancellationToken);
    }
}
