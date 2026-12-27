namespace TaskManagementSystem.Application.Commands.Attachment.DeleteMultipleAttachment
{
    internal class DeleteMultipleAttachmentCommandHandler(IAttachmentService attachmentService)
        : ICommandHandler<DeleteMultipleAttachmentCommand>
    {
        public async Task Handle(DeleteMultipleAttachmentCommand request, CancellationToken cancellationToken)
        {
            await attachmentService.DeleteRangeAsync(request.Ids, request.UserId ?? 0, cancellationToken);
        }
    }
}
