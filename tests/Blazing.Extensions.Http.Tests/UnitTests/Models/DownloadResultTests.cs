namespace Blazing.Extensions.Http.Tests.UnitTests.Models;

[Trait("Category", "Unit")]
public class DownloadResultTests
{
    private static readonly Uri TestUrl = new("https://example.com/large-file.zip");

    [Fact]
    public void Ok_WithDefaultStatusCode_ReturnsSuccess()
    {
        // Act
        var result = DownloadResult.Ok();

        // Assert
        result.IsSuccess.ShouldBeTrue();
        result.StatusCode.ShouldBe(HttpStatusCode.OK);
        result.ResumeToken.ShouldBeNull();
        result.ErrorMessage.ShouldBeNull();
        result.Exception.ShouldBeNull();
    }

    [Fact]
    public void Ok_With206PartialContent_ReturnsSuccess()
    {
        // Act
        var result = DownloadResult.Ok(HttpStatusCode.PartialContent);

        // Assert
        result.IsSuccess.ShouldBeTrue();
        result.StatusCode.ShouldBe(HttpStatusCode.PartialContent);
        result.ResumeToken.ShouldBeNull();
    }

    [Fact]
    public void Failed_WithStatusCodeAndMessage_ReturnsFailure()
    {
        // Act
        var result = DownloadResult.Failed(HttpStatusCode.NotFound, "Not Found: /file");

        // Assert
        result.IsSuccess.ShouldBeFalse();
        result.StatusCode.ShouldBe(HttpStatusCode.NotFound);
        result.ErrorMessage.ShouldBe("Not Found: /file");
        result.ResumeToken.ShouldBeNull();
    }

    [Fact]
    public void Failed_WithStatus200WhenRangeRequested_CapturesRangeNotSupported()
    {
        // Act
        var result = DownloadResult.Failed(HttpStatusCode.OK, "Server does not support Range requests");

        // Assert
        result.IsSuccess.ShouldBeFalse();
        result.StatusCode.ShouldBe(HttpStatusCode.OK);
        result.ErrorMessage.ShouldNotBeNull().ShouldContain("Range");
        result.ResumeToken.ShouldBeNull();
    }

    [Fact]
    public void Failed_WithNullStatusCode_StatusCodeIsNull()
    {
        // Act
        var result = DownloadResult.Failed(null, "Network error");

        // Assert
        result.IsSuccess.ShouldBeFalse();
        result.StatusCode.ShouldBeNull();
        result.ResumeToken.ShouldBeNull();
    }

    [Fact]
    public void Failed_WithException_CapturesException()
    {
        // Arrange
        var ex = new HttpRequestException("Connection refused");

        // Act
        var result = DownloadResult.Failed(null, ex.Message, ex);

        // Assert
        result.Exception.ShouldBeSameAs(ex);
        result.IsSuccess.ShouldBeFalse();
    }

    [Fact]
    public void Cancelled_WithResumeToken_ReturnsTokenAndNullStatusCode()
    {
        // Arrange
        var token = new ResumeToken(TestUrl, 512L);

        // Act
        var result = DownloadResult.Cancelled(token);

        // Assert
        result.IsSuccess.ShouldBeFalse();
        result.StatusCode.ShouldBeNull();
        result.ResumeToken.ShouldBe(token);
        result.ErrorMessage.ShouldBeNull();
    }

    [Fact]
    public void Cancelled_WithException_CapturesException()
    {
        // Arrange
        var token = new ResumeToken(TestUrl, 256L);
        var ex = new OperationCanceledException("user cancelled");

        // Act
        var result = DownloadResult.Cancelled(token, ex);

        // Assert
        result.Exception.ShouldBeSameAs(ex);
        result.ResumeToken.ShouldBe(token);
        result.IsSuccess.ShouldBeFalse();
    }

    [Fact]
    public void Cancelled_DefaultException_ExceptionIsNull()
    {
        // Arrange
        var token = new ResumeToken(TestUrl, 128L);

        // Act
        var result = DownloadResult.Cancelled(token);

        // Assert
        result.Exception.ShouldBeNull();
    }

    [Fact]
    public void DownloadResult_IsAssignableToResultBase()
    {
        // Act
        var result = DownloadResult.Ok();

        // Assert
        result.ShouldBeAssignableTo<ResultBase>();
    }

    [Fact]
    public void Cancelled_ResumeTokenPreservesAllFields()
    {
        // Arrange
        var token = new ResumeToken(TestUrl, 1024L, ETag: "\"abc\"");

        // Act
        var result = DownloadResult.Cancelled(token);

        // Assert
        result.ResumeToken!.Url.ShouldBe(TestUrl);
        result.ResumeToken.BytesWritten.ShouldBe(1024L);
        result.ResumeToken.ETag.ShouldBe("\"abc\"");
    }
}
