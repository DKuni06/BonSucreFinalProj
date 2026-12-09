# BonSucre

BonSucre is a Windows Forms application for managing customers and desserts and recording customer ratings for desserts.

## Features

- Register customers with a name, email address, and date of birth
- Add desserts with a name, price, and category
- Submit a rating from 1 to 5 for a customer and dessert
- Load existing customers and desserts from a SQL Server database

## Requirements

- Windows
- .NET 10 SDK
- Visual Studio 2026 or another IDE with Windows Forms and .NET 10 support
- Microsoft SQL Server, with Windows authentication enabled
- The `BonSucre` database available on `localhost`

## Database setup

The application expects a SQL Server database named `BonSucre` with three tables:

- `Customers`: `CustomerId`, `Name`, `Email`, `DateOfBirth`
- `Desserts`: `DessertId`, `Name`, `Price`, `Category`
- `Reviews`: `ReviewId`, `CustomerId`, `DessertId`, `Score`, `Date`

The connection string uses the local SQL Server instance with integrated security:

```text
Data Source=localhost;Initial Catalog=BonSucre;Integrated Security=True;
```

Before running the application, create the database and tables and update the SQL Server connection strings in `CustomerDB.cs`, `DessertDB.cs`, and `ReviewDB.cs` if your instance or credentials differ.

## Run locally

1. Open `BonSucreFinalProj.slnx` in Visual Studio.
2. Restore the `Microsoft.Data.SqlClient` NuGet package.
3. Build the solution.
4. Start the application with **F5** or run:

   ```powershell
   dotnet run --project .\BonSucreFinalProj\BonSucreFinalProj.csproj
   ```

## Project structure

- `FrmBonSucre` - Main form for selecting a customer and dessert and submitting a review
- `CreateCstmrForm` - Dialog for adding a customer
- `CreateDssrtForm` - Dialog for adding a dessert
- `CustomerDB` / `DessertDB` / `ReviewDB` - SQL Server data access classes
- `Customer` / `Dessert` / `Review` - Application data models

## Validation

- Customer name and email are required
- Customer email must include `@` and `.` and be at least six characters
- Date of birth cannot be today or in the future
- Dessert name, positive price, and category are required
- Review scores must be integers from 1 through 5