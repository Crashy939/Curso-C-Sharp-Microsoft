/*En C# existe dos formas de invocar métodos: con instancia y sin instancia.
La diferencia es que en la que no requiere una instancia de una clase para poder funcionar.
Un objeto en C# es crear algo a partir de una plantilla, esa plantilla se llama clase, en este caso la plantilla (clase) es "Random" en la línea 4, el objeto es "dice", mientras que en la línea 6 se usa Console.WriteLine() sin instanciar un objeto, si no que se usa siempre la clase.
Entonces dice.Next() sería un método con estado, mientras que Console.WriteLine() es un método sin estado (estáticos).*/
using System.Data.Common;

Random dice = new Random();
/*La palabra clave new solicita una dirección en la memoria de la computadora como para almacenar un nuevo objeto basado en la clase Random, se crea el nuevo objeto y lo almacena en la dirección de memoria, después devuelve la dirección de memoria para que se pueda guardar en la variable dice.*/
int roll = dice.Next(1, 7);
Console.WriteLine(roll);

/*También se permiten crear instancias sin tener que repetir el nombre de tipo, por ejemplo:*/
Random dice2 = new();

/*Un método puede ser sobrecargado con parámetros, los paramétros significan con que tipo de datos de valores se pueden pasar como argumentos para el método.*/
int number = 7;
string text = "seven";
/*En este ejemplo se usa el mismo método WriteLine(), pero se en dos instrucciones se pasan argumentos de tipos de datos distintos, esto quiere decir que el método está sobrecargado porque dependiendo de que tipo de dato se le de, se comportara.*/
Console.WriteLine(number);
Console.WriteLine();
Console.WriteLine(text);

int roll1 = dice2.Next(); /*El primer método Next() en el que no se pasan argumentos, establecera un valor aleatorio entre 0 y 2,147,483,647 que es el valor máximo que el tipo de dato int puede almacenar.*/
int roll2 = dice2.Next(101); /*El segundo método Next() específica el valor máximo como límite superior, por lo que roll2 tendrá un valor aleatorio entre 0 y 100.*/
int roll3 = dice2.Next(50, 101); /*El tercer método Next() específica dos argumentos, el límite inferior y el superior, en este caso roll3 tendrá un valor entre 50 y 100. (El límite inferior es inclusivo y el límite superior es exclusivo)*/

/*También es importante mencionar que el método Next() en este ejemplo devuelve un entero, pero hay métodos que pueden devolver otros tipos de datos o no devolver ninguno.*/
Console.WriteLine($"First roll: {roll1}");
Console.WriteLine($"Second roll: {roll2}");
Console.WriteLine($"Third roll: {roll3}");