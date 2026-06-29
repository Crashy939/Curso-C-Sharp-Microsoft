/*Una matriz es un conjunto de datos del mismo tipo, el beneficio de una matriz es que su sintaxis es sencilla y permite guardar más de un valor, las matrices tienen la particularidad de que una vez con un tamaño fijo, ya no se puede cambiar.
Una matriz es una forma de estructurar la información, en C# hay varias formas de declarar matrices como las siguientes.*/
string[] fraudulentOrderIDs = new string[3]
{
    "A123",
    "B456",
    "C789"
};
string[] fraudulentOrderIDs2 = ["A123", "B456", "C789"];

string[] fraudulentOrderIDs3;
fraudulentOrderIDs3 = new string[3];
fraudulentOrderIDs3[0] = "A123";
fraudulentOrderIDs3[1] = "B456";
fraudulentOrderIDs3[2] = "C789";

Console.WriteLine($"First: {fraudulentOrderIDs[0]}");
Console.WriteLine($"Second: {fraudulentOrderIDs[1]}");
Console.WriteLine($"Third: {fraudulentOrderIDs[2]}");
fraudulentOrderIDs[0] = "F000";
Console.WriteLine($"Reassign First: {fraudulentOrderIDs[0]}\n");

Console.WriteLine($"First: {fraudulentOrderIDs2[0]}");
Console.WriteLine($"Second: {fraudulentOrderIDs2[1]}");
Console.WriteLine($"Third: {fraudulentOrderIDs2[2]}\n");

Console.WriteLine($"First: {fraudulentOrderIDs3[0]}");
Console.WriteLine($"Second: {fraudulentOrderIDs3[1]}");
Console.WriteLine($"Third: {fraudulentOrderIDs3[2]}\n");

//Para determinar la longitud de una matriz en base 1:
Console.WriteLine($"There are {fraudulentOrderIDs.Length} fraudulent orders to process."); // dara 3