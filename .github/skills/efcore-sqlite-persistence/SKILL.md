---
name: efcore-sqlite-persistence
description: 'Use when migrating the Parking Garage Management System from in-memory runtime storage to EF Core code-first persistence with SQLite for the app and in-memory data for tests. Covers entity modeling, DbContext setup, seed data, migrations, indexing, and test-provider branching for stretch features such as search, billing, and spot-type rules.'
argument-hint: 'What persistence slice or feature should be added?'
---
# EF Core SQLite Persistence

Use this skill when the Parking Garage Management System needs durable application data, richer querying, or stretch-feature support such as license-plate search, pricing, or spot compatibility rules.

## Outcome

- The application uses EF Core in code-first mode with SQLite as the runtime database.
- Seed data is stored through startup seeding so local development starts from a known baseline without hard-coding all sample data into model configuration.
- Tests use in-memory data by default so behavior tests stay fast and isolated.
- Schema choices support common lookups with explicit indexes instead of relying on default table scans.
- Existing Carter modules and business-focused services keep their responsibilities while persistence details move behind them.

## When to Use

- Replace the in-memory runtime service with persistent storage.
- Add stretch features that need querying or history beyond a process lifetime.
- Introduce EF Core migrations, seed data, or indexes.
- Add repositories or data access services behind the current business interfaces.

## Procedure

1. Start from the feature slice being added.
Write or extend tests first for the behavior that needs persistence support, not for the entire storage layer at once.

2. Preserve the current business boundaries.
Keep the Carter modules dependent on business-focused interfaces such as layout, parking spot management, and car tracking. Add persistence implementations behind those contracts instead of letting HTTP handlers talk directly to `DbContext`.

3. Introduce EF Core in code-first mode.
Add the SQLite provider, create a `DbContext`, and map entities with explicit configuration classes when rules or indexes are non-trivial.

4. Model persistence around real query patterns.
Persist floors, bays, parking spots, and parking sessions so the schema supports:
- parking spot lookup by spot ID
- availability queries
- car lookup by license plate number
- active session lookup by assigned spot
- historical session queries by check-in and check-out timestamps

5. Keep runtime and test storage separate.
- Application runtime: SQLite database file via EF Core
- Tests: in-memory data provider by default
- If a test depends on relational behaviors such as unique constraints or translation quirks, add a smaller SQLite in-memory test slice instead of forcing all tests to use the file database

6. Seed useful development data through startup seeding.
Seed enough floors, bays, parking spots, and optional active or historical sessions to exercise normal development flows. Keep seed data deterministic and idempotent, and make the seeding logic safe to rerun.

7. Add indexes based on expected use frequency.
Default candidates for indexing:
- unique index on parking spot ID
- unique composite index on floor, bay, and spot number
- index or unique constraint on active car license plate lookups
- index on assigned spot ID for active parking sessions
- index on check-in timestamp for reporting or billing queries
- avoid adding standalone indexes on low-value columns unless they match a real query pattern

8. Keep domain rules in the business layer.
Persistence should store and query state, but invariants such as double assignment prevention, missing-floor handling, and check-out rules should remain enforced in business services.

9. Create and review migrations deliberately.
Generate the initial migration only after the model is coherent enough to support the next feature slice. Review generated indexes, constraints, nullability, and cascade behavior before accepting the migration.

10. Validate in the narrowest useful way.
Run the relevant xUnit tests first, then the broader test project. Only after behavior passes should you inspect schema artifacts or broaden coverage.

## Decision Points

- If the feature is simple CRUD or availability tracking, prefer direct EF-backed service implementations and avoid adding a repository layer just for indirection.
- If query logic becomes complex or reused across business services, extract focused query or repository components rather than expanding one service class indefinitely.
- If test failures come from relational differences between the EF Core InMemory provider and SQLite, keep fast InMemory tests for most behavior and add a small relational test slice for the affected scenarios.

## Quality Checks

- Runtime data survives process restarts through SQLite.
- Tests stay isolated and do not depend on the application database file.
- Seed data does not create duplicates across runs.
- Frequently queried columns have deliberate indexes or constraints.
- Migrations are code-first and checked into the project.
- Carter modules remain thin orchestration layers.
- Business rules still live behind the small business-focused interfaces.

## Suggested Implementation Order

1. Add EF Core packages, `DbContext`, and entity configurations.
2. Add the initial migration and SQLite runtime wiring.
3. Seed deterministic development data.
4. Swap the in-memory runtime implementation behind the existing interfaces.
5. Keep tests on in-memory data and add targeted relational tests only where needed.
6. Add indexes and constraints once the query patterns are exercised by tests.