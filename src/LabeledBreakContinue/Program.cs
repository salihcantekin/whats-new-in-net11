// C# 15 labeled break / continue: jump to an enclosing loop or switch by name.
// Before: a bool flag checked at every level, or a goto. Now: say where you want to go.

int[,] grid =
{
    { 1, 1, 0, 1 },   // 0 = blocked, 1 = open, 2 = goal
    { 1, 0, 1, 1 },
    { 1, 1, 2, 1 },
    { 1, 1, 1, 1 },
};

Console.WriteLine("=== 1. continue outer: skip the rest of a row when blocked ===");

outer:
for (int row = 0; row < grid.GetLength(0); row++)
{
    for (int col = 0; col < grid.GetLength(1); col++)
    {
        if (grid[row, col] == 0)
        {
            Console.WriteLine($"row {row}: blocked at column {col}, skipping row");
            continue outer;
        }
    }

    Console.WriteLine($"row {row}: fully open");
}

Console.WriteLine();
Console.WriteLine("=== 2. break search: stop BOTH loops when the goal is found ===");
(int Row, int Col)? goal = null;

search:
for (int row = 0; row < grid.GetLength(0); row++)
{
    for (int col = 0; col < grid.GetLength(1); col++)
    {
        if (grid[row, col] == 2)
        {
            goal = (row, col);
            break search;
        }
    }
}
Console.WriteLine(goal is { } g ? $"goal at row {g.Row}, column {g.Col}" : "no goal");

Console.WriteLine();
Console.WriteLine("=== 3. The old way, for comparison ===");
bool found = false;

for (int row = 0; row < grid.GetLength(0) && !found; row++)
{
    for (int col = 0; col < grid.GetLength(1); col++)
    {
        if (grid[row, col] == 2)
        {
            found = true;
            break;
        }
    }

    if (found)
        break;
}

Console.WriteLine($"flag-based search found goal: {found}");

Console.WriteLine();
Console.WriteLine("=== 4. Labeled break out of a switch inside a loop ===");
string[] commands = ["add 1", "add 2", "quit", "add 3"];
int total = 0;

readLoop: foreach (var command in commands)
{
    switch (command.Split(' ')[0])
    {
        case "add":
            total += int.Parse(command.Split(' ')[1]);
            break;           // plain break leaves only the switch
        case "quit":
            break readLoop;  // labeled break leaves the foreach
    }
}

Console.WriteLine($"total before quit: {total}");



int counter = 0;
start:
Console.WriteLine("Starting");

if (counter++ < 10)
    goto start;
