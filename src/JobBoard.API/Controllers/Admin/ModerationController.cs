using Microsoft.AspNetCore.Mvc;
using JobBoard.Application.Common.Interfaces;

namespace JobBoard.API.Controllers.Admin;

[ApiController]
[Route("api/admin/moderation")]
public class ModerationController : ControllerBase
{
    private readonly IUnitOfWork _uow;
    private readonly JobBoard.Application.Common.Services.INotificationService _notify;

    public ModerationController(IUnitOfWork uow, JobBoard.Application.Common.Services.INotificationService notify)
    {
        _uow = uow;
        _notify = notify;
    }

    [HttpGet("queue")]
    public IActionResult GetQueue()
    {
        // For in-memory implementation, we can't query easily; return empty placeholder
        return Ok(new { Items = Array.Empty<object>() });
    }

    [HttpPost("flags/{id}/resolve")]
    public async Task<IActionResult> ResolveFlag(Guid id, [FromQuery] bool approve = false)
    {
        // Placeholder: mark resolved in-memory if exists
        return Ok();
    }
}
