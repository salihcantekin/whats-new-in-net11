// C# 15 extension indexers: add an indexer to a type you do not own.
// Builds on the `extension(...)` blocks introduced in C# 14.

Console.WriteLine("=== 1. Index into an IEnumerable<int> ===");
IEnumerable<int> numbers = Enumerable.Range(1, 10);
Console.WriteLine($"numbers[2]  = {numbers[2]}");
Console.WriteLine($"numbers[^1] = {numbers[^1]}");   // works with 'from end' indexes below

Console.WriteLine();
Console.WriteLine("=== 2. Multi-parameter indexer on Dictionary: typed lookup with a default ===");
var settings = new Dictionary<string, string> { ["host"] = "localhost", ["port"] = "5432" };
Console.WriteLine($"port as int = {settings["port", 0]}");
Console.WriteLine($"timeout (missing, default 30) = {settings["timeout", 30]}");

Console.WriteLine();
Console.WriteLine("=== 3. Read/write extension indexer (bit access on a mask wrapper) ===");
BitMask mask = new(0);
var view = new MaskView(mask);
view[0] = true; view[2] = true;
Console.WriteLine($"after setting bits 0 and 2: {mask.Value} (binary {Convert.ToString(mask.Value, 2)})");

Console.WriteLine();
Console.WriteLine("=== 4. Extension property on string ===");
string sentence = "C# extension properties are convenient";
Console.WriteLine($"word count = {sentence.WordCount}");

public class BitMask(int value) 
{ 
    public int Value { get; set; } = value; 
}

public class MaskView(BitMask mask) 
{
    public BitMask Mask { get; } = mask; 
}

public static class Extensions
{
    extension(IEnumerable<int> sequence)
    {
        // Get-only extension indexer. Indexers are instance members, so the receiver must be named.
        public int this[int index] => sequence.ElementAt(index);

        public int this[Index index] => sequence.ElementAt(index);
    }

    extension(Dictionary<string, string> dictionary)
    {
        // Two-parameter indexer: lookup with a typed default.
        public int this[string key, int defaultValue] =>
            dictionary.TryGetValue(key, out var text) && int.TryParse(text, out var n) ? n : defaultValue;
    }

    extension(MaskView view)
    {
        // Get + set extension indexer.
        public bool this[int bit]
        {
            get => (view.Mask.Value & (1 << bit)) != 0;
            set => view.Mask.Value = value ? view.Mask.Value | (1 << bit) : view.Mask.Value & ~(1 << bit);
        }
    }

    extension(string text)
    {
        public static int GetWordCount() => 1;

        public int WordCount =>
            string.IsNullOrWhiteSpace(text)
                ? 0
                : text.Split((char[]?)null, StringSplitOptions.RemoveEmptyEntries).Length;
    }
}

//public class Test
//{
//    public int GetWordCount(this string text) => 1;

//    public int Id { get; set; }
//}

public static class StringExtensions
{
    //public static int GetWordCount(this Test model) => 1;

    public static int GetWordCount(this string text)
    {
        return 1;
    }

    public static int GetSpaceCount(this string text)
    {
        return 1;
    }
}