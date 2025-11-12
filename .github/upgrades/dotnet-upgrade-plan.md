# .NET 8.0 Upgrade Plan

## Execution Steps

Execute steps below sequentially one by one in the order they are listed.

1. Validate that a .NET 8.0 SDK required for this upgrade is installed on the machine and if not, help to get it installed.
2. Ensure that the SDK version specified in global.json files is compatible with the .NET 8.0 upgrade.
3. Upgrade src\ApplicationCore\ApplicationCore.csproj
4. Upgrade src\Infrastructure\Infrastructure.csproj
5. Upgrade src\Web\Web.csproj
6. Upgrade tests\UnitTests\UnitTests.csproj
7. Run unit tests to validate upgrade in the projects listed below:
   - tests\UnitTests\UnitTests.csproj

## Settings

This section contains settings and data used by execution steps.

### Aggregate NuGet packages modifications across all projects

NuGet packages used across all selected projects or their dependencies that need version update in projects that reference them.

| Package Name                                             | Current Version | New Version | Description                                   |
|:---------------------------------------------------------|:---------------:|:-----------:|:----------------------------------------------|
| Microsoft.AspNetCore.Diagnostics.EntityFrameworkCore     | 3.1.3           | 8.0.22      | Recommended for .NET 8.0                      |
| Microsoft.AspNetCore.Identity                            | 2.2.0           | 2.3.1       | Package deprecated - upgrade required         |
| Microsoft.AspNetCore.Identity.EntityFrameworkCore        | 3.1.3           | 8.0.22      | Recommended for .NET 8.0                      |
| Microsoft.AspNetCore.Identity.UI                         | 3.1.3           | 8.0.22      | Recommended for .NET 8.0                      |
| Microsoft.AspNetCore.Mvc.NewtonsoftJson                  | 3.1.4           | 8.0.22      | Recommended for .NET 8.0                      |
| Microsoft.EntityFrameworkCore.InMemory                   | 3.1.3           | 8.0.22      | Recommended for .NET 8.0                      |
| Microsoft.EntityFrameworkCore.Proxies                    | 3.1.3           | 8.0.22      | Recommended for .NET 8.0                      |
| Microsoft.EntityFrameworkCore.Sqlite                     | 3.1.3           | 8.0.22      | Recommended for .NET 8.0                      |
| Microsoft.EntityFrameworkCore.SqlServer                  | 3.1.3           | 8.0.22      | Recommended for .NET 8.0                      |
| Microsoft.EntityFrameworkCore.Tools                      | 3.1.3           | 8.0.22      | Recommended for .NET 8.0                      |
| Microsoft.VisualStudio.Web.CodeGeneration.Design         | 3.1.2           | 8.0.7       | Recommended for .NET 8.0                      |

### Project upgrade details

This section contains details about each project upgrade and modifications that need to be done in the project.

#### src\ApplicationCore\ApplicationCore.csproj modifications

Project properties changes:
  - Target framework should be changed from `netcoreapp3.1` to `net8.0`

#### src\Infrastructure\Infrastructure.csproj modifications

Project properties changes:
  - Target framework should be changed from `netcoreapp3.1` to `net8.0`

NuGet packages changes:
  - Microsoft.AspNetCore.Identity should be updated from `2.2.0` to `2.3.1` (*package deprecated - upgrade required*)
  - Microsoft.AspNetCore.Identity.EntityFrameworkCore should be updated from `3.1.3` to `8.0.22` (*recommended for .NET 8.0*)
  - Microsoft.EntityFrameworkCore.Proxies should be updated from `3.1.3` to `8.0.22` (*recommended for .NET 8.0*)
  - Microsoft.EntityFrameworkCore.SqlServer should be updated from `3.1.3` to `8.0.22` (*recommended for .NET 8.0*)
  - Microsoft.EntityFrameworkCore.Tools should be updated from `3.1.3` to `8.0.22` (*recommended for .NET 8.0*)

#### src\Web\Web.csproj modifications

Project properties changes:
  - Target framework should be changed from `netcoreapp3.1` to `net8.0`

NuGet packages changes:
  - Microsoft.AspNetCore.Diagnostics.EntityFrameworkCore should be updated from `3.1.3` to `8.0.22` (*recommended for .NET 8.0*)
  - Microsoft.AspNetCore.Identity.EntityFrameworkCore should be updated from `3.1.3` to `8.0.22` (*recommended for .NET 8.0*)
  - Microsoft.AspNetCore.Identity.UI should be updated from `3.1.3` to `8.0.22` (*recommended for .NET 8.0*)
  - Microsoft.AspNetCore.Mvc.NewtonsoftJson should be updated from `3.1.4` to `8.0.22` (*recommended for .NET 8.0*)
  - Microsoft.EntityFrameworkCore.InMemory should be updated from `3.1.3` to `8.0.22` (*recommended for .NET 8.0*)
  - Microsoft.EntityFrameworkCore.Sqlite should be updated from `3.1.3` to `8.0.22` (*recommended for .NET 8.0*)
  - Microsoft.EntityFrameworkCore.SqlServer should be updated from `3.1.3` to `8.0.22` (*recommended for .NET 8.0*)
  - Microsoft.EntityFrameworkCore.Tools should be updated from `3.1.3` to `8.0.22` (*recommended for .NET 8.0*)
  - Microsoft.VisualStudio.Web.CodeGeneration.Design should be updated from `3.1.2` to `8.0.7` (*recommended for .NET 8.0*)

#### tests\UnitTests\UnitTests.csproj modifications

Project properties changes:
  - Target framework should be changed from `netcoreapp3.1` to `net8.0`
