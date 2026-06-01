---
name: fluentvalidation-api-models
description: 'Use when adding or changing API request validation in the Parking Garage Management System. Covers FluentValidation setup for Carter minimal APIs, validator placement for request contracts, consistent validation failure responses, and test-first validation of API models without moving business rules into HTTP handlers.'
argument-hint: 'Which API model or endpoint needs validation?'
---
# FluentValidation API Models

Use this skill when API request contracts need structured validation beyond basic null checks, especially as the parking garage API grows into search, billing, spot-type, and persistence-backed features.

## Outcome

- API request models are validated with FluentValidation instead of scattered inline checks.
- Carter modules stay thin and delegate validation consistently.
- Validators target request DTOs in the contracts layer, not domain entities or response models.
- Validation failures return a predictable HTTP error shape before business services execute.
- Tests cover both accepted and rejected request payloads.

## When to Use

- Add validation to create or update request models.
- Replace ad hoc string or range checks in minimal API handlers.
- Introduce rules for new stretch-feature inputs such as search, billing, or spot compatibility.
- Standardize model validation across Carter modules.
- Use IValidator<T> to validate request models
- Avoid using FluentValidation in API integration tests since we are using the integration tests instead of unit tests for the API layer.

## Procedure

1. Start from the request contract that enters an endpoint.
Write or extend tests for the invalid payloads that should be rejected and the valid payloads that should still reach the business service.

2. Validate API models, not domain models.
Use FluentValidation for transport-level rules on request DTOs such as required values, length, format, allowed enums, and simple cross-field checks. Keep business invariants in the business services.

3. Add FluentValidation packages and registration once.
Register FluentValidation with the application so validators can be resolved from dependency injection. Keep package wiring in startup code, not inside individual modules.

4. Place validators in a dedicated validation area near the API contract surface.
Create one validator per request DTO. Prefer a central area such as `garage/Validation` so validators are easy to find from contracts and modules and follow one consistent discovery path.

5. Keep Carter modules thin with a shared validation execution pattern.
Do not embed rule chains directly inside endpoint handlers. Prefer a reusable endpoint filter or shared helper so each module validates the request and returns a consistent failure response before calling the business service.

6. Keep rules readable and explicit.
Use FluentValidation rules for:
- required fields such as floor, bay, spot ID, spot number, and license plate number
- length boundaries for identifiers
- allowed status values or enums
- simple format checks such as trimmed non-empty identifiers
- basic cross-field checks that belong to request shape, not business state

7. Return predictable validation failures.
Map validation failures to a consistent client-visible response, preferably problem details or a stable validation error payload, so clients can inspect field-level messages.

8. Avoid moving business rules into validators.
Rules such as duplicate occupancy, missing referenced layout entities, or active-session conflicts must remain in the business layer, even if validation also exists at the request level.

9. Reuse shared validation fragments carefully.
Extract shared rule helpers only when multiple request models genuinely use the same constraints. Do not over-abstract small rule sets.

10. Validate with focused tests first.
Run the smallest affected API or contract tests first, then the broader xUnit test project.

## Decision Points

- If validation is purely shape- and format-based, keep it in FluentValidation.
- If validation depends on current application state or persistence, keep it in business services and test it there.
- If multiple modules repeat the same validation execution pattern, introduce a shared endpoint filter or helper instead of hand-validating every endpoint.
- If only one request model uses a rule set, prefer a local validator over a shared abstraction.

## Quality Checks

- Every public request DTO that needs non-trivial validation has a dedicated validator.
- Carter modules do not accumulate inline validation branches.
- Validation failures are consistent across modules.
- Domain and persistence rules are not duplicated in validators without reason.
- Valid requests still flow to the same business interfaces as before.
- Tests cover at least one invalid and one valid payload for each new validator.

## Suggested Implementation Order

1. Add FluentValidation packages and DI registration.
2. Add a shared validation filter or helper for Carter modules.
3. Add validators for current request DTOs starting with the most error-prone endpoints.
4. Standardize validation failure responses.
5. Add or refine tests for valid and invalid payloads.
6. Extract shared validation helpers only after repetition is proven.