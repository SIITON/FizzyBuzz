using Core.Rules;
using FluentAssertions;

namespace Core.Tests.Rules;

public class FizzTests
{
    private FizzWhenDivisibleByThree _sut;

    [SetUp]
    public void Setup()
    {
        _sut = new FizzWhenDivisibleByThree();
    }
    
    [TestCase(3)]
    [TestCase(15)]
    [TestCase(3702)]
    [TestCase(32010)]
    public void IsMatch_When_Divisible_By_Three(int number)
    {
        _sut.IsMatch(number).Should().BeTrue();
    }
    
    [TestCase(4)]
    [TestCase(16)]
    [TestCase(3701)]
    [TestCase(32009)]
    public void IsMatch_Should_Be_False_When_Not_Divisible_By_Three(int number)
    {
        _sut.IsMatch(number).Should().BeFalse();
    }
}