---
description: "Use when building or modifying the Parking Garage Management System Web API in ASP.NET Core. Covers TDD-first development, parking spot and car tracking domain rules, REST endpoint design, and clean project structure for this initial version."
name: "Parking Garage API"
applyTo: "garage/**/*.cs"
---
# Parking Garage API

- Build the initial version as a RESTful ASP.NET Core Web API using JSON request and response bodies.
- Use TDD as the default workflow: write or update a failing test first, implement the smallest code change to pass it, then refactor.
- Replace the starter weather forecast example with parking garage functionality; do not keep placeholder sample endpoints.
- Keep the first version focused on working core behavior over infrastructure. Use in-memory persistence for v1 unless the prompt explicitly asks to introduce a database.
- Keep the structure clean and easy to grow: separate API contracts, domain models, and business logic instead of placing all behavior directly in endpoint handlers.

## Core Domain

- Model garage layout explicitly: floors contain bays, and bays contain parking spots.
- Every parking spot must have a unique spot identifier plus floor, bay, spot number, and availability status.
- Model car parking state with license plate number, assigned spot identifier, and check-in timestamp.
- Support check-out by freeing the assigned spot and recording the check-out timestamp.
- Preserve domain invariants in code: a car cannot check in without an available spot, an occupied spot cannot be assigned twice, and checking out must release the same spot that was assigned.

## API Behavior

- Treat floor and bay management as core v1 behavior. Provide create and update flows for floors and bays when building the initial feature set.
- Provide create and update flows for parking spots as part of layout management.
- Always support listing all parking spots with availability status.
- Always support listing only available parking spots.
- Always support updating a spot status between available and occupied.
- Always support checking a car in by assigning an available spot.
- Always support checking a car out by freeing the assigned spot.
- Use clear resource-oriented routes, consistent HTTP status codes, and problem details for invalid operations.

## Design Defaults

- Prefer minimal APIs only if the endpoint surface remains readable; move logic into services or handlers once an endpoint does more than simple orchestration.
- Keep request and response DTOs explicit instead of binding domain entities directly to HTTP contracts.
- Use deterministic time handling behind an abstraction when time-dependent behavior affects tests.
- Keep identifiers and status values explicit and readable; avoid magic strings scattered through handlers.

## Testing

- Add tests alongside each behavior slice before implementation.
- Cover happy-path and rule-enforcement scenarios for spot listing, availability filtering, status updates, check-in, and check-out.
- Include tests for edge cases such as no available spots, duplicate occupancy, and unknown license plates or spot identifiers.
- If stretch goals are implemented, add focused tests for search, spot-type compatibility, or billing rules before writing production code.

## Stretch Goals

- Do not implement stretch goals unless the prompt asks for them or the core behavior is already complete and verified.
- Stretch goals include license-plate search, spot sizes and compatibility rules, rate calculation, EV charging or other special spot features, and specialized pricing models.