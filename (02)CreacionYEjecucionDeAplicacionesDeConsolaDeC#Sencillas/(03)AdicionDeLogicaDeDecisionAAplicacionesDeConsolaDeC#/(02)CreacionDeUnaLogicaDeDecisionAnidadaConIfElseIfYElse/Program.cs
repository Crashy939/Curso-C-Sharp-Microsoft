Random dice = new Random();

int roll1 = dice.Next(1, 7);
int roll2 = dice.Next(1, 7);
int roll3 = dice.Next(1, 7);

int total = roll1 + roll2 + roll3;

/*Aquí se agrega un anidamiento de ifs, sirve para que en caso de que el jugador saque triples, ya no saque dobles.*/
if((roll1 == roll2) || (roll2 == roll3) || (roll1 == roll3))
{
    if((roll1 == roll2) && (roll2 == roll3))
    {
        Console.WriteLine("You rolled triples! +6 bonus to total!");
        total += 6;
    }
    else
    {
        Console.WriteLine("You rolled doubles! +2 bonus to total!");
        total += 2;   
    }
}
Console.WriteLine($"Dice roll: {roll1} + {roll2} + {roll3} = {total}");
/*Se modifica el if, para tener dos else-if y un else, para complementar la funcionalidad del programa. Es importante que si se va a agregar un else en un programa que tiene varios else if, vaya hasta el final del programa y lo coloque.*/
if(total > 16)
{
    Console.WriteLine("You win a new car!");
}
else if(total >= 10)
{
    Console.WriteLine("You win a new laptop!");
}
else if(total == 7)
{
    Console.WriteLine("You win a trip for two!");
}
else
{
    Console.WriteLine("You win a kitten!");
}