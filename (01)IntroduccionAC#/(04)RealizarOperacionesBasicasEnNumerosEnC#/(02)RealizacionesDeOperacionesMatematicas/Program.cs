int sum = 7 + 5;
int difference = 7 - 5;
int product = 7 * 5;
int quotient = 7 / 5;

Console.WriteLine("Sum: " + sum);
Console.WriteLine("Difference: " + difference);
Console.WriteLine("Product: " + product);
Console.WriteLine("Quotient: " + quotient); /*El cociente de una división se guarda como entero, osea que se almacenara 1, en vez del cociente exacto de 7 / 5.*/

//Aqui se usa un tipo de dato con más precisión para almacenar el valor del cociente de la división.
decimal decimalQuotient = 7.0M / 5;
Console.WriteLine($"Decimal quotient: {decimalQuotient}");

/*Se puede usar una función que se llama conversión explícita de tipos para tratar de no perder información o hacer lo contrario.*/
int first = 7;
int second = 5;
decimal newQuotient = (decimal)first / (decimal)second; //1.4
Console.WriteLine(newQuotient);

Console.WriteLine($"Modulus of 200 / 5: {200 % 5}");
Console.WriteLine($"Modulus of 7 / 5: {7 % 5}");

/*Para la jerarquía de las operaciones, C# usa el mismo orden que PEMDAS, exceptuando los exponentes, ya que no hay nada nativo en C# para los exponentes, pero se puede usar el método System.Math.Pow.
1. Paréntesis
2. Exponentes
3 Multiplicación División (de izquierda a derecha)
4. Adición y Substracción (de izquierda a derecha)*/
int value1 = 3 + 4 * 5; // 23
int value2 = (3 + 4) * 5; // 35
Console.WriteLine(value1);
Console.WriteLine(value2);