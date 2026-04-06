using DigitalHub.Application.Features.Enrollments.Events;
using DigitalHub.Application.Interfaces.IRepository;
using DigitalHub.Domain.Entities;
using FluentValidation; // أضف this using
using MediatR;

namespace DigitalHub.Application.Features.Enrollments.Commands;

public class CreateEnrollmentCommandHandler : IRequestHandler<CreateEnrollmentCommand, int>
{
    private readonly IGenericRepository<Enrollment> _enrollmentRepository;
    private readonly IGenericRepository<Course> _courseRepository;
    private readonly IGenericRepository<User> _userRepository;
    private readonly IMediator _mediator;
    private readonly IValidator<CreateEnrollmentCommand> _validator; 

    public CreateEnrollmentCommandHandler(IGenericRepository<Enrollment> enrollmentRepository,IMediator mediator,
        IGenericRepository<Course> courseRepository,IGenericRepository<User> userRepository,
        IValidator<CreateEnrollmentCommand> validator)
    {
        _enrollmentRepository = enrollmentRepository;
        _mediator = mediator;
        _courseRepository = courseRepository;
        _userRepository = userRepository;
        _validator = validator; 
    }

    public async Task<int> Handle(CreateEnrollmentCommand request, CancellationToken cancellationToken)
    {
        var validationResult = await _validator.ValidateAsync(request, cancellationToken);

        if (!validationResult.IsValid)
        {
            var errors = string.Join(", ", validationResult.Errors.Select(e => e.ErrorMessage));
            throw new ValidationException(errors);
        }

        var exists = await _enrollmentRepository.ExistsAsync(e => e.UserId == request.UserId && e.CourseId == request.CourseId);

        if (exists)
            throw new Exception("User is already enrolled in this course.");

        if (!await _courseRepository.ExistsAsync(e => e.Id == request.CourseId))
            throw new Exception($"Course with Id {request.CourseId} does not exist.");

        if (!await _userRepository.ExistsAsync(u => u.Id == request.UserId))
            throw new Exception($"User with Id {request.UserId} does not exist.");

        var enrollment = new Enrollment
        {
            UserId = request.UserId,
            CourseId = request.CourseId,
            EnrolledAt = DateTime.UtcNow
        };

        await _enrollmentRepository.AddAsync(enrollment);
        await _enrollmentRepository.SaveChangesAsync();

        var auditEvent = new EnrollmentCreatedEvent(
            enrollment.UserId,
            "EnrollCourse",
            "Enrollment",
            enrollment.Id.ToString(),
            DateTime.UtcNow,
            $"User {enrollment.UserId} enrolled in course {enrollment.CourseId}"
        );

        await _mediator.Publish(auditEvent, cancellationToken);

        return enrollment.Id;
    }
}