using Functions.Infrastructure;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using SharedKernel;

namespace Functions.Tests.Infrastructure;

public class CustomResultsTests
{
    [Fact]
    public void Problem_WithValidationError_ReturnsBadRequest()
    {
        // Arrange
        var errors = new[]
        {
            new Error("Field.Invalid", "Field is invalid", ErrorType.Validation)
        };
        var validationError = new ValidationError(errors);
        var result = Result.Failure<Guid>(validationError);

        // Act
        var actionResult = CustomResults.Problem(result);

        // Assert
        var objectResult = Assert.IsType<ObjectResult>(actionResult);
        Assert.Equal(StatusCodes.Status400BadRequest, objectResult.StatusCode);
        
        var problemDetails = Assert.IsType<ProblemDetails>(objectResult.Value);
        Assert.Equal("Validation.General", problemDetails.Title);
        Assert.Equal(StatusCodes.Status400BadRequest, problemDetails.Status);
    }

    [Fact]
    public void Problem_WithNotFoundError_ReturnsNotFound()
    {
        // Arrange
        var error = Error.NotFound("User.NotFound", "User was not found");
        var result = Result.Failure<Guid>(error);

        // Act
        var actionResult = CustomResults.Problem(result);

        // Assert
        var objectResult = Assert.IsType<ObjectResult>(actionResult);
        Assert.Equal(StatusCodes.Status404NotFound, objectResult.StatusCode);
        
        var problemDetails = Assert.IsType<ProblemDetails>(objectResult.Value);
        Assert.Equal("User.NotFound", problemDetails.Title);
    }

    [Fact]
    public void Problem_WithConflictError_ReturnsConflict()
    {
        // Arrange
        var error = Error.Conflict("User.EmailNotUnique", "Email already exists");
        var result = Result.Failure<Guid>(error);

        // Act
        var actionResult = CustomResults.Problem(result);

        // Assert
        var objectResult = Assert.IsType<ObjectResult>(actionResult);
        Assert.Equal(StatusCodes.Status409Conflict, objectResult.StatusCode);
    }

    [Fact]
    public void Problem_WithGenericError_ReturnsBadRequest()
    {
        // Arrange
        var error = Error.Problem("Generic.Error", "Something went wrong");
        var result = Result.Failure<Guid>(error);

        // Act
        var actionResult = CustomResults.Problem(result);

        // Assert
        var objectResult = Assert.IsType<ObjectResult>(actionResult);
        Assert.Equal(StatusCodes.Status400BadRequest, objectResult.StatusCode);
    }

    [Fact]
    public void Problem_WithSuccessResult_ThrowsException()
    {
        // Arrange
        var result = Result.Success(Guid.NewGuid());

        // Act & Assert
        Assert.Throws<InvalidOperationException>(() => CustomResults.Problem(result));
    }

    [Fact]
    public void Problem_WithValidationError_IncludesErrorsInExtensions()
    {
        // Arrange
        var errors = new[]
        {
            new Error("Email.Invalid", "Email is invalid", ErrorType.Validation),
            new Error("Password.TooShort", "Password is too short", ErrorType.Validation)
        };
        var validationError = new ValidationError(errors);
        var result = Result.Failure<Guid>(validationError);

        // Act
        var actionResult = CustomResults.Problem(result);

        // Assert
        var objectResult = Assert.IsType<ObjectResult>(actionResult);
        var problemDetails = Assert.IsType<ProblemDetails>(objectResult.Value);
        
        Assert.True(problemDetails.Extensions.ContainsKey("errors"));
    }
}
