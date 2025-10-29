# Employee Activity Tracker

## Overview
The Employee Activity Tracker is a .NET Core application designed to monitor and record system activities for employees. It provides functionalities for user authentication, employee management, and activity tracking, including login/logout times, idle screen time, and geo-coordinates.

## Features
- User authentication (login/logout)
- Admin functionalities for creating and managing employee accounts (CRUD operations)
- Tracking of system activities:
  - Screen open and lock times
  - Login and logout timestamps
  - Idle screen time
  - Geo-coordinates

## Project Structure
```
EmployeeActivityTracker
├── src
│   ├── EmployeeActivityTracker.Api
│   ├── EmployeeActivityTracker.Core
│   ├── EmployeeActivityTracker.Infrastructure
│   ├── EmployeeActivityTracker.Agent
│   └── EmployeeActivityTracker.Admin
├── tests
├── .gitignore
├── docker-compose.yml
├── Dockerfile
└── EmployeeActivityTracker.sln
```

## Getting Started

### Prerequisites
- .NET SDK (version 6.0 or later)
- Docker (for containerization)
- A code editor (e.g., Visual Studio Code)

### Installation
1. Clone the repository:
   ```
   git clone <repository-url>
   cd EmployeeActivityTracker
   ```

2. Restore the dependencies:
   ```
   dotnet restore
   ```

3. Run the application:
   ```
   dotnet run --project src/EmployeeActivityTracker.Api
   ```

### Usage
- Access the API endpoints for user authentication and employee management.
- Use the admin dashboard to manage employee records and view activity logs.

## Testing
Unit tests are included in the `tests` directory. To run the tests, use:
```
dotnet test
```

## Contributing
Contributions are welcome! Please submit a pull request or open an issue for any enhancements or bug fixes.

## License
This project is licensed under the MIT License. See the LICENSE file for details.