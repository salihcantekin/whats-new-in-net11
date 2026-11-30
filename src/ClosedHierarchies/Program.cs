// C# 15 closed hierarchies: a `closed` class can only be derived inside its own assembly.
// The compiler therefore knows every direct descendant and can check switch exhaustiveness.

Console.WriteLine("=== 1. Exhaustive switch without a default arm ===");
foreach (GateState state in new GateState[] { new Closed(), new Open(25f), new Open(100f) })
{
    Console.WriteLine(Describe(state));
}

static string Describe(GateState state) => state switch
{
    Closed => "closed",
    Open(var percent) => $"{percent}% open",
    // No warning: every direct descendant of GateState is handled.
};

Console.WriteLine();
Console.WriteLine("=== 2. A domain model: payment methods ===");
foreach (PaymentMethod method in new PaymentMethod[]
{
    new Card("4111-1111", 3m),
    new BankTransfer("TR00 0000"),
    new Cash(),
})
{
    Console.WriteLine($"{method.GetType().Name,-13} fee for 100.00 = {Fee(method, 100m):0.00}");
}

static decimal Fee(PaymentMethod method, decimal amount) => method switch
{
    Card(_, var percent) => amount * percent / 100m,
    BankTransfer         => 1.50m,
    Cash                 => 0m,
};

// Derivation is NOT transitive. Descendants that are not themselves `closed`
// can still be derived from in other assemblies, so exhaustiveness stops there.
// Mark intermediate classes `closed` too to carry the guarantee further down.

// --- Types -------------------------------------------------------------------

public closed record class GateState;
public record class Closed : GateState;
public record class Open(float Percent) : GateState;

public closed record class PaymentMethod;
public record class Card(string Number, decimal FeePercent) : PaymentMethod;
public record class BankTransfer(string Iban) : PaymentMethod;
public record class Cash : PaymentMethod;
