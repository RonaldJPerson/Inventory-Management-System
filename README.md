# Inventory Management System

A Windows Forms inventory application using SQL Server and Entity Framework 6.
It supports viewing, adding, updating, and deleting inventory records.

## Prerequisites

- Windows, Visual Studio 2022 with the .NET desktop development workload, and the .NET Framework 4.8 targeting pack.
- SQL Server and a tool such as SQL Server Management Studio. The server must have a trusted TLS certificate whose name matches the configured server name.
- .NET 8 SDK to run the validation checks.

## Database and configuration

1. Create a SQL Server database named `InventoryManagement` (or choose another name).
2. Select that database and run [`database/Inventory.sql`](database/Inventory.sql) to create the table. The schema matches the existing Entity Framework model; do not run the script against a database that already contains `dbo.Inventory`.
3. Copy `ConnectionStrings.config.example` to `ConnectionStrings.config` in the project directory. Set `data source` and `initial catalog` for your server and database. The example uses Windows integrated authentication; grant the Windows account running the application permission to select, insert, update, and delete rows in `dbo.Inventory`.
4. Open `IMSv4.sln`, restore NuGet packages, build, and run. The local configuration file is copied to the output directory during build.

`ConnectionStrings.config` is ignored by Git. Never commit credentials or local configuration. For remote SQL Server connections, retain `encrypt=True` and `trustservercertificate=False` and configure a trusted certificate on the server. If using SQL authentication, protect the local configuration file with operating-system permissions and use a least-privilege account.

## Using the application

Choose **Add New Item**, enter the fields, and choose **Submit New Item**. To edit, select a row, choose **Select To Update**, and then **Update Item**. Stock numbers are string identifiers and cannot be changed during an update. Select a row and choose **Delete Item** to delete it, or **Refresh Records** to reload the grid.

Stock numbers, names, descriptions, and departments are limited to 10 characters by the existing database model. Stock number, name, and department are required; quantity must be a non-negative integer, and unit price must be a non-negative SQL Server `money` value with at most four decimal places.

## Checks and dependencies

Run `dotnet run --project tests/Inventory.ValidationTests/Inventory.ValidationTests.csproj` for the focused input validation checks. GitHub Actions also restores packages and builds the .NET Framework application on Windows. The checks do not require a database; test database connectivity and CRUD against a configured SQL Server separately.

The application retains its existing Entity Framework 6.2.0 package, EDMX model, and generated files. NuGet package restore is required; upgrades should be tested against the existing database model.
