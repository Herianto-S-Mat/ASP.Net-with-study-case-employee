# Employee Frontend

This project is the frontend web application for managing employee data, including employees (Pegawai), positions (Jabatan), and branches (Cabang). It provides a user interface for performing CRUD (Create, Read, Update, Delete) operations and also supports Excel file import and export functionalities.

## Technology Stack

*   **Framework:** ASP.NET Core (MVC)
*   **Language:** C#
*   **Frontend:** HTML, CSS (Bootstrap), JavaScript (jQuery)
*   **API Communication:** HttpClient

## Prerequisites

Before running this application, ensure you have the following installed:

*   [.NET 8.0 SDK](https://dotnet.microsoft.com/download/dotnet/8.0)
*   The **Employee Backend** application must be running and accessible.

## Configuration

This frontend application communicates with the Employee Backend API. You might need to configure the backend API URL.

1.  Open `EmployeeFrontend/Services/ExcelService.cs`.
2.  Verify or update the `_httpClient.BaseAddress` to match the actual URL of your running Employee Backend API. By default, it's configured for `http://localhost:5014/api/excel/`.

    ```csharp
    _httpClient.BaseAddress = new System.Uri("http://localhost:5014/api/excel/");
    ```

## Running the Application

Follow these steps to run the Employee Frontend application:

1.  Ensure the **Employee Backend** application is running.
2.  Open your terminal or command prompt.
3.  Navigate to the `EmployeeFrontend` directory:

    ```bash
    cd EmployeeFrontend
    ```

4.  Restore the project dependencies:

    ```bash
    dotnet restore
    ```

5.  Build the project:

    ```bash
    dotnet build
    ```

6.  Run the application:

    ```bash
    dotnet run
    ```

7.  The application will typically launch in your default web browser. The URL will be displayed in the console (e.g., `https://localhost:7130` or `http://localhost:5014`).

## Features

*   **Employee Management:**
    *   View a list of all employees.
    *   Create, edit, and delete employee records.
    *   Upload employee data from Excel files.
    *   Download employee data to Excel files.
*   **Position (Jabatan) Management:**
    *   View a list of all positions.
    *   Create, edit, and delete position records.
    *   Upload position data from Excel files.
    *   Download position data to Excel files.
*   **Branch (Cabang) Management:**
    *   View a list of all branches.
    *   Create, edit, and delete branch records.
    *   Upload branch data from Excel files.
    *   Download branch data to Excel files.
