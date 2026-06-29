/*Se puede usar el operador += para sumar el valor de la derecha a la el valor de la variable de la izquierda y asignarla.*/
int value = 0; // value is now 0.
value = value + 5; // value is now 5.
value += 5; // value is now 10.

//El operador ++ incrementa el valor de la variable en 1.
int value1 = 0; // value is now 0.
value1 = value1 + 1; // value1 is now 1.
value1++; // value1 is now 2.

/*Los operadores como +=, -=, *=, /=, ++ y --, se conocen como operadores de asignación compuestos porque combinan alguna operación además de asignar el resultado de la variable.*/

int value2 = 1;
value2 = value2 + 1; // value2 is now 2.
Console.WriteLine("First increment: " + value2);
value2 += 1; // value2 is now 3.
Console.WriteLine("Second increment: " + value2);
value2++; // value2 is now 4.
Console.WriteLine("Third increment: " + value2);
value2 = value2 - 1; // value2 is now 3.
Console.WriteLine("First decrement: " + value2);
value2 -= 1; // value2 is now 2.
Console.WriteLine("Second decrement: " + value2);
value2--; // value2 is now 1.
Console.WriteLine("Third decrement: " + value2);

Console.Write("\n");
value2 = 1;
value2++; // value2 is now 2.
Console.WriteLine("First: " + value2);
Console.WriteLine($"Second: {value2++}"); /*Primero muestra el valor que tenía que era 2, y después lo incrementa, el valor de value2 es DESPUES de ejecutar está instrucción*/ 
Console.WriteLine("Third: " + value2);
Console.WriteLine("Fourth: " + (++value2)); //Primero incrementa, y después muestra.