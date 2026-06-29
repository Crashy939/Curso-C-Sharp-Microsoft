string[] names = {"Rowena", "Robin", "Bao"};
foreach(string name in names)
{
    Console.WriteLine(name);
}
Console.WriteLine();
int[]  inventory = {200, 450, 700, 175, 250};
int sum = 0;
ushort bin = 0;
foreach(int items in inventory)
{
    sum += items;
    bin++;
    Console.WriteLine($"Bin {bin} = {items} items (Running total: {sum})");
}
Console.WriteLine($"We have {sum} items in inventory.");