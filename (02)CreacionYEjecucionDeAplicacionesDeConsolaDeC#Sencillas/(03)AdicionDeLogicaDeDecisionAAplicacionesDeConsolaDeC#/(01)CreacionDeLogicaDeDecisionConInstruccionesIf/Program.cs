Random dice = new Random();

int roll1 = dice.Next(1, 7);
int roll2 = dice.Next(1, 7);
int roll3 = dice.Next(1, 7);

int total = roll1 + roll2 + roll3;

/*El bloque de instrucción if sirve para ejecutar un bloque de código si se cumple cierta condición, en todos los ifs se compara una expresión booleana para determinar si la expresión es verdadero o no, dependiendo de como se configure el if, ejecutara un bloque de código si se cumple una condición, en este caso lo que hace el if es que compara si el valor de la variable "total" es mayor o igual que el número 15, en el segundo if dice que si es menor que 15, que muestre un mensaje. Dependiendo de cuanto sea la suma de los 3 dados, se ejecutará un if.*/

/*En el siguiente if, se denomina una condición compuesta, ya que indica que se usa un operador lógico o más para evaluar una expresión booleana, hay distintos operadores lógicos, en este caso se usa || para separar tres condiciones, el if se leería que si el dado 1 es igual al dado 2, O que el dado 2 es igual al dado 3 O el dado 1 es igual al dado3, entonces tendrá un bonus de dos puntos.
Los caracteres de barra vertical || son el operador O lógico, que indica que solamente una de las dos expresiones debe ser verdadera para que toda la expresión booleana sea verdadera.*/
if((roll1 == roll2) || (roll2 == roll3) || (roll1 == roll3))
{
    Console.WriteLine("You rolled doubles! +2 bonus to total!");
    total += 2;
}
/*En el siguiente if, se le da un bonus de 6 puntos al jugador si los 3 dados son iguales, para lograr esto se usa el operador && que es el operador Y lógico. El operador lógico Y devuelve verdadero si la expresión de la derecha y de la izquierda son verdaderos, si alguno de los dos es falso, o los dos son falsos, la condición es falsa y no se ejecutará.*/
if((roll1 == roll2) && (roll2 == roll3))
{
    Console.WriteLine("You rolled triples! +6 bonus to total!");
    total += 6;
}
Console.WriteLine($"Dice roll: {roll1} + {roll2} + {roll3} = {total}");

if(total >= 15)
{
    Console.WriteLine("You win!");
}
if(total < 15)
{
    Console.WriteLine("Sorry, you lose.");
}
/*Existen varias expresiones booleanas simples para comparar dos valores:
==, el operador "igual que" para probar la igualdad.
>, el operador "mayor que" para probar si el valor a la izquierda es mayor que el valor de la derecha.
<, el operador "menor que" para probar si el valor de la izquierda es menor que el valor de la derecha.
>=, el operador "mayor o igual que".
<=, el operador "menor o igual que".

Los bloques de código se ven delimitados por los símbolos de { y }, dependiendo de la sentencia del flujo del programa, el bloque de código se comportara diferente. En este caso el if sirve para que si algo es verdadero o falso, se ejecute dicho bloque de código, dependiendo de la expresión booleana a comparar dentro de los parentesis del if. Los bloques de código pueden contener más bloque de código, a esto se le llama anidamiento y se usa mucho.
*/
