---
description: "Use when creating or modifying an xUnit test project for the Parking Garage Management System. Covers .NET test project structure, naming, xUnit test organization, and test style for ASP.NET Core and application-domain code."
name: "Dotnet xUnit Testing"
applyTo: "**/*Tests.csproj, **/*.Tests/**/*.cs, **/*Tests/**/*.cs"
---
# Dotnet Testing

- Create a dedicated .NET test project instead of mixing tests into the application project.
- Use xUnit as the default test framework unless a prompt explicitly requires otherwise.
- Name the test project after the production project with a `.Tests` suffix when there is a single main application project.
- Keep the test project focused on automated tests only: no production-only helpers, startup code, or runtime configuration that belongs in the app project.
- Mirror the production namespace and folder structure when it helps readers locate the behavior under test quickly.

## Structure

- Organize tests by behavior or feature slice, not by arbitrary utility categories.
- Keep API tests separate from pure domain or service tests.
- Put shared test fixtures, builders, and fake implementations in clearly named support folders such as `TestDoubles`, `Builders`, or `Fixtures`.
- Prefer small, local test data setup over large global fixtures unless the setup cost is high and repeated.

## Naming

- Name test files after the production type or feature they cover.
- Name test classes after the subject under test, optionally with a scenario suffix when a file covers one narrow behavior.
- Name test methods to describe behavior, condition, and expected outcome in plain language.
- Avoid vague names such as `Test1`, `ShouldWork`, or `CanHandleStuff`.

## Test Style

- Follow TDD: start with a failing test for the next behavior change, then implement the minimum production code to pass it.
- Use xUnit `[Fact]` for fixed scenarios and `[Theory]` with inline or member data when behavior should be validated across multiple inputs.
- Keep each test focused on one behavior decision.
- Use clear arrange, act, assert structure even when the framework does not require section comments.
- Prefer deterministic tests with explicit inputs, fixed timestamps through abstractions, and no dependency on test execution order.
- Mock only at architectural boundaries. Prefer real domain objects and simple fakes over deep mock setups.
- Assert externally visible behavior and important state changes rather than internal implementation details.
- Cover both happy paths and rule-enforcement failures.
- Use xUnit fixtures sparingly. Prefer constructor setup for simple shared context and collection fixtures only when integration setup is expensive.

## API Testing

- Add endpoint tests for route behavior, status codes, and JSON payload shape.
- Add focused tests for invalid requests and domain rule violations.
- Keep API test payloads readable and close to real client usage.
- When testing parking flows, verify both the HTTP result and the resulting spot or car state changes.

## Parking Garage Coverage

- Add tests for floor and bay management flows.
- Add tests for parking spot creation, updates, full listing, and available-only listing.
- Add tests for check-in and check-out flows, including timestamp handling.
- Add tests for failure cases such as unknown spots, unknown license plates, occupied spots, and no available spots.

## Maintenance

- Remove or rewrite tests that only duplicate lower-level coverage without adding confidence.
- Keep helper abstractions simple; if a builder or fixture hides important intent, inline the setup instead.
- Refactor test code when repetition obscures the behavior being verified.
- Avoid creating methods which are only called by one test method; if the helper is not shared, it may be clearer to keep the logic in the test method itself.
- Avoid creating methods that only have 1 or 2 lines of code