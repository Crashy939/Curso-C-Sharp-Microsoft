/*Al declarar una variable con la palabra clave var, es obligatorio inicializarla, ya que el compilador trata la variable dependiendo de que valor se asigne, pero el tipo de valor una vez asignado, ya no se puede cambiar.*/
var message = "Hello world!";
// message = 654 <- Marcara error en la compilación
var message2 = 123;
Console.WriteLine(message);
Console.WriteLine(message2);