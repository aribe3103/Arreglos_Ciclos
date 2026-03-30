//UN PROGRAMA QUE EXPLICA CÓMO USAR LOS ARREGLOS CON CICLOS 

//Creamos un arreglo de strings para almacenar las vocales
string[] vocales = {"a","e","i","o","u" };
                   //0   1   2   3   4
Console.WriteLine(vocales[0]); //a
Console.WriteLine(vocales[1]); //e
Console.WriteLine(vocales[2]); //i
Console.WriteLine(vocales[3]); //o
Console.WriteLine(vocales[4]); //u

Console.WriteLine("------------------------------");

Console.WriteLine("Las vocales son:");
for (int i = 0; i < vocales.Length; i++)
{
    Console.WriteLine(vocales[i]);

}

Console.WriteLine("El tamaño del arreglo de las vocales es: " + vocales.Length);

Console.WriteLine("------------------------------");

string[] semana = {"Lunes","Martes","Miércoles","Jueves","Viernes","Sábado","Domingo"};
//                  0        1         2           3         4        5         6
Console.WriteLine("Los días de la semana son: ");
for (int k = 0; k < semana.Length; k++)
{
    Console.WriteLine(semana[k]);
}
Console.WriteLine("El tamaño del arreglo de los días de la semana es: " + semana.Length);

Console.WriteLine("------------------------------");

string[] abecedario = {"A", "B", "C","CH","D","E","F","G","H","I","J","K","L","M",
                       "N","Ñ", "O","P","Q","R","S","T","U","V","W","X",
                       "Y","Z"};
Console.WriteLine("Las letras del abecedario son: ");

for(int m = 0; m < abecedario.Length;m++)
{
    Console.Write(abecedario[m] + " ");
}
Console.WriteLine("\nEl tamaño del arreglo del abecedario es: " + abecedario.Length);

