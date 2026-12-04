# Copilot Instructions

## Project Guidelines
- User follows a TDD workflow for backend development using xUnit and Moq. They prefer writing failing tests first and iterating (Red-Green-Refactor). Tests should be comprehensive with helper methods for creating test data.
- User will work entirely with TDD for Phase Two and prefers xUnit, Moq, and clean architecture. They will implement Phase Two endpoints first, then add AutoMapper and authorization behaviour later. They prefer function-level tests in Functions.Tests and application-level tests in Application.Tests.
- User wants all tests going forward to use common folder data setup and be similar to `GetByIdTests` in `Functions.Tests/Endpoints/Recipes`, leveraging shared builders and `HttpHelper`.
- User prefers a Word-friendly, simple Phase Two plan and will use TDD for backend. They want a basic step-by-step checklist for implementing CRUD endpoints for Users and Recipes, with authentication added after the endpoints.
- At the end of Phase Two, user will add an authorization service (IAuthorizationService), ResourceAuthorizationService, RequireAuth attribute, middleware short-circuiting, DI registration, and refactor handlers to use the service. They will use TDD for this work and ensure repository instructions include this plan and describe required steps and current logic. This detailed plan will be saved as `docs/AUTHORIZATION_PLAN.md`.
- User prefers a simple explicit-fields PATCH approach for updating recipes, utilizing nullable scalar fields and explicit lists such as `InstructionsToAppend`, `InstructionsToReplace`, `InstructionsToUpdate`, `IngredientsToAdd`, `IngredientsToUpdate`, and `RemoveIngredientIds` for partial updates. User chose full-replace semantics for PATCH updates: if the client provides `Instructions` or `Ingredients` collections, the server will replace those collections entirely. The user does not want `IfUnmodifiedSince` (optimistic concurrency) for now and does not use any concurrency token for their EF entities.
- User prefers using collection-level Postman variables for `baseUrl` and JWT token for testing APIs.
- User plans to defer implementing recipe search until Phase 3 when adding a boolean `Recipe.IsPublic` field; search is not useful before public visibility is introduced.
- User plans to add an `isPublic` flag on recipes and allow guest (unauthenticated) users to view public recipes. The `GetAllRecipesQuery` having no auth check is intentional for this future use case.

## Task Management
- User's mail account is IMAP/SMTP (no Exchange mailbox). They cannot import Outlook Tasks into Microsoft To Do; recommend using Power Automate or Microsoft Graph (PowerShell) to create To Do tasks from CSV.