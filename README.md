# DigitalHub Audit System

## Project Overview
This project implements an **Event-Driven Audit System** using **ASP.NET Core Web API**, following **Clean Architecture** and **CQRS** patterns.

## Architecture
The solution is divided into four layers:
1.  **Domain**: Contains Entities (User, Course, Enrollment, AuditLog) and BaseEntity.
2.  **Application**: Contains CQRS (Commands/Queries), MediatR Notifications, DTOs, and Interfaces.
3.  **Infrastructure**: Contains EF Core DbContext, Repositories, and Background Services for Audit Logging.
4.  **API**: The entry point of the application with Controllers and Middlewares.

## How the Audit System Works
1.  When a user enrolls in a course via the `EnrollmentController`, a `CreateEnrollmentCommand` is sent.
2.  The `CreateEnrollmentCommandHandler` saves the enrollment to the database and publishes an `EnrollmentCreatedEvent`.
3.  The `AuditLogHandler` (MediatR NotificationHandler) receives the event and enqueues the audit data into an in-memory `AuditQueue`.
4.  A `BackgroundService` (`AuditBackgroundWorker`) continuously monitors the queue and persists the audit logs to the database asynchronously, ensuring the API response is not delayed.

## Steps to Run Locally
1.  **Database Configuration**: Update the `DefaultConnection` string in `DigitalHubTask.API/appsettings.json` with your SQL Server connection details.
2.  **Apply Migrations**: Run the following command in the Package Manager Console:
    ```bash
    Update-Database -Project DigitalHub.Infrastructure -StartupProject DigitalHubTask.API
    ```
3.  **Run the Project**: Set `DigitalHubTask.API` as the startup project and run it.
4.  **Test via Swagger**: Use the `/api/Users` and `/api/Courses` endpoints to create users and courses for testing. Then, use `/api/Enrollment` endpoint to create an enrollment and check the `AuditLogs` table in the database.
