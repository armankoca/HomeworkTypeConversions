/*
 * Capture a user's age from the console.
 * Identify how old they will be in 25 years.
 * Identify how old they were 25 years ago.
 * Print that information to the console in natural language.
 */

Console.WriteLine("Welcome to the Age Calculator Application!");
Console.WriteLine("------------------------------------------");

Console.Write("Please enter your current age: ");
string? userInput = Console.ReadLine();

bool isValidInput = int.TryParse(userInput, out int currentAge);
if (isValidInput && currentAge >= 0 && currentAge >= 25)
{
    int ageIn25Years = currentAge + 25;
    int age25YearsAgo = currentAge - 25;
    Console.WriteLine($"In 25 years, you will be {ageIn25Years} years old.");
    Console.WriteLine($"25 years ago, you were {age25YearsAgo} years old.");
}
else if (isValidInput && currentAge >= 0 && currentAge < 25)
{
    int ageIn25Years = currentAge + 25;
    Console.WriteLine($"In 25 years, you will be {ageIn25Years} years old.");
    Console.WriteLine("You were not born 25 years ago.");
}
else
{
    Console.WriteLine("Invalid input. Please enter a valid age.");
}