/*Se deben usar comentarios de alto nivel para orientar a una persona que lea dicho código de que se trata el código escrito, por ejemplo:*/

/*
    The following code creates five random OrderIDs
    to test the fraud detection process. OrderIDs
    consist of a letter from A to E, and a three 
    digit number. Ex. A123.
*/
Random random = new Random();
string[] orderIDs = new string[5];

for(int i = 0; i < orderIDs.Length; i++)
{
    int prefixValue = random.Next(65, 70);
    string prefix = Convert.ToChar(prefixValue).ToString();
    string suffix = random.Next(1, 1000).ToString("000");

    orderIDs[i] = prefix + suffix;
}
foreach(var orderID in orderIDs)
{
    Console.WriteLine(orderID);
}

/*Evitar usar los comentarios para explicar como funciona C# o la biblioteca de clases .NET si es un proyecto real.
En vez de eso, deje notas significativas sobre el problema que resuelve el código.
También se pueden usar los comentarios para probar temporalmente soluciones alternativas en un código.*/