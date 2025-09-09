using Core.Interfaces;

namespace Core.Rules.Base;

public abstract class DivisibleRule(string token, int divisor) : ICountableRule
{
    public bool IsMatch(int n) => n % Divisor == 0;

    public string Token { get; } = token;

    public long CountUpTo(long n) => n <= 0 ? 0 : n / Divisor;

    public int Divisor { get; } = divisor;
}
