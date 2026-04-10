int cantidad = 0;
bool correcto;
bool correcto2;
int posicion = 0;
bool correcto3;
int contador = 0;
int valor = 0;
int menor = 0;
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

for (int i = 0; i < cantidad - 1; i++)
{
    for (int j = 0; j < cantidad - 1 - i; j++)
    {
        if (numeros[j] > numeros[j + 1])
        {
            int temp = numeros[j];
            numeros[j] = numeros[j + 1];
            numeros[j + 1] = temp;
        }
    }
}
Console.WriteLine("Números ordenados de menor a mayor:");
for (int i = 0; i < cantidad; i++)
{
    Console.WriteLine(numeros[i]);
}