
using Application.Extensions;
using Application.Services;
using Microsoft.Extensions.DependencyInjection;

var serviceProvider = new ServiceCollection()
    .AddFizzBuzz()
    .BuildServiceProvider();

var fizzBuzz = serviceProvider.GetRequiredService<IFizzBuzzService>();

foreach (var value in fizzBuzz.RunSequentially(1, 15))
{
    Console.WriteLine(value);
}

// Tally number of times each rule is applied for very large numbers
var n = 878123456785456;
Console.WriteLine($"\nTally for n = {n:N0}");
var tally = fizzBuzz.TallyRulesAppliedUpTo(n);
foreach (var kvp in tally)
{
    Console.WriteLine($"{kvp.Key}: {kvp.Value:N0}");
}

/*
 
   1
   2
   Fizz
   4
   Buzz
   Fizz
   7
   8
   Fizz
   Buzz
   11
   Fizz
   13
   14
   FizzBuzz

   Tally for n = 878 123 456 785 456
   Fizz: 292 707 818 928 485
   Buzz: 175 624 691 357 091

 */