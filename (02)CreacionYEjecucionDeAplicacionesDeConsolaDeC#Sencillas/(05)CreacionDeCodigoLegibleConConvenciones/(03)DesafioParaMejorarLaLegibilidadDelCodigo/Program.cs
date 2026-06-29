/*
    El propósito de nivel superior de este código es invertir una cadena y contar el número de veces que aparece un carácter determinado.
*/
string str = "The quick brown fox jumps over the lazy dog.";
char[] charMessage = str.ToCharArray();

Array.Reverse(charMessage);

int letterCount = 0;
foreach(char letter in charMessage)
{
    if(letter == 'o')
    {
        letterCount++;
    }
}
string newMessage = new string(charMessage);

Console.WriteLine(newMessage);
Console.WriteLine($"'o' appears {letterCount} times.");