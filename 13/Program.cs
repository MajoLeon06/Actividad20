int cantidad = 0;
bool correcto;
bool correcto2;
int posicion = 0;
bool correcto3;
int contador = 0;
int valor = 0;

do
{
    Console.WriteLine("Ingrese la cantidad de números a registrar:");
    correcto = int.TryParse(Console.ReadLine(), out cantidad);
    if (!correcto || cantidad < 0)
    {
        Console.WriteLine("ERROR");
    }
} while (!correcto || cantidad < 0);

int[] numeros = new int[cantidad];
for (int i = 0; i < numeros.Length; i++)
{
    do
    {
        Console.WriteLine("Ingrese número");
        correcto2 = int.TryParse(Console.ReadLine(), out numeros[i]);
        if (!correcto2)
        {
            Console.WriteLine("ERROR");
        }
    } while (!correcto2);
}

int[]nuevo=new int[cantidad];
for(int i = 0;i<nuevo.Length;i++)
{
    nuevo[i] = numeros[i];
}
Console.WriteLine("Arreglo original:");
for(int i = 0; i<numeros.Length;i++)
{
    Console.WriteLine(numeros[i]);
}
Console.WriteLine();
Console.WriteLine("Arreglo nuevo:");
for (int i = 0; i < nuevo.Length; i++)
{
    Console.WriteLine(nuevo[i]);
}