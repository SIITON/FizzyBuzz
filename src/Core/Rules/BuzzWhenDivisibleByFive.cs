using Core.Interfaces;

namespace Core.Rules;

public class BuzzWhenDivisibleByFive : IFizzBuzzRule
{
    public bool IsMatch(int n) => n % 5 == 0;

    public string Token => "Buzz";
}
