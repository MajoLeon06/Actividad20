int cantidad = 0;
bool correcto;
bool correcto2;
int menor = 0;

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
for (int i = 0; i < numeros.Length; i++)
{
    do
    {
        Console.WriteLine("Ingresar número:");
        correcto2 = int.TryParse(Console.ReadLine(), out numeros[i]);
        if (!correcto2)
        {
            Console.WriteLine("Error");
        }
    } while (!correcto2);
}
menor = numeros[0];
for(int i=1;  i < numeros.Length; i++)
{
    if(numeros[i] < menor)
    {
        menor=numeros[i];
    }
}
Console.WriteLine($"Número menor: {menor}");