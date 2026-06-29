string[] orders = new string[8]
{
    "B123",
    "C234",
    "A345",
    "C15",
    "B177",
    "G3003",
    "C235",
    "B179"
};
byte strangeOrders = 0;
foreach(string order in orders)
{
    if(order.StartsWith("B"))
    {
        Console.WriteLine(order);
        strangeOrders++;
    }
}
Console.WriteLine($"You have {strangeOrders} strange orders.");