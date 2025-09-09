using Application.Services;
using Core.Interfaces;
using Core.Rules;
using Microsoft.Extensions.DependencyInjection;

namespace Application.Extensions;

public static class ServiceCollectionExtensions
{
    public static IServiceCollection AddFizzBuzz(this IServiceCollection services)
    {
        return services
            .AddFizzBuzzRules()
            .AddSingleton<IFizzBuzzService, FizzBuzzService>();
    }

    internal static IServiceCollection AddFizzBuzzRules(this IServiceCollection services)
    {
        // Rule concatenation follow registration order.
        // E.g. Fizz rule before Buzz role to get FizzBuzz instead of BuzzFizz.
        return services
            .AddSingleton<ICountableRule, FizzWhenDivisibleByThree>()
            .AddSingleton<ICountableRule, BuzzWhenDivisibleByFive>();
    }
}