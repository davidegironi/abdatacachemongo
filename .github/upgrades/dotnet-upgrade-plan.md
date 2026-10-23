# .NET 8.0 Upgrade Plan

## Execution Steps

Execute steps below sequentially one by one in the order they are listed.

1. Validate that a .NET 8.0 SDK required for this upgrade is installed on the machine and if not, help to get it installed.
2. Ensure that the SDK version specified in global.json files is compatible with the .NET 8.0 upgrade.
3. Upgrade ABDataCacheMongo\ABDataCacheMongo.csproj
4. Upgrade ABDataCacheMongoSer\ABDataCacheMongoSer.csproj
5. Upgrade ABDataCacheMongo.Test\ABDataCacheMongo.Test.csproj
6. Run unit tests to validate upgrade in ABDataCacheMongo.Test\ABDataCacheMongo.Test.csproj.

## Settings

This section contains settings and data used by execution steps.

### Excluded projects

No projects are explicitly excluded.

### Aggregate NuGet packages modifications across all projects

NuGet packages used across all selected projects or their dependencies that need version updates in projects that reference them.

| Package Name          | Current Version | New Version | Description                                      |
|:----------------------|:---------------:|:-----------:|:-------------------------------------------------|
| mongocsharpdriver     | 2.30.0          | 2.30.0      | Analysis recommends replacing the deprecated package with mongocsharpdriver 2.30.0. |
| MSTest.TestAdapter    | 1.4.0           | 4.5.1       | Replace deprecated test adapter package.        |
| MSTest.TestFramework  | 1.4.0           | 4.5.1       | Replace deprecated test framework package.      |

### Project upgrade details

#### ABDataCacheMongo\ABDataCacheMongo.csproj modifications

Project properties changes:
- Preserve the requested target frameworks `net472;netcoreapp3.1;net8.0`. The analyzer suggested appending another `net8.0`, which would duplicate an existing target framework and is not part of the requested target list.

NuGet packages changes:
- `mongocsharpdriver` should be replaced per analysis with `mongocsharpdriver` version `2.30.0` (the same package ID and version were returned as the recommendation; verify against the Mongo reference project and avoid introducing a redundant change).

Other changes:
- Match MongoDB library references and conditional package-reference style to the `ABMongoData` sample, using the same Mongo libraries for .NET Framework and modern .NET targets.
- Split/package-reference handling by target framework as requested.

#### ABDataCacheMongoSer\ABDataCacheMongoSer.csproj modifications

Project properties changes:
- Preserve the requested target frameworks `net472;netcoreapp3.1;net8.0`. The analyzer suggested adding `net8.0-windows`; this differs from the requested target list and should not be introduced without an explicit requirement.

Other changes:
- Apply the `AvioBrain.Service` service-project pattern from the supplied `ABService` sample solution while retaining compatibility with all requested target frameworks.

#### ABDataCacheMongo.Test\ABDataCacheMongo.Test.csproj modifications

Project properties changes:
- Preserve the requested target frameworks `net472;netcoreapp3.1;net8.0`. The analyzer suggested appending another `net8.0`, which would duplicate an existing target framework.

NuGet packages changes:
- Update `MSTest.TestAdapter` from `1.4.0` to `4.5.1` (deprecated package recommendation).
- Update `MSTest.TestFramework` from `1.4.0` to `4.5.1` (deprecated package recommendation).
- Apply the Mongo package recommendation only if inspection confirms an actual supported replacement; the analyzer returned the same package ID and version.

Other changes:
- Verify test dependencies and references across all three target frameworks.