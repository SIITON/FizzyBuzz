using Core.Interfaces;

namespace Application.Services;

public class FizzBuzzService : IFizzBuzzService
{
    private readonly IList<ICountableRule> _rules;

    public FizzBuzzService(IEnumerable<ICountableRule> rules)
    {
        _rules = rules?.ToList() ?? throw new ArgumentNullException(nameof(rules));
        if (_rules.Count == 0) throw new ArgumentException("At least one rule must be registered.", nameof(rules));
    }

    public IEnumerable<string> RunSequentially(int start, int end)
    {
        if (end < start)
            throw new ArgumentOutOfRangeException(nameof(end), "end must be >= start.");

        for (var number = start; number <= end; number++)
        {
            var s = Evaluate(number);
            
            yield return string.IsNullOrEmpty(s) 
                ? number.ToString() 
                : s;
        }
    }
    
    public string Evaluate(int number)
    {
        var tokens = _rules
            .Where(r => r.IsMatch(number))
            .Select(r => r.Token);

        return string.Concat(tokens);
    }

    public Dictionary<string, long> TallyRulesAppliedUpTo(long n)
    {
        return n <= 0 
            ? new Dictionary<string, long>(0) 
            : _rules
                .GroupBy(r => r.Token, StringComparer.Ordinal)
                .ToDictionary(
                    grp => grp.Key, 
                    grp => grp.Sum(r => r.CountUpTo(n)),
                    StringComparer.Ordinal);
    }

}

public interface IFizzBuzzService
{
    IEnumerable<string> RunSequentially(int start, int end);
    string Evaluate(int number);
    Dictionary<string, long> TallyRulesAppliedUpTo(long n);
}