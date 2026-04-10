int cantidad = 0;
bool correcto;
bool correcto2;
int dato = 0;
bool correcto3;
int contador = 0;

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
        if(!correcto2)
        {
            Console.WriteLine("ERROR");
        }
    } while (!correcto2);
}

Console.WriteLine("Indique el valor que desea analizar:");
correcto3= int.TryParse(Console.ReadLine(),out dato);

for(int i = 0;i < numeros.Length;i++)
{
    if (dato == numeros[i])
    {
        contador++;
    }
}
Console.WriteLine($"El número {dato} se repite {contador} veces");