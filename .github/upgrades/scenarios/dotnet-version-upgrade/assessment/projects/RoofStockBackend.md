# RoofStockBackend.csproj

[← Back to the assessment index](../../assessment.md)

## Project Info

- **Current Target Framework:** net8.0
- **Proposed Target Framework:** net10.0
- **SDK-style**: True
- **Project Kind:** AspNetCore
- **Dependencies**: 0
- **Dependants**: 0
- **Number of Files**: 72
- **Number of Files with Incidents**: 3
- **Lines of Code**: 4936
- **Estimated LOC to modify**: 7+ (at least 0,1% of the project)

## Dependency Graph

Legend:
📦 SDK-style project
⚙️ Classic project

```mermaid
flowchart TB
    subgraph current["RoofStockBackend.csproj"]
        MAIN["<b>📦&nbsp;RoofStockBackend.csproj</b><br/><small>net8.0</small>"]
        click MAIN "../projects/RoofStockBackend.md"
    end

```

## API Compatibility

| Category | Count | Impact |
| :--- | :---: | :--- |
| 🔴 Binary Incompatible | 6 | High - Require code changes |
| 🟡 Source Incompatible | 1 | Medium - Needs re-compilation and potential conflicting API error fixing |
| 🔵 Behavioral change | 0 | Low - Behavioral changes that may require testing at runtime |
| ✅ Compatible | 5597 |  |
| ***Total APIs Analyzed*** | ***5604*** |  |

## NuGet Package Issues

| Package | Current Version | Suggested Version | Severity | Issue |
| :--- | :---: | :---: | :---: | :--- |
| Microsoft.AspNetCore.Authentication.JwtBearer | 8.0.15 | 10.0.16 | 🟡 Potential | Recomenda-se a atualização do pacote NuGet |
| Microsoft.EntityFrameworkCore | 9.0.3 | 10.0.16 | 🟡 Potential | Recomenda-se a atualização do pacote NuGet |
| Microsoft.EntityFrameworkCore.SqlServer | 9.0.3 | 10.0.16 | 🟡 Potential | Recomenda-se a atualização do pacote NuGet |

Every project affected by these packages, and the versions the repository settles on: [aggregate NuGet packages](../nuget/aggregate-packages.md).

## Project Technologies and Features

| Technology | Issues | Percentage | Migration Path |
| :--- | :---: | :---: | :--- |
| IdentityModel & Claims-based Security | 6 | 85,7% | Windows Identity Foundation (WIF), SAML, and claims-based authentication APIs that have been replaced by modern identity libraries. WIF was the original identity framework for .NET Framework. Migrate to Microsoft.IdentityModel.* packages (modern identity stack). |

