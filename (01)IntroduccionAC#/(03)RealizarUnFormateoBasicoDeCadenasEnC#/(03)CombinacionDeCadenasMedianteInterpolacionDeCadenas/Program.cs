/*Para interpolar dos cadenas juntas, cree una cadena literal y prefijo la cadena con el símbolo $. La cadena literal debe contener al menos un conjunto de llaves {}, y dentro de esos caracteres que use el nombre de una variable o expresión.*/
string firstName = "Bob";
string message = $"Hello {firstName}!";
Console.WriteLine(message);

int version = 11;
string updateText = "Update to Windows";
string message2 = $"{updateText} {version}!";
Console.WriteLine(message2);

//También se puede combinar literales textuales e interpolación de cadenas
string projectName = "First-Project";
Console.WriteLine($@"C:\Output\{projectName}\Data\");