namespace Core.Interfaces;

public interface ICountableRule : IFizzBuzzRule
{
    long CountUpTo(long n);
    int Divisor { get; }
}