using System.Text.Json;

// C# 15 union types: a value that is exactly ONE of several case types.
// The compiler knows the full list of cases, so switch expressions are exhaustive.

Console.WriteLine("=== 1. Declaring and using a union ===");
Pet pet = new Dog("Rex");          // implicit conversion from any case type
Console.WriteLine(Describe(pet));
pet = new Cat("Mia");
Console.WriteLine(Describe(pet));

static string Describe(Pet pet) => pet switch
{
    Dog d  => $"Dog named {d.Name}",
    Cat c  => $"Cat named {c.Name}",
    Bird b => $"Bird named {b.Name}",
    // No default arm: remove a case above and the compiler warns about non-exhaustiveness.
};

Console.WriteLine();
Console.WriteLine("=== 2. A practical use: result-or-error without exceptions ===");
foreach (var input in new[] { "42", "-7", "abc" })
{
    Console.WriteLine($"'{input}' -> {Format(ParseAge(input))}");
}

static ParseResult ParseAge(string text)
{
    if (!int.TryParse(text, out var age)) return new ParseError($"'{text}' is not a number");
    if (age < 0) return new ParseError("age cannot be negative");
    return new Age(age);
}

static string Format(ParseResult result) => result switch
{
    Age a        => $"OK: {a.Years} years",
    ParseError e => $"ERROR: {e.Message}",
};

Console.WriteLine();
Console.WriteLine("=== 3. Unions mixing unrelated types (even built-ins) ===");
foreach (IdOrName value in new IdOrName[] { 7, "seven" })
{
    Console.WriteLine(value switch
    {
        int id    => $"lookup by id {id}",
        string n  => $"lookup by name '{n}'",
    });
}

Console.WriteLine();
Console.WriteLine("=== 4. null handling ===");
Pet? maybe = null;
Console.WriteLine(maybe is null ? "no pet" : Describe(maybe.Value));

Console.WriteLine();
Console.WriteLine("=== 5. System.Text.Json understands unions ===");
Pet original = new Cat("Mia");
string json = JsonSerializer.Serialize(original);
Console.WriteLine($"JSON: {json}");

public record class Cat(string Name);
public record class Dog(string Name);
public record class Bird(string Name);

public union Pet(Cat, Dog, Bird);

public record class Age(int Years);
public record class ParseError(string Message);
public union ParseResult(Age, ParseError);

public union IdOrName(int, string);
