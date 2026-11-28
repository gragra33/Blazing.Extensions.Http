namespace Blazing.Extensions.Http.Tests.UnitTests.Models;

public class TransferStateTests
{
    [Fact]
    public void Constructor_WithDefaultValues_ShouldInitializeCorrectly()
    {
        // Act
        var state = new TransferState();

        // Assert
        state.TotalBytes.ShouldBe(0);
        state.Total.ShouldNotBeNull();
        state.Chunk.ShouldNotBeNull();
        state.Average.ShouldNotBeNull();
        state.Maximum.ShouldNotBeNull();
    }

    [Fact]
    public void Start_ShouldInitializeStartTimeAndTotalBytes()
    {
        // Arrange
        var state = new TransferState();
        var totalBytes = 1000L;
        var beforeStart = DateTimeOffset.Now;

        // Act
        state.Start(totalBytes);
        var afterStart = DateTimeOffset.Now;

        // Assert
        state.TotalBytes.ShouldBe(totalBytes);
        state.StartTime.ShouldBeGreaterThanOrEqualTo(beforeStart);
        state.StartTime.ShouldBeLessThanOrEqualTo(afterStart);
    }

    [Fact]
    public void Start_WithNullTotalBytes_ShouldSetToZero()
    {
        // Arrange
        var state = new TransferState();

        // Act
        state.Start(null);

        // Assert
        state.TotalBytes.ShouldBe(0);
    }

    [Fact]
    public void Stop_ShouldSetStopTime()
    {
        // Arrange
        var state = new TransferState();
        state.Start(1000);
        var beforeStop = DateTimeOffset.Now;

        // Act
        state.Stop();
        var afterStop = DateTimeOffset.Now;

        // Assert
        state.StopTime.ShouldBeGreaterThanOrEqualTo(beforeStop);
        state.StopTime.ShouldBeLessThanOrEqualTo(afterStop);
    }

    [Fact]
    public void CalcProgressPercentage_WithValidData_ShouldCalculateCorrectly()
    {
        // Arrange
        var state = new TransferState();
        state.Start(1000);
        state.Total.Transferred = 500;

        // Act
        var percentage = state.CalcProgressPercentage();

        // Assert
        percentage.ShouldBe(0.5, 0.001);
    }

    [Fact]
    public void CalcProgressPercentage_WithZeroTotal_ShouldReturnNegativeOne()
    {
        // Arrange
        var state = new TransferState();
        state.Start(0);

        // Act
        var percentage = state.CalcProgressPercentage();

        // Assert
        percentage.ShouldBe(-1);
    }

    [Fact]
    public void CalcRemainingSize_ShouldCalculateCorrectly()
    {
        // Arrange
        var state = new TransferState();
        state.Start(2048); // 2 KiB
        state.Total.Transferred = 1024; // 1 KiB transferred

        // Act
        var (bytes, unit) = state.CalcRemainingSize();

        // Assert
        // Remaining = 2048 - 1024 = 1024 bytes
        // CalcRemainingSize divides by 1024 while size > 1024, so 1024 stays as bytes
        bytes.ShouldBe(1024, 1);
        unit.ShouldBe(ByteUnit.B);
    }

    [Fact]
    public void CalcRemainingSize_WithZeroTotal_ShouldReturnZeroBytes()
    {
        // Arrange
        var state = new TransferState();
        state.Start(0);

        // Act
        var (bytes, unit) = state.CalcRemainingSize();

        // Assert
        bytes.ShouldBe(0);
        unit.ShouldBe(ByteUnit.B);
    }

    [Fact]
    public void Update_ShouldUpdateTransferStatistics()
    {
        // Arrange
        var state = new TransferState();
        state.Start(10000);
        System.Threading.Thread.Sleep(10); // Small delay for time calculations

        // Act
        state.Update(1024);

        // Assert
        state.Total.Transferred.ShouldBe(1024L);
        state.Chunk.Transferred.ShouldBe(1024L);
        state.Average.Count.ShouldBe(1);
        state.Total.Elapsed.TotalMilliseconds.ShouldBeGreaterThan(0);
    }

    [Fact]
    public void Update_WithMultipleChunks_ShouldTrackMaximum()
    {
        // Arrange
        var state = new TransferState();
        state.Start(10000);

        // Act
        System.Threading.Thread.Sleep(10);
        state.Update(100);
        System.Threading.Thread.Sleep(10);
        state.Update(500);
        System.Threading.Thread.Sleep(10);
        state.Update(200);

        // Assert
        state.Total.Transferred.ShouldBe(800L);
        state.Maximum.Transferred.ShouldBeGreaterThan(0L);
        state.Average.Count.ShouldBe(3);
    }

    [Fact]
    public void Latency_Property_ShouldBeSettable()
    {
        // Arrange
        var state = new TransferState();
        var latency = new LatencyTracker();

        // Act
        state.Latency = latency;

        // Assert
        state.Latency.ShouldBeSameAs(latency);
    }

    [Fact]
    public void TTFB_Property_ShouldBeSettable()
    {
        // Arrange
        var state = new TransferState();
        var ttfb = 50_000_000.0; // 50ms in nanoseconds

        // Act
        state.TTFB = ttfb;

        // Assert
        state.TTFB.ShouldBe(ttfb);
    }

    // ── startOffset pre-seeding tests ────────────────────────────────────────

    [Fact]
    public void Start_WithZeroOffset_DoesNotPreSeedTransferred()
    {
        // Arrange
        var state = new TransferState();

        // Act
        state.Start(1000, 0);

        // Assert
        state.StartOffset.ShouldBe(0L);
        state.Total.Transferred.ShouldBe(0L);
    }

    [Fact]
    public void Start_WithNonZeroOffset_PreSeedsTransferred()
    {
        // Arrange
        var state = new TransferState();

        // Act
        state.Start(1000, 400);

        // Assert
        state.StartOffset.ShouldBe(400L);
        state.Total.Transferred.ShouldBe(400L);
    }

    [Fact]
    public void Start_WithOffset_ProgressPercentageReflectsFullDownload()
    {
        // Arrange
        var state = new TransferState();

        // Act
        state.Start(1000, 400);

        // Assert — 400 out of 1000 = 40 %
        state.CalcProgressPercentage().ShouldBe(0.4, 0.001);
    }

    [Fact]
    public void Start_WithOffset_CalcRemainingSizeReflectsRemainder()
    {
        // Arrange
        var state = new TransferState();

        // Act — 3072 total, 1024 already transferred
        state.Start(3072, 1024);

        // Assert — remaining = 2048 bytes = 2 KiB
        var (bytes, unit) = state.CalcRemainingSize();
        bytes.ShouldBe(2, 0.001);
        unit.ShouldBe(ByteUnit.KiB);
    }

    [Fact]
    public void Start_OneArgBackwardCompatibility_HasZeroStartOffset()
    {
        // Arrange — verify the one-arg call (default startOffset = 0) is backward-compatible
        var state = new TransferState();

        // Act
        state.Start(500);

        // Assert
        state.StartOffset.ShouldBe(0L);
        state.Total.Transferred.ShouldBe(0L);
        state.TotalBytes.ShouldBe(500);
    }
}
