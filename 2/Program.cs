bool correcto;
int cantidad = 0;
bool correcto2;

do
{
    Console.WriteLine("Ingrese la cantidad de números que desea registrar:");
    correcto = int.TryParse(Console.ReadLine(), out cantidad);
    if (!correcto || cantidad < 0)
    {
        Console.WriteLine("Dato no válido... intente nuevamente");
    }
} while (!correcto || cantidad < 0);

int[] numeros = new int[cantidad];

for (int i = 0; i < cantidad; i++)
{
    do
    {
        Console.WriteLine("Ingrese número:");
        correcto2 = int.TryParse(Console.ReadLine(), out numeros[i]);
        if (!correcto2)
        {
            Console.WriteLine("Dato no válido... intente nuevamente");
        }
    } while (!correcto2);
}
Console.Clear();

int contador = cantidad-1;
Console.WriteLine("Números ingresados:");
while (contador>=0)
{
    Console.WriteLine(numeros[contador]);
    contador--;
}