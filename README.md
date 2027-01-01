# Engineering Project Management System (EngineeringPMS)

## 1. Project Overview

EngineeringPMS is a RESTful Web API designed to manage engineering projects and track employee working hours.

The system allows administrators to manage projects and monitor work records, while employees can record and manage their own timesheet entries.

The application provides authentication, role-based authorization, project management, timesheet tracking, and monthly working-hours reports.

## 2. Technologies Used

- **Programming Language:** C#
- **Framework:** .NET 10
- **Backend:** ASP.NET Core Web API
- **ORM:** Entity Framework Core 10
- **Database:** Microsoft SQL Server (LocalDB)
- **Authentication:** JWT (JSON Web Tokens)
- **API Documentation:** Swagger / OpenAPI
- **Data Queries:** LINQ
- **Version Control:** Git and GitHub

## 3. Architecture

### 3.1 Database Architecture

The database consists of three main entities: User, Project, and TimesheetEntry.

The following diagram illustrates the database structure and relationships.

```mermaid
flowchart TB
    subgraph DB["EngineeringPMS Database"]
        direction LR

        U["USER<br/><br/>PK: Id<br/>Username<br/>Email<br/>PasswordHash<br/>Role<br/>IsActive<br/>CreatedAt"]

        P["PROJECT<br/><br/>PK: Id<br/>ProjectNumber<br/>Name<br/>Description<br/>StartDate<br/>EndDate<br/>Status<br/>CreatedAt"]

        T["TIMESHEET ENTRY<br/><br/>PK: Id<br/>WorkDate<br/>HoursWorked<br/>Description<br/>CreatedAt<br/>LastUpdatedAt<br/>FK: UserId<br/>FK: ProjectId"]

        U -->|"1 : Many"| T
        P -->|"1 : Many"| T
    end
```

**Database Relationships:**

- One User can have multiple Timesheet Entries.
- One Project can contain multiple Timesheet Entries.
- Each Timesheet Entry is associated with one User and one Project.

### 3.2 Application Architecture – Onion Architecture

The application follows the Onion Architecture pattern and is divided into four projects:

- **EngineeringPMS.Presentation**
- **EngineeringPMS.Application**
- **EngineeringPMS.Infrastructure**
- **EngineeringPMS.Domain**

```mermaid
flowchart TB
    P["Presentation<br/>EngineeringPMS.Presentation"]
    I["Infrastructure<br/>EngineeringPMS.Infrastructure"]
    A["Application<br/>EngineeringPMS.Application"]
    D["Domain<br/>EngineeringPMS.Domain"]

    P -->|"Project Reference"| A
    P -->|"Project Reference - DI Setup"| I

    I -->|"Implements Interfaces"| A
    I -->|"Uses Entities"| D

    A -->|"Uses Entities"| D
```

**Project Responsibilities and Dependencies**

| Project | Responsibility | Can Access |
|---|---|---|
| Presentation | HTTP Controllers, Middleware, Filters, and application configuration | Application, Infrastructure |
| Application | DTOs, Interfaces, and Services | Domain |
| Infrastructure | Repositories, Database Context, and database operations | Application, Domain |
| Domain | Entities, Enums, and core business rules | No other project |

**Dependency Rules:**

- Presentation depends on Application and Infrastructure.
- Infrastructure implements interfaces defined in Application and uses Domain entities.
- Application depends on Domain.
- Domain is independent and does not depend on the other projects.
- Application does not directly depend on Infrastructure.
- Domain cannot access Application, Infrastructure, or Presentation.

The arrows represent project dependencies, not the runtime execution sequence.

## 4. Features

### 4.1 Authentication & User Management

- User Registration.
- Secure Password Hashing.
- JWT Authentication.
- Role-Based Authorization (Admin / Employee).

### 4.2 Project Management

- Create, Update, and Delete Projects.
- Project Status Management.
- Project Number Generation.

### 4.3 Timesheet Management

- Record Working Hours.
- Update and Delete Timesheet Entries.
- Track Employee Working Hours.
- Project and Date Filtering.
- Pagination.

### 4.4 Reporting

- Monthly Project Hours Report.
- Employee Monthly Hours Report.
- Total Hours Calculation using LINQ GroupBy.

