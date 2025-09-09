using Core.Interfaces;

namespace Core.Rules;

public class FizzWhenDivisibleByThree : IFizzBuzzRule
{
    public bool IsMatch(int n) => n % 3 == 0;

    public string Token => "Fizz";
}