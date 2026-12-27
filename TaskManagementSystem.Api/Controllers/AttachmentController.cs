using TaskManagementSystem.Application.Commands.Attachment.UploadMultipleAttachment;
using TaskManagementSystem.Application.Commands.Attachment.UploadSingleAttachment;
using TaskManagementSystem.Core.Enums;

namespace TaskManagementSystem.Api.Controllers;

[ApiController]
[Route("[controller]")]
public sealed class AttachmentController(IMediator mediator) : BaseController
{
    [HttpPost("upload-single")]
    public async Task<IActionResult> UploadSingle(
        [FromForm] TypeEnum type,
        [FromForm] int typeId,
        [FromForm] IFormFile file)
    {
        await mediator.Send(new UploadSingleAttachmentCommand { File = file, Type = type, TypeId = typeId });
        return Ok();
    }

    [HttpPost("upload-multiple")]
    public async Task<IActionResult> UploadMultiple(
        [FromForm] TypeEnum type,
        [FromForm] int typeId,
        [FromForm] List<IFormFile> files)
    {
        await mediator.Send(new UploadMultipleAttachmentCommand { Files = files, Type = type, TypeId = typeId });
        return Ok();
    }
}
