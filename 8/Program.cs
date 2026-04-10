int cantidad = 0;
bool correcto;
bool correcto2;
int impares = 0;

do
{
    Console.WriteLine("Ingrese la cantidad de datos a registrar:");
    correcto = int.TryParse(Console.ReadLine(), out cantidad);
    if (!correcto || cantidad < 0)
    {
        Console.WriteLine("Dato no válido... intente nuevamente");
    }
} while (!correcto || cantidad < 0);

int[] numeros = new int[cantidad];

for (int i = 0; i < numeros.Length; i++)
{
    do
    {
        Console.WriteLine("Ingrese número:");
        correcto2 = int.TryParse(Console.ReadLine(), out numeros[i]);
        if (!correcto2)
        {
            Console.WriteLine("Error");
        }
    } while (!correcto2);
    if (numeros[i] % 2 != 0)
    {
        impares++;
    }
}
Console.WriteLine($"Hay {impares} impares");