int cantidad;
bool correcto;
bool correcto2;
int suma = 0;

do
{
    Console.WriteLine("Ingrese la cantidad de números que desea registrar:");
    correcto = int.TryParse(Console.ReadLine(), out cantidad);
    if (!correcto || cantidad < 0)
    {
        Console.WriteLine("Dato no válido... intente nuevamente");
    }
} while (!correcto);

int[] numeros = new int[cantidad];

for (int i = 0; i < numeros.Length; i++)
{
    Console.WriteLine("Ingrese número:");
    correcto2 = int.TryParse(Console.ReadLine(), out numeros[i]);
    suma += numeros[i];
}
double promedio = suma / cantidad;
Console.WriteLine($"Promedio: {suma/cantidad}");