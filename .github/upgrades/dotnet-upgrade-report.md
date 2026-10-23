# .NET 8 Upgrade Report

## NuGet Packages

| Package Name         | Old Version | New Version | Commit Id |
|:---------------------|:-----------:|:-----------:|:----------|
| MSTest.TestAdapter   | 1.4.0       | 4.5.1       | 276f0346  |
| MSTest.TestFramework | 1.4.0       | 4.5.1       | 8fb0f178  |

## All commits

| Commit ID | Description |
|:----------|:------------|
| b8df79c4  | Commit upgrade plan |
| 89030b02  | Migrate Mongo queries to typed filter/sort builders; project build and validation passed |
| f46cc856  | Commit changes before fixing errors |
| 70ed1a34  | Refactor Mongo remove/count calls to current MongoDB.Driver APIs |
| 7b11150f  | Add Mongo builders namespace during intermediate query migration |
| ede63ec6  | Convert Mongo find/sort logic to builder APIs |
| 8fb0f178  | Update MSTest.TestFramework to 4.5.1 |
| 276f0346  | Update MSTest.TestAdapter to 4.5.1 |

## Project feature upgrades

### ABDataCacheMongo

MongoDB removal and count operations use `DeleteMany` and `CountDocuments`. The remaining legacy `Query`/`IMongoQuery`/`SortBy` usage in `GetMany` was replaced with `Builders<DataCaches>.Filter`, `FilterDefinition<DataCaches>`, and typed sort-builder calls, following the `ABMongoData` style. The Mongo project built and passed project validation.

### ABDataCacheMongoSer

Reviewed against the `ABService` sample. The existing conditional framework references and service entry-point patterns were already consistent with the sample. The service project built and passed project validation.

## Next steps

- Resolve the test-runner limitation and rerun tests for `ABDataCacheMongo.Test.csproj`. Two test-run attempts returned an empty project summary (`AllSucceeded: false`). The test project itself built successfully.

## Token and cost usage

Token counts and model execution cost were not available in the upgrade telemetry.