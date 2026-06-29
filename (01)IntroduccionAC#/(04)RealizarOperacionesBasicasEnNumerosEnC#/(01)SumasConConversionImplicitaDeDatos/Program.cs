int firstNumber = 12;
int secondNumber = 7;
Console.WriteLine(firstNumber + secondNumber);

string firstName = "Bob";
int widgetsSold = 7;
/*Cuando se concatena una variable de tipo cadena con una variable de tipo entero, lo que hace el sistema es tratar temporalmente a la variable entera como cadena, así lo interpreta el compilador, por eso en el siguiente fragmento se está anexando las cadenas y quedaría 77 en vez de 14 como una suma normal.*/
Console.WriteLine(firstName + " sold " + widgetsSold + 7 + " widgets.");
//Mira la diferencia cuando se usan paréntesis.
Console.WriteLine(firstName + " sold " + (widgetsSold + 7) + " widgets.");