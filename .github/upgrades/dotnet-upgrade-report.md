# .NET 8.0 Upgrade Report

## Summary

Successfully upgraded the PharmacyNetwork solution from .NET Core 3.1 to .NET 8.0. All 4 projects were upgraded, NuGet packages were updated to their latest compatible versions, and all 59 unit tests passed successfully.

## Project target framework modifications

| Project name                                   | Old Target Framework    | New Target Framework | Commits                          |
|:-----------------------------------------------|:-----------------------:|:--------------------:|----------------------------------|
| src\ApplicationCore\ApplicationCore.csproj     | netcoreapp3.1           | net8.0               | 3b5975fe                         |
| src\Infrastructure\Infrastructure.csproj       | netcoreapp3.1           | net8.0               | 31ce001b                         |
| src\Web\Web.csproj                             | netcoreapp3.1           | net8.0               | 604d023b                         |
| tests\UnitTests\UnitTests.csproj               | netcoreapp3.1           | net8.0               | 80633ee9                         |

## NuGet Packages

| Package Name                                             | Old Version | New Version | Commit ID                        |
|:---------------------------------------------------------|:-----------:|:-----------:|----------------------------------|
| Microsoft.AspNetCore.Diagnostics.EntityFrameworkCore     | 3.1.3       | 8.0.22      | 96991661                         |
| Microsoft.AspNetCore.Identity                            | 2.2.0       | 2.3.1       | 1a5bf577                         |
| Microsoft.AspNetCore.Identity.EntityFrameworkCore        | 3.1.3       | 8.0.22      | 1a5bf577, 96991661               |
| Microsoft.AspNetCore.Identity.UI                         | 3.1.3       | 8.0.22      | 96991661                         |
| Microsoft.AspNetCore.Mvc.NewtonsoftJson                  | 3.1.4       | 8.0.22      | 96991661                         |
| Microsoft.EntityFrameworkCore.InMemory                   | 3.1.3       | 8.0.22      | 96991661                         |
| Microsoft.EntityFrameworkCore.Proxies                    | 3.1.3       | 8.0.22      | 1a5bf577                         |
| Microsoft.EntityFrameworkCore.Sqlite                     | 3.1.3       | 8.0.22      | 96991661                         |
| Microsoft.EntityFrameworkCore.SqlServer                  | 3.1.3       | 8.0.22      | 1a5bf577, 96991661               |
| Microsoft.EntityFrameworkCore.Tools                      | 3.1.3       | 8.0.22      | 1a5bf577, 96991661               |
| Microsoft.VisualStudio.Web.CodeGeneration.Design         | 3.1.2       | 8.0.7       | 96991661                         |

## All commits

| Commit ID | Description                                                                          |
|:----------|:-------------------------------------------------------------------------------------|
| 8f3a36a1  | Commit upgrade plan                                                                  |
| 3b5975fe  | Upgrade target framework in ApplicationCore.csproj to net8.0                         |
| 31ce001b  | Update Infrastructure.csproj to target .NET 8.0                                      |
| 1a5bf577  | Update package versions in Infrastructure.csproj                                     |
| 604d023b  | Upgrade target framework to net8.0 in Web.csproj                                     |
| 3a4059e8  | Store final changes for step 'Upgrade src\Web\Web.csproj'                            |
| 96991661  | Update package versions in Web.csproj to 8.x                                         |
| 4ef82353  | Fix IsNullOrEmpty usage in IncomesController.cs for .NET 8.0 compatibility           |
| 80633ee9  | Update UnitTests.csproj to target .NET 8.0                                           |

## Project feature upgrades

### src\Web\Web.csproj

Here is what changed for the project during upgrade:

- Fixed incompatible API usage in `Views\Cart\Index.cshtml`: Replaced `Model.IsNullOrEmpty()` (Castle.Core.Internal extension method) with standard .NET `Model != null && Model.Any()` check for list validation
- Fixed incompatible API usage in `Controllers\IncomesController.cs`: Replaced `IsNullOrEmpty()` call on `List<T>` with proper null check and `Any()` method, which is the recommended approach in .NET 8.0

### src\Infrastructure\Infrastructure.csproj

Here is what changed for the project during upgrade:

- Upgraded deprecated Microsoft.AspNetCore.Identity package from version 2.2.0 to 2.3.1
- Updated all Entity Framework Core packages to version 8.0.22 for .NET 8.0 compatibility

### tests\UnitTests\UnitTests.csproj

Here is what changed for the project during upgrade:

- All 59 unit tests executed successfully after upgrade with 0 failures and 0 skipped tests

## Next steps

- Consider testing the application thoroughly in a staging environment before deploying to production
- Review any deprecated API warnings that may appear during builds
- Consider upgrading to .NET 9.0 (Standard Term Support) or waiting for .NET 10.0 when it becomes available for additional features and improvements
