# IMIS – Integrated Medical Information System

IMIS is a RESTful backend API for managing medical clinic operations. Built with ASP.NET Core 8.0, it covers appointment scheduling, patient and doctor management, invoicing, document generation, and role-based access control.

## Features

- **Appointment Management** – Create, update, cancel, and complete appointments with automatic status expiry via a background worker
- **Patient & Doctor Management** – Full CRUD with doctor scheduling and specialization support
- **Invoice & Billing** – Invoice lifecycle management (Draft → Issued → Paid / Cancelled) with line items and discount support
- **PDF Generation** – Generate appointment cards and invoices as PDFs
- **Role-Based Access Control** – Five roles: `Patient`, `Doctor`, `Receptionist`, `Manager`, `Admin`
- **Dashboard & Analytics** – Statistics and income charts per role
- **Swagger UI** – Interactive API documentation available in development
- **React Frontend Integration** – CORS configured for development and production React URLs

## Tech Stack

| Component | Technology |
|-----------|-----------|
| Language / Runtime | C# / .NET 8.0 |
| Framework | ASP.NET Core 8.0 |
| Database | SQL Server |
| ORM | Entity Framework Core 8.0 |
| Authentication | ASP.NET Identity + JWT Bearer |
| PDF Generation | SelectPdf.NetCore |
| API Docs | Swagger / OpenAPI (Swashbuckle) |

## Prerequisites

- [.NET 8.0 SDK](https://dotnet.microsoft.com/download)
- SQL Server instance (local or remote)

## Getting Started

### 1. Clone the repository

```bash
git clone https://github.com/KKubis03/Imis.git
cd Imis
```

### 2. Configure the application

Copy the example settings file and fill in your values:

```bash
cp appsettings.Example.json appsettings.json
```

Edit `appsettings.json`:

```json
{
  "ConnectionStrings": {
    "DatabaseContext": "<your SQL Server connection string>"
  },
  "FrontendSettings": {
    "DevUrl": "http://localhost:3000",
    "PreviewUrl": "https://yourdomain.com"
  }
}
```

### 3. Apply database migrations

```bash
dotnet ef database update
```

### 4. Run the application

```bash
dotnet run
```

The API will be available at:

- `http://localhost:5022` – HTTP
- `https://localhost:7054` – HTTPS
- `https://localhost:7054/swagger` – Swagger UI (development only)

## Project Structure

```
Imis/
├── Controllers/        # API controllers
├── Services/           # Business logic (service layer)
├── Workers/            # Background services (e.g. appointment expiry)
├── Data/
│   └── Models/
│       ├── Dtos/           # Read DTOs
│       ├── NewDtos/        # Create DTOs
│       ├── EditDtos/       # Update DTOs
│       ├── SelectDtos/     # Lookup/dropdown DTOs
│       ├── QueryParameters/ # Filtering & pagination
│       ├── Helpers/        # Shared response wrappers (ApiResponse, PagedResult)
│       └── Constants/      # Role name constants
├── Migrations/         # EF Core migration history
├── Properties/         # Launch settings
├── Program.cs          # Application startup & DI configuration
├── Imis.csproj
└── appsettings.Example.json
```

## API Overview

| Resource | Base Path |
|----------|-----------|
| Authentication | `/api/login`, `/api/register` |
| Appointments | `/api/appointments` |
| Patients | `/api/patients` |
| Doctors | `/api/doctors` |
| Doctor Schedules | `/api/schedules` |
| Invoices | `/api/invoices` |
| Departments | `/api/departments` |
| Specializations | `/api/specializations` |
| Appointment Types | `/api/appointment-types` |
| Price Lists | `/api/price-lists` |
| Discounts | `/api/discounts` |
| Payment Methods | `/api/payment-methods` |
| Templates | `/api/templates` |
| Dashboards | `/api/dashboards` |
| Roles & Users | `/api/roles`, `/api/users` |
| Settings | `/api/settings` |

Full interactive documentation is available via Swagger UI when running in the Development environment.

## Roles

| Role | Description |
|------|-------------|
| `Patient` | Can view and manage their own appointments |
| `Doctor` | Can view their schedule and manage their appointments |
| `Receptionist` | Can manage appointments and invoices |
| `Manager` | Can manage billing, discounts, price lists, and view analytics |
| `Admin` | Full access to all resources and user management |

## Background Workers

**ExpiredAppointmentStatusWorker** – Runs every 15 minutes to automatically mark past appointments as expired.

## License

This project does not currently specify a license.
