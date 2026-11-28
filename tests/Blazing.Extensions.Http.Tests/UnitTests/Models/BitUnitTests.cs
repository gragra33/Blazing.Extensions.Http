namespace Blazing.Extensions.Http.Tests.UnitTests.Models;

public class BitUnitTests
{
    [Theory]
    [InlineData(BitUnit.b, "b")]
    [InlineData(BitUnit.Kb, "Kb")]
    [InlineData(BitUnit.Mb, "Mb")]
    [InlineData(BitUnit.Gb, "Gb")]
    [InlineData(BitUnit.Tb, "Tb")]
    public void BitUnit_ShouldHaveCorrectValues(BitUnit unit, string expectedName)
    {
        // Act
        var name = unit.ToString();

        // Assert
        name.ShouldBe(expectedName);
    }

    [Fact]
    public void BitUnit_ShouldHaveAllExpectedValues()
    {
        // Arrange & Act
        var values = Enum.GetValues<BitUnit>();

        // Assert
        values.ShouldContain(BitUnit.b);
        values.ShouldContain(BitUnit.Kb);
        values.ShouldContain(BitUnit.Mb);
        values.ShouldContain(BitUnit.Gb);
        values.ShouldContain(BitUnit.Tb);
    }
}
