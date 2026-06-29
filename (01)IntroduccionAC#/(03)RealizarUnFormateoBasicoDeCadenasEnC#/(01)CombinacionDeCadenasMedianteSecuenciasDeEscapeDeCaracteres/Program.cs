/*Las secuencias de escape son instrucciones para que el entorno de tiempo de ejecución para que inserte un carácter especial que afectará a la salida de una cadena, las secuencias comienzan con una barra diagonal inversa \.*/
/*Console.WriteLine("Hello\nWorld!"); 
Console.WriteLine("Hello\tWorld!");
Console.WriteLine("Hello \"World\"!");
Console.WriteLine("C:\\source\\repos\\");*/

Console.WriteLine("Generating invoices for customer \"Contoso Corp\" ... \n");
Console.WriteLine("Invoice: 1021\t\tComplete!");
Console.WriteLine("Invoice: 1022\t\tComplete!");
Console.Write("\nOutput Directory:\t");
/*Un literal de cadena textual conserva todos los espacios en blanco y los caracteres sin necesidad de usar una secuencia de escape para símbolos como " o \.*/
Console.Write(@"C:\invoices");

/*To generate Japanese invoices:
* Nihon no sikyū-sho o seisei suru ni wa:*/
Console.Write("\n\n\u65e5\u672c\u306e\u8acb\u6c42\u66f8\u3092\u751f\u6210\u3059\u308b\u306b\u306f\uff1a\n\t");
//User command to run an application
Console.WriteLine(@"C:\invoices\app.exe -j");