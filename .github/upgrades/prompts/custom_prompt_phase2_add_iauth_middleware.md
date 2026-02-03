# Scenario title

Add IAuthService and middleware short-circuit at the end of Phase 2

Scenario highlevel description.

Towards the end of Phase 2, after all Phase 2 endpoints are implemented and covered by tests, add a centralized authorization service (IAuthService), an authorization middleware that can short-circuit unauthorized requests early in the pipeline, and migrate existing ownership/authorization logic out of handlers into the new service. Ensure the repository maintainers have clear instructions on what to implement, how to test it, and how the current logic should be preserved during the migration.

Scenario highlevel instructions to be used across all steps below.

- Keep behavior identical while migrating: handlers currently perform ownership checks by comparing `IUserContext.UserId` to entity owner ids and return domain errors such as `Recipe.Unauthorised` (see `tests/Application.Tests/Recipes/GetById/GetRecipeByIdQueryHandlerTests.cs`).
- Implement the `IAuthService` interface in `Application.Abstractions.Authentication` and a concrete implementation in the infrastructure project (e.g., `Infrastructure.Authentication`). The implementation should use `IUserContext` to read the current user where necessary.
- Add an authorization middleware (or Functions/HTTP pipeline equivalent) that can short-circuit requests for endpoints that are protected. The middleware should call into `IAuthService` for checks that can be decided from the request context.
- Refactor handlers to call `IAuthService` for ownership/authorization checks. Keep domain error codes the same so existing tests and API contracts are preserved.
- Update unit tests to mock `IAuthService` instead of doing inline ownership mocks; add unit tests for `IAuthService` behavior.
- Register the new service in DI and add any required configuration.

Repository state (collected during prompt creation)

- Solution path: `C:\Users\bradu\source\repos\cooking-app-be\CookingApp.slnx`
- Repository root: `C:\Users\bradu\source\repos\cooking-app-be`
- Current branch: `feature-Phase2-GetAllRecipes`
- Has pending changes: `true`

## Step 1: Verify Phase 2 endpoints and tests

Make sure all Phase 2 endpoints are implemented and have unit tests (both `Functions.Tests` and `Application.Tests`) and that tests for current ownership logic are present. Fix any failing tests first. Example: `tests/Application.Tests/Recipes/GetById/GetRecipeByIdQueryHandlerTests.cs` contains ownership expectations that must be preserved during migration.

## Step 2: Define `IAuthService` and domain contract

- Add an interface `IAuthService` to `Application.Abstractions.Authentication` that contains methods for common checks, for example:

```
public interface IAuthService
{
    Task<Result> EnsureOwnerAsync(Guid resourceOwnerId, CancellationToken cancellationToken = default);
    Task<Result> EnsureCanEditAsync(Guid resourceOwnerId, CancellationToken cancellationToken = default);
    Task<Result> AuthorizeAsync(string policy, CancellationToken cancellationToken = default);
}
```

- The `Result` type should follow existing project patterns (success/failure + error code) so handlers receive the same domain error codes when checks fail.
- Implement a concrete class `AuthService` in `Infrastructure.Authentication` that uses `IUserContext` and any other user/role data needed.

## Step 3: Add authorization middleware (short-circuit)

- Add middleware in the Functions or API layer that runs before handlers to evaluate request-level policies for endpoints that can be decided from request metadata (e.g., public vs protected endpoints).
- The middleware should call `IAuthService.AuthorizeAsync` and, when authorization fails, short-circuit and return the appropriate HTTP response (401/403) but also map to domain errors when relevant.
- Make the middleware opt-in per-endpoint via a lightweight attribute or metadata so only protected endpoints trigger it.

## Step 4: Migrate handlers to use `IAuthService`

- Replace inline ownership checks such as `if (userContext.UserId != recipe.OwnerId) return Result.Failure("Recipe.Unauthorised");` with calls to `IAuthService.EnsureOwnerAsync(recipe.OwnerId)` and propagate the `Result` returned by the service.
- Keep error codes (`Recipe.Unauthorised`, `Recipe.NotFound`, etc.) unchanged.
- Update unit tests for handlers to mock `IAuthService` instead of `IUserContext` ownership checks. Add tests for the `AuthService` implementation itself.

## Step 5: DI registration and test updates

- Register `IAuthService` and middleware in the Functions or API startup/DI composition root.
- Update unit tests to mock `IAuthService`. If tests still rely on `IUserContext` for obtaining the current user id, keep `IUserContext` but make `IAuthService` the primary place for authorization logic. Tests should assert same domain errors as before.

## Step 6: Verify and iterate

- Run the full test suite and ensure all tests still pass.
- Add integration tests if possible to validate middleware short-circuit behavior.
- Document any decisions or deviations from the plan in the repository README or a CONTRIBUTING note.


</PROMPT_TEMPLATE>