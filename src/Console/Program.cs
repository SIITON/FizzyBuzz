
using Application.Extensions;
using Application.Services;
using Microsoft.Extensions.DependencyInjection;

var serviceProvider = new ServiceCollection()
    .AddFizzBuzz()
    .BuildServiceProvider();

var fizzBuzz = serviceProvider.GetRequiredService<IFizzBuzzService>();

foreach (var value in fizzBuzz.RunSequentially(1, 100))
{
    Console.WriteLine(value);
}