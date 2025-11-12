# SlotMe - Clinic Appointment Management API

A comprehensive .NET Core Web API for managing clinic appointments and patients, built with MongoDB and featuring complete CRUD operations, business logic validation, and comprehensive unit testing.

## Features

- **Patient Management**: Complete CRUD operations for patient records
- **Appointment Booking**: Schedule, update, and cancel appointments
- **Time Slot Management**: Check availability and get available time slots
- **Business Logic Validation**: Comprehensive validation rules for appointments
- **Unit Testing**: 28+ unit tests covering services and controllers
- **MongoDB Integration**: NoSQL database for scalable data storage
- **FluentValidation**: Input validation with detailed error messages
- **AutoMapper**: Object-to-object mapping for DTOs
- **CORS Support**: Cross-origin resource sharing enabled

## Architecture

The API follows Clean Architecture principles with the following layers:

- **Controllers**: Handle HTTP requests and responses
- **Services**: Business logic and orchestration
- **Repositories**: Data access layer
- **Models**: Domain entities and DTOs
- **Validators**: Input validation rules
- **Mappings**: AutoMapper profiles

## API Endpoints

### Patients

- `GET /api/patients` - Get all patients
- `GET /api/patients/{id}` - Get patient by ID
- `POST /api/patients` - Create new patient
- `PUT /api/patients/{id}` - Update patient
- `DELETE /api/patients/{id}` - Delete patient

### Appointments

- `GET /api/appointments` - Get all appointments
- `GET /api/appointments/{id}` - Get appointment by ID
- `GET /api/appointments/patient/{patientId}` - Get appointments by patient
- `GET /api/appointments/available?date={date}` - Get available time slots
- `GET /api/appointments/check-availability?dateTime={dateTime}&duration={duration}` - Check slot availability
- `POST /api/appointments` - Create new appointment
- `PUT /api/appointments/{id}` - Update appointment
- `PATCH /api/appointments/{id}/cancel` - Cancel appointment
- `DELETE /api/appointments/{id}` - Delete appointment

## Business Rules

### Clinic Hours
- **Operating Days**: Monday to Friday
- **Operating Hours**: 9:00 AM to 5:00 PM
- **Default Slot Duration**: 30 minutes

### Appointment Constraints
- Appointments must be booked at least 1 hour in advance
- Appointments cannot be booked more than 30 days in advance
- No appointments on weekends
- Appointment duration: 1-120 minutes
- No overlapping appointments

### Patient Constraints
- Unique email addresses required
- Valid phone number format
- Date of birth must be in the past (max 120 years ago)

## Data Models

### Patient
```json
{
  "id": "string",
  "firstName": "string",
  "lastName": "string",
  "email": "string",
  "phone": "string",
  "dateOfBirth": "2023-01-01",
  "createdAt": "2023-01-01T00:00:00Z",
  "updatedAt": "2023-01-01T00:00:00Z"
}
```

### Appointment
```json
{
  "id": "string",
  "patientId": "string",
  "dateTime": "2023-01-01T10:00:00Z",
  "duration": 30,
  "status": "Scheduled|Completed|Cancelled",
  "notes": "string",
  "patient": { /* Patient object */ },
  "createdAt": "2023-01-01T00:00:00Z",
  "updatedAt": "2023-01-01T00:00:00Z"
}
```

## Setup and Installation

### Prerequisites
- .NET 9.0 SDK
- MongoDB (local or cloud instance)
- Visual Studio Code or Visual Studio

### Installation Steps

1. **Clone the repository**
   ```bash
   git clone <repository-url>
   cd slotme
   ```

2. **Configure MongoDB**
   Update `appsettings.json` with your MongoDB connection string:
   ```json
   {
     "MongoDbSettings": {
       "ConnectionString": "mongodb://localhost:27017",
       "DatabaseName": "ClinicDb",
       "PatientsCollectionName": "Patients",
       "AppointmentsCollectionName": "Appointments"
     }
   }
   ```

3. **Restore packages**
   ```bash
   dotnet restore
   ```

4. **Build the solution**
   ```bash
   dotnet build
   ```

5. **Run the API**
   ```bash
   cd SlotMe.API
   dotnet run
   ```

The API will be available at `http://localhost:5036`

**Swagger Documentation**: When running in development mode, comprehensive API documentation is available at `http://localhost:5036` (Swagger UI at the root path).

## Testing

### Run Unit Tests
```bash
dotnet test
```

The test suite includes:
- **Service Layer Tests**: Business logic validation
- **Controller Tests**: HTTP request/response handling
- **Repository Tests**: Data access operations
- **Validation Tests**: Input validation rules

### Test Coverage
- 28+ unit tests
- Service layer: Patient and Appointment services
- Controller layer: Patients and Appointments controllers
- Comprehensive scenario coverage including edge cases

## Example Usage

### Create a Patient
```bash
curl -X POST http://localhost:5036/api/patients \
  -H "Content-Type: application/json" \
  -d '{
    "firstName": "John",
    "lastName": "Doe",
    "email": "john.doe@email.com",
    "phone": "+1234567890",
    "dateOfBirth": "1990-01-01"
  }'
```

### Book an Appointment
```bash
curl -X POST http://localhost:5036/api/appointments \
  -H "Content-Type: application/json" \
  -d '{
    "patientId": "patient-id-here",
    "dateTime": "2023-12-15T10:00:00Z",
    "duration": 30,
    "notes": "Regular checkup"
  }'
```

### Check Available Slots
```bash
curl "http://localhost:5036/api/appointments/available?date=2023-12-15"
```

## Project Structure

```
SlotMe/
├── SlotMe.API/
│   ├── Controllers/         # API controllers
│   ├── Services/           # Business logic services
│   ├── Repositories/       # Data access layer
│   ├── Models/            # Domain models and DTOs
│   ├── Data/              # Database context and settings
│   ├── Mappings/          # AutoMapper profiles
│   ├── Validators/        # FluentValidation validators
│   └── Program.cs         # Application entry point
├── SlotMe.Tests/
│   ├── Services/          # Service layer tests
│   ├── Controllers/       # Controller tests
│   └── ...
└── README.md
```

## Technologies Used

- **.NET 9.0**: Latest .NET framework
- **ASP.NET Core**: Web API framework
- **MongoDB.Driver**: MongoDB integration
- **AutoMapper**: Object mapping
- **FluentValidation**: Input validation
- **xUnit**: Unit testing framework
- **Moq**: Mocking framework for tests

## Error Handling

The API provides comprehensive error handling with:
- Validation error responses with detailed messages
- Business rule violation errors
- Not found responses for missing resources
- Internal server error handling

## API Documentation

The API includes comprehensive Swagger/OpenAPI documentation with:
- Interactive API explorer
- Detailed endpoint descriptions
- Request/response examples
- Model schemas
- HTTP status code documentation

Access the documentation at `http://localhost:5036` when running in development mode.

## Future Enhancements

- Authentication and authorization
- Email notifications for appointments
- Appointment reminders
- Doctor/provider management
- Appointment types and categories
- Reporting and analytics
- Rate limiting and throttling

## Contributing

1. Fork the repository
2. Create a feature branch
3. Make your changes
4. Add tests for new functionality
5. Ensure all tests pass
6. Submit a pull request

## License

This project is licensed under the MIT License.
