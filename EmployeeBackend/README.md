# Employee Backend

This project is the backend API for managing employee data. It provides various endpoints for handling information related to employees, positions (Jabatan), and branches (Cabang).

## Technology Stack

*   **Framework:** ASP.NET Core 8.0
*   **Language:** C#
*   **Database:** Entity Framework Core with SQL Server
*   **API Documentation:** Swagger/OpenAPI
*   **ID Generation:** NanoId
*   **Excel Reading:** ExcelDataReader.DataSet
*   **Excel Writing:** EPPlus

## Prerequisites

Before running this application, ensure you have the following installed:

*   [.NET 8.0 SDK](https://dotnet.microsoft.com/download/dotnet/8.0)
*   SQL Server (or a compatible database system)

## Configuration

This application uses a SQL Server database. You need to configure the database connection string.

1.  Open `appsettings.json` or `appsettings.Development.json` (recommended for local development) located in the `EmployeeBackend` directory.
2.  Add or modify the `DefaultConnection` string under the `ConnectionStrings` section. Replace `YourServerName`, `YourDatabaseName`, `YourUsername`, and `YourPassword` with your actual database credentials.

    ```json
    {
      "ConnectionStrings": {
        "DefaultConnection": "Server=YourServerName;Database=YourDatabaseName;User Id=YourUsername;Password=YourPassword;TrustServerCertificate=True;"
      },
      "Logging": {
        "LogLevel": {
          "Default": "Information",
          "Microsoft.AspNetCore": "Warning"
        }
      },
      "AllowedHosts": "*"
    }
    ```

    **Note:** For production environments, consider using environment variables or other secure methods for managing connection strings.

## Database Migrations

This project uses Entity Framework Core Migrations to manage the database schema. After configuring your connection string, you need to apply the migrations to create or update your database.

1.  Open your terminal or command prompt.
2.  Navigate to the `EmployeeBackend` directory:

    ```bash
    cd EmployeeBackend
    ```

3.  Apply the migrations:

    ```bash
    dotnet ef database update
    ```

    If you need to create new migrations (e.g., after making changes to your models), use:

    ```bash
    dotnet ef migrations add [MigrationName]
    ```

## Running the Application

Follow these steps to run the Employee Backend application:

1.  Open your terminal or command prompt.
2.  Navigate to the `EmployeeBackend` directory:

    ```bash
    cd EmployeeBackend
    ```

3.  Restore the project dependencies:

    ```bash
    dotnet restore
    ```

4.  Build the project:

    ```bash
    dotnet build
    ```

5.  Run the application:

    ```bash
    dotnet run
    ```

6.  Once the application is running, the API documentation (Swagger UI) will typically be available at:

    `https://localhost:<port>/swagger` (e.g., `https://localhost:7130/swagger` or `http://localhost:5014/swagger`)

    The exact port number will be displayed in the console when you run the application. You can also find it in `Properties/launchSettings.json`.

## Endpoints

The application exposes endpoints for:

*   **Jabatan (Positions)**
*   **Cabang (Branches)**
*   **Pegawai (Employees)**
*   **Excel Import/Export**
    *   `POST /api/excel/upload/pegawai` - Uploads employee data from an Excel file.
    *   `POST /api/excel/upload/jabatan` - Uploads position data from an Excel file.
    *   `POST /api/excel/upload/cabang` - Uploads branch data from an Excel file.
    *   `GET /api/excel/download/pegawai` - Downloads employee data to an Excel file.
    *   `GET /api/excel/download/jabatan` - Downloads position data to an Excel file.
    *   `GET /api/excel/download/cabang` - Downloads branch data to an Excel file.

Refer to the Swagger UI for detailed information on available endpoints, request/response models, and try-out functionality.