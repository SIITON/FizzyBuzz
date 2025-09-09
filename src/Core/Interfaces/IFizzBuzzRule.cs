namespace Core.Interfaces;

public interface IFizzBuzzRule
{
    bool IsMatch(int n);
    string Token { get; }
}
