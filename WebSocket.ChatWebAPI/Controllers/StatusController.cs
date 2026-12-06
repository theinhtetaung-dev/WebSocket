using Microsoft.AspNetCore.Mvc;

namespace WebSocket.ChatWebAPI.Controllers;

[ApiController]
[Route("")]
public sealed class StatusController : ControllerBase
{
    [HttpGet]
    public ActionResult<string> GetStatus()
    {
        return Ok("SignalR chat server is running.");
    }
}
