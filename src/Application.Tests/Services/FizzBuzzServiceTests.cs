using Application.Services;
using Core.Rules;
using FluentAssertions;

namespace Application.Tests.Services;

[TestFixture]
public class FizzBuzzServiceTests
{
    private static FizzBuzzService CreateService() =>
        new([
            new FizzWhenDivisibleByThree(),
            new BuzzWhenDivisibleByFive()
        ]);

    [Test]
    public void RunSequentially_ShouldReturnNumbers_WhenNoRuleMatches()
    {
        // Assign
        var service = CreateService();
        // Act
        var result = service.RunSequentially(1, 2).ToList();
        // Assert
        result.Should().BeEquivalentTo(["1", "2"], o => o.WithStrictOrdering());
    }

    [TestCase(3, "Fizz")]
    [TestCase(6, "Fizz")]
    public void Evaluate_ShouldReturnFizz_WhenDivisibleByThree(int number, string expected)
    {
        // Assign
        var service = CreateService();
        // Act
        var result = service.Evaluate(number);
        // Assert
        result.Should().Be(expected);
    }

    [TestCase(5, "Buzz")]
    [TestCase(10, "Buzz")]
    public void Evaluate_ShouldReturnBuzz_WhenDivisibleByFive(int number, string expected)
    {
        // Assign
        var service = CreateService();
        // Act
        var result = service.Evaluate(number);
        // Assert
        result.Should().Be(expected);
    }

    [TestCase(15, "FizzBuzz")]
    [TestCase(30, "FizzBuzz")]
    public void Evaluate_ShouldReturnFizzBuzz_WhenDivisibleByThreeAndFive(int number, string expected)
    {
        // Assign
        var service = CreateService();
        // Act
        var result = service.Evaluate(number);
        // Assert
        result.Should().Be(expected);
    }

    [Test]
    public void RunSequentially_ShouldReturnExpectedSequence_1to15()
    {
        // Assign
        var service = CreateService();
        // Act
        var result = service.RunSequentially(1, 15).ToList();
        // Assert
        var expected = new[]
        {
            "1","2","Fizz","4","Buzz","Fizz","7","8","Fizz","Buzz",
            "11","Fizz","13","14","FizzBuzz"
        };

        result.Should().BeEquivalentTo(expected, o => o.WithStrictOrdering());
    }

    [Test]
    public void RunSequentially_ShouldThrow_WhenEndIsLessThanStart()
    {
        // Assign
        var service = CreateService();
        // Act
        var act = () => service.RunSequentially(10, 5).ToList();
        // Assert
        act.Should().Throw<ArgumentOutOfRangeException>();
    }
}