### 4.5 Security & System Infrastructure

- Ownership Validation.
- Global Exception Handling.
- Request Timing Middleware.
- Audit Action Filter.
- Swagger with JWT Authentication.

## 5. API Documentation

The API documentation is available through Swagger UI.

After running the application, open:

`https://localhost:7080/swagger`

Swagger provides an interactive interface to:

- Explore available API endpoints.
- View request and response models.
- Test API endpoints.
- Authorize requests using JWT Bearer Tokens.

### API Controllers

- **AuthController:** User registration, login, and authentication.
- **ProjectsController:** Project management operations.
- **TimesheetEntriesController:** Timesheet entry management, filtering, and reporting.

## 6. Authentication & Authorization

The application uses JWT (JSON Web Token) for authentication and role-based authorization.

### Authentication

- User Registration with securely hashed passwords.
- User Login using Username and Password.
- JWT generation after successful authentication.
- Token expiration management.

### Authorization

- Two user roles: Admin and Employee.
- Role-Based Access Control.
- AdminOnly named authorization policy.
- Ownership validation to ensure employees can access only their own timesheet entries.
- Admin users can access all employees' timesheet entries.

## 7. HTTP Status Codes

The API uses appropriate HTTP status codes to indicate the result of each request.

| Status Code | Description |
|---|---|
| **200 OK** | Request completed successfully. |
| **201 Created** | Resource created successfully. |
| **204 No Content** | Request completed successfully with no response body. |
| **400 Bad Request** | Invalid input or business rule validation failure. |
| **401 Unauthorized** | Missing or invalid authentication token. |
| **403 Forbidden** | Authenticated user does not have the required permission. |
| **404 Not Found** | Requested resource does not exist. |
| **409 Conflict** | Request conflicts with the current resource state. |
| **500 Internal Server Error** | Unexpected server-side error. |

## 8. Getting Started

This section explains how to set up and run the EngineeringPMS API locally.

### Prerequisites

- .NET 10 SDK
- Microsoft SQL Server (LocalDB or compatible SQL Server instance)
- Visual Studio 2022 or later
- Git

### 1. Clone the Repository

```bash
git clone https://github.com/AKA22-boop/EngineeringPMS.git
cd EngineeringPMS
```

### 2. Configure the Database

Update the `DefaultConnection` connection string in `appsettings.json` to match your local SQL Server configuration.

Each user should configure their own local database connection.

### 3. Apply Database Migrations

Run the following command from the solution directory:

```bash
dotnet ef database update --project EngineeringPMS.Infrastructure --startup-project EngineeringPMS.Presentation
```

### 4. Run the Application

```bash
dotnet run --project EngineeringPMS.Presentation
```

### 5. Access Swagger UI

Open the following URL in your browser:

`https://localhost:7080/swagger`

You can now explore and test the available API endpoints through Swagger UI.

**Note:** The project runs locally and does not require a hosted API or database. Each user is responsible for configuring their own database connection and creating their local database.

## 9. User Stories & Project Backlog

The following user stories describe the main system requirements and their implementation status.

| ID | User Story | Status |
|---|---|---|
| US-01 | As a user, I want to register an account securely so that I can access the system. | Completed |
| US-02 | As a registered user, I want to log in using my username and password so that I can receive an authentication token. | Completed |
| US-03 | As an Admin, I want to create, update, and delete projects so that I can manage project information. | Completed |
| US-04 | As an Admin, I want each project to have a unique project number so that projects can be identified easily. | Completed |
| US-05 | As an Employee, I want to record my working hours against a project so that my work time can be tracked. | Completed |
| US-06 | As an Employee, I want to update and delete my own timesheet entries so that I can maintain accurate work records. | Completed |
| US-07 | As an Employee, I want to view and filter my timesheet entries with pagination so that I can find specific records easily. | Completed |
| US-08 | As an Admin, I want to view all employees' timesheet entries so that I can monitor recorded working hours. | Completed |
| US-09 | As an Admin, I want to generate monthly project-hours reports so that I can review project work summaries. | Completed |
| US-10 | As an Employee, I want to view my monthly working-hours report so that I can track my recorded work time. | Completed |
