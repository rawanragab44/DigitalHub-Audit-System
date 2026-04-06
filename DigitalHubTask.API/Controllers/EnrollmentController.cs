using DigitalHub.Application.Features.Enrollments.Commands;
using MediatR;
using Microsoft.AspNetCore.Mvc;

namespace DigitalHub.API.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class EnrollmentController : ControllerBase
    {
        private readonly IMediator _mediator;
        public EnrollmentController(IMediator mediator)
        {
            _mediator = mediator;
        }

        [HttpPost]
        public async Task<IActionResult> Enroll([FromBody] CreateEnrollmentCommand command)
        {
            var result = await _mediator.Send(command);
            return Ok(new { EnrollmentId = result, Message = "Enrollment successful, Audit is being processed in background." });
        }
    }
}
