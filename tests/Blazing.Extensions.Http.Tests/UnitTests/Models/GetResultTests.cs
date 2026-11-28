namespace Blazing.Extensions.Http.Tests.UnitTests.Models;

[Trait("Category", "Unit")]
public class GetResultTests
{
    [Fact]
    public void Ok_WithDefaultStatusCode_ReturnsSuccess()
    {
        // Act
        var result = GetResult.Ok();

        // Assert
        result.IsSuccess.ShouldBeTrue();
        result.StatusCode.ShouldBe(HttpStatusCode.OK);
        result.ErrorMessage.ShouldBeNull();
        result.Exception.ShouldBeNull();
    }

    [Fact]
    public void Ok_WithExplicitStatusCode_ReturnsSuccessWithGivenCode()
    {
        // Act
        var result = GetResult.Ok(HttpStatusCode.NoContent);

        // Assert
        result.IsSuccess.ShouldBeTrue();
        result.StatusCode.ShouldBe(HttpStatusCode.NoContent);
    }

    [Fact]
    public void Failed_WithStatusCodeAndMessage_ReturnsFailure()
    {
        // Act
        var result = GetResult.Failed(HttpStatusCode.NotFound, "Not Found: /missing");

        // Assert
        result.IsSuccess.ShouldBeFalse();
        result.StatusCode.ShouldBe(HttpStatusCode.NotFound);
        result.ErrorMessage.ShouldBe("Not Found: /missing");
        result.Exception.ShouldBeNull();
    }

    [Fact]
    public void Failed_WithNullStatusCode_StatusCodeIsNull()
    {
        // Act
        var result = GetResult.Failed(null, "Cancelled");

        // Assert
        result.IsSuccess.ShouldBeFalse();
        result.StatusCode.ShouldBeNull();
        result.ErrorMessage.ShouldBe("Cancelled");
    }

    [Fact]
    public void Failed_WithException_CapturesException()
    {
        // Arrange
        var ex = new InvalidOperationException("network failure");

        // Act
        var result = GetResult.Failed(null, ex.Message, ex);

        // Assert
        result.Exception.ShouldBeSameAs(ex);
        result.ErrorMessage.ShouldBe("network failure");
        result.IsSuccess.ShouldBeFalse();
    }

    [Fact]
    public void Ok_IsAssignableToResultBase()
    {
        // Act
        var result = GetResult.Ok();

        // Assert
        result.ShouldBeAssignableTo<ResultBase>();
    }

    [Fact]
    public void Ok_ErrorMessageAndExceptionAreNull()
    {
        // Act
        var result = GetResult.Ok(HttpStatusCode.OK);

        // Assert
        result.ErrorMessage.ShouldBeNull();
        result.Exception.ShouldBeNull();
    }

    [Theory]
    [InlineData(HttpStatusCode.BadRequest)]
    [InlineData(HttpStatusCode.Unauthorized)]
    [InlineData(HttpStatusCode.Forbidden)]
    [InlineData(HttpStatusCode.InternalServerError)]
    public void Failed_VariousStatusCodes_CapturesCorrectCode(HttpStatusCode code)
    {
        // Act
        var result = GetResult.Failed(code, "error");

        // Assert
        result.IsSuccess.ShouldBeFalse();
        result.StatusCode.ShouldBe(code);
    }
}
