namespace TaskManagementSystem.Application.Commands.Attachment.UploadMultipleAttachment;

internal sealed class UploadMultipleAttachmentCommandHandler(IAttachmentService attachmentService, IUnitOfWork unitOfWork)
    : ICommandHandler<UploadMultipleAttachmentCommand>
{
    public async Task Handle(UploadMultipleAttachmentCommand request, CancellationToken cancellationToken)
    {
        if (request.UserId is null)
            throw new InvalidOperationException("User is unauthorized");

        foreach (var file in request.Files)
            await attachmentService.UploadAsync(file, request.Type, request.TypeId, request.UserId.Value, cancellationToken);

        await unitOfWork.SaveChangesAsync(cancellationToken);
    }
}
