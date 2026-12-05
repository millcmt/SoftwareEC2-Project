# SoftwareEC2-Project

A collection of ASP.NET Core MVC projects for software e-commerce and banking demonstrations. The repository contains multiple layered applications built with C#, Razor views, CSS, and JavaScript, backed by SQL Server.

## Projects

### PrimeSoft Solutions

A software store and checkout application located in [`Projects/PrimeSoft Solutions`](Projects/PrimeSoft%20Solutions).

Features include:

- Cookie-based account authentication
- Software package listings
- Shopping cart management
- Checkout, shipping addresses, and payment methods
- Order tracking
- Separate repositories and services for application data operations

The web project targets **.NET 10** and is backed by SQL Server Express.

### BNS Banking App

A banking application located in [`Projects/BnsBankingApp`](Projects/BnsBankingApp).

Features include:

- Customer management
- Account operations
- Dashboard views
- Transaction management
- ASP.NET Core Identity support

The web project targets **.NET 8** and uses SQL Server LocalDB.

### Other projects

- `Projects/MVCWebApp` — a basic ASP.NET Core MVC example.
- `Projects/*.Models`, `*.Repositories`, `*.Services`, `*.Utilities`, and `*.ViewModels` — supporting projects following a layered architecture.
- `Projects/SQLQuery1-PRIMESOFT SOLUTION.sql` — supporting SQL script for the PrimeSoft Solutions database.

## Technology stack

- ASP.NET Core MVC
- C#
- Entity Framework Core
- SQL Server / SQL Server Express / LocalDB
- ASP.NET Core Identity
- Razor views
- HTML, CSS, and JavaScript
- Visual Studio solution files

## Prerequisites

- [.NET SDK 10](https://dotnet.microsoft.com/download/dotnet/10.0)
- [.NET SDK 8](https://dotnet.microsoft.com/download/dotnet/8.0)
- Visual Studio 2022 or Visual Studio Code
- SQL Server Express or SQL Server LocalDB
- SQL Server Management Studio or another SQL client (optional)

> The PrimeSoft Solutions project uses SQL Server Express by default, while the BNS Banking project uses SQL Server LocalDB.

## Database configuration

### PrimeSoft Solutions

The connection string is in [`Projects/PrimeSoft Solutions/appsettings.json`](Projects/PrimeSoft%20Solutions/appsettings.json):

```json
"DefaultConnection": "Server=.\\SQLEXPRESS;Database=PrimeSoftSolutionsDB;Trusted_Connection=True;TrustServerCertificate=True;"
```

Create or update the database as needed:

```bash
cd "Projects/PrimeSoft Solutions"
dotnet ef database update

dotnet run
```

Open the HTTPS URL displayed in the terminal. The default route is `Home/Index`.

### BNS Banking App

The connection string is in [`Projects/BnsBankingApp/appsettings.json`](Projects/BnsBankingApp/appsettings.json):

```json
"DefaultConnection": "Server=(localdb)\\MSSQLLocalDB;Database=BnsBankingAppDb;Trusted_Connection=True;MultipleActiveResultSets=true;TrustServerCertificate=True"
```

Ensure LocalDB is available, then run:

```bash
cd Projects/BnsBankingApp
dotnet ef database update

dotnet run
```

## Build and run

Restore and build the PrimeSoft Solutions solution:

```bash
dotnet restore "Projects/PrimeSoft Solutions/PrimeSoft Solutions.sln"
dotnet build "Projects/PrimeSoft Solutions/PrimeSoft Solutions.sln"
dotnet run --project "Projects/PrimeSoft Solutions/PrimeSoft Solutions.csproj"
```

Run the BNS Banking application:

```bash
dotnet restore Projects/BnsBankingApp/BnsBankingApp.Web.csproj
dotnet build Projects/BnsBankingApp/BnsBankingApp.Web.csproj
dotnet run --project Projects/BnsBankingApp/BnsBankingApp.Web.csproj
```

## Configuration

For environment-specific settings, copy or update `appsettings.json` and use user secrets instead of committing credentials:

```bash
cd "Projects/PrimeSoft Solutions"
dotnet user-secrets init
dotnet user-secrets set "ConnectionStrings:DefaultConnection" "<your-sql-server-connection-string>"
```

The repository also includes `appsettings.Development.json` files for development configuration.

## Repository structure

```text
Projects/
├── PrimeSoft Solutions/             PrimeSoft web application
├── PrimeSoftSolutions.Models/
├── PrimeSoftSolutions.Repositories/
├── PrimeSoftSolutions.Services/
├── PrimeSoftSolutions.Utilities/
├── PrimeSoftSolutions.ViewModels/
├── BnsBankingApp/                   BNS banking web application
├── BnsBankingApp.Models/
├── BnsBankingApp.Repositories/
├── BnsBankingApp.Services/
├── BnsBankingApp.Utilities/
├── BnsBankingApp.ViewModels/
├── MVCWebApp/                       Basic MVC example
└── SQLQuery1-PRIMESOFT SOLUTION.sql
```

## Development notes

- Run migrations from the web project directory or a directory containing the matching startup project and EF tools.
- Update the SQL Server connection strings before running against a database environment other than local development.
- HTTPS redirection is enabled in the web applications.
- Some projects contain their own solution files and should be opened independently where necessary.

## Contributing

1. Fork the repository.
2. Create a descriptive feature branch.
3. Make and test your changes.
4. Submit a pull request with a clear description of the update.

## License

A license has not been specified for this repository. Check with the repository owner before redistributing or reusing the project code.
