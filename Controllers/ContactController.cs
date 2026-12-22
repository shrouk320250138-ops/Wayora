using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.RateLimiting;
using Wayora.Dtos;
using Wayora.Services;
using Wayora.Validation;

namespace Wayora.Controllers;

/// <summary>
/// POST api/contact (fields: name, email, message).
/// Validates on the server, saves the message, and answers with JSON (AJAX)
/// or redirects back to contact.html when the form was sent without JavaScript.
/// </summary>
[ApiController]
[Route("api/contact")]
public class ContactController : ControllerBase
{
    private readonly WayoraRepository _repo;

    public ContactController(WayoraRepository repo)
    {
        _repo = repo;
    }

    private bool IsAjax => Request.Headers["X-Requested-With"] == "XMLHttpRequest";

    [HttpPost]
    [Consumes("application/x-www-form-urlencoded", "multipart/form-data")]
    [EnableRateLimiting("contact")]
    public async Task<IActionResult> Send([FromForm] ContactForm form)
    {
        // spam trap: real visitors never fill the hidden "website" field
        if (!string.IsNullOrEmpty(form.Website))
        {
            return Answer(200, new { success = true, message = "Thank you! Your message was sent." }, "ok");
        }

        var errors = ContactValidator.Validate(form);
        if (errors.Count > 0)
        {
            return Answer(422, new { success = false, error = "Please fix the highlighted fields.", errors }, "error");
        }

        await _repo.SaveMessageAsync(form);
        return Answer(200, new
        {
            success = true,
            message = $"Thank you, {form.Name}! Your message was sent. We will get back to you soon.",
        }, "ok");
    }

    /// <summary>JSON for AJAX; a redirect for a normal form post.</summary>
    private IActionResult Answer(int status, object body, string state)
    {
        if (IsAjax)
        {
            return StatusCode(status, body);
        }
        return Redirect("/contact.html?status=" + state);
    }
}
