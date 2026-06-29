/*La asignación con la variable del lado izquierdo del símbolo de = que es de asignación, mientras que el valor en el lado derecho que almacenara esa variable.*/
string firstName;
firstName = "Bob";

/*No se pueden asignar valores no compatibles, por ejemplo si se se cambia el tipo de dato de la variable firstName a un int en vez de un string, y se asigna "Bob", marcaría un error de compilación porque un entero no puede almacenar literales de cadena.*/


//Para invocar el valor de la variable simplemente se debe escribir el nombre de la variable.
Console.WriteLine(firstName);

/*Una variable puede cambiar su valor durante un programa. Mencionando que solamente se puede cambiar el valor de la variable con el tipo de dato en el cual fue declarado.*/
firstName = "Liem";
Console.WriteLine(firstName);

firstName = "Isabella";
Console.WriteLine(firstName);

firstName = "Yasmin";
Console.WriteLine(firstName);

/*Se debe establecer en una variable un valor para poder obtener el valor, un caso incorrecto sería lo siguiente:

string firstName;
Console.WriteLine(firstName);

También existe la posibilidad de declarar la variable e inicializarla en una sola línea de código.*/
string lastName = "Smith";
Console.WriteLine(lastName);