# Inventory Management System

An educational Windows Forms inventory application using Entity Framework 6 and SQL Server. Manage stock items, search the current inventory, view item and displayed-inventory totals, and export or import a JSON snapshot.

## Requirements and setup

- Windows, Visual Studio 2022 with the .NET desktop development workload and the .NET Framework 4.8 targeting pack.
- SQL Server or SQL Server LocalDB, with access via Windows integrated authentication.

1. Open `IMSv4.sln` in Visual Studio and restore NuGet packages.
2. Choose the database **explicitly**. In `App.config`, replace `YOUR_SQL_SERVER` in the `IMSv3Entities` connection string with your SQL Server instance, such as `(localdb)\MSSQLLocalDB`. Select the correct `initial catalog` as well. If you have existing inventory, configure its original server and database rather than creating a separate database. Rebuild after changing the source configuration; deployed applications use `IMSv4.exe.config` next to the executable.
3. Use an existing compatible database, or create an `IMSv3` database and run the following in it:

   ```sql
   CREATE TABLE dbo.Inventory (
       [Stock Number] nchar(10) NOT NULL PRIMARY KEY,
       [Item Name] nchar(10) NOT NULL,
       [Quantity] int NOT NULL,
       [Description] nchar(10) NULL,
       [Unit Price] money NOT NULL,
       [Department] nchar(10) NOT NULL
   );
   ```

4. Build and run the solution. The Windows account running the application needs appropriate database permissions. Database connection and file-operation errors are reported in the application.

Do not commit passwords or private connection settings. The existing `.gitignore` excludes Visual Studio and build output.

## Using the application

- Select **Add New Item**, enter values, and select **Submit New Item**. Stock numbers are unique text identifiers of at most 10 characters; names and departments are required and limited to 10 characters, and descriptions are optional with the same limit. Quantity must be a non-negative whole number. Price must be non-negative, fit SQL Server's `money` type, and have at most four decimal places; enter it using the current Windows number format.
- Select a grid row and choose **Select To Update** or **Delete Item**. A stock number cannot be changed while editing; deletion requires confirmation. **Refresh Records** rereads the database.
- Search is case-insensitive across stock number, name, description, and department. Clear the search to see all records. The displayed total is the sum of quantity × unit price for the filtered rows; totals are shown to four decimal places.
- **Save inventory** exports all database records, not just search results, to a JSON file. **Load inventory** validates the entire file and asks for confirmation before replacing all database inventory in a single database save. Invalid files do not replace inventory. Files must be 10 MiB or smaller. Back up important data before importing.

## Security and limitations

This checkout has no login or hardcoded application credentials. It is an **unauthenticated demonstration**, not an authentication or authorization system; anyone who can run it with database access can modify inventory. Windows and SQL Server permissions control access to the database. JSON snapshots are unencrypted and contain the full inventory: store them in a protected location. The application is not designed for multi-user concurrency, auditing, or production use.

The Entity Framework model and T4 files are retained for database tooling. `IMSv4Model.cs` and `IMSv4Model.Designer.cs` are generated stubs, while `Inventory.cs` contains the entity type; they are not duplicate entity definitions. The model assumes the schema above and is not a database migration mechanism.

## Checks

The calculation and JSON round-trip checks use the .NET 8 SDK and have no external test packages:

```shell
dotnet run --project tests/InventoryMath.Tests/InventoryMath.Tests.csproj
```

Building and exercising the Windows Forms application itself requires the Windows/.NET Framework setup above.
