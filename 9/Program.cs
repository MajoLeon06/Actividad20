using System.ComponentModel;

int cantidad = 0;
bool correcto;
bool correcto2;
int dato = 0;
bool correcto3;
int option = 0;
int posicion = 0;
bool correcto4;
bool correcto5;

do
{
    Console.WriteLine("Ingrese cuantos datos desea registrar:");
    correcto = int.TryParse(Console.ReadLine(), out cantidad);
    if (!correcto || cantidad < 0)
    {
        Console.WriteLine("Error");
    }
} while (!correcto || cantidad < 0);

int[] numeros = new int[cantidad];

for ( int i =0;  i < numeros.Length; i++ )
{
    do
    {
        Console.WriteLine("Ingrese número:");
        correcto2 = int.TryParse(Console.ReadLine(), out numeros[i]);
        if (!correcto2)
        {
            Console.WriteLine("ERROR");
        }
    } while (!correcto);
}

Console.WriteLine("¿QUÉ DESEA HACER?\n1:Buscar por posición\n2:Buscar valor específico");
do
{
    Console.WriteLine("Ingrese una opción:");
    correcto5 = int.TryParse(Console.ReadLine(), out option);
    if (!correcto5 || option < 1 || option > 2)
    {
        Console.WriteLine("ERROR");
    }
} while (!correcto5 || option < 1 || option > 2);
switch(option)
{
    case 1:
        Console.WriteLine("¿Qué dato desea visualizar?");
        correcto4 = int.TryParse(Console.ReadLine(), out posicion);
        Console.WriteLine($"Dato encontrado: {numeros[posicion]}");
        break;
    case 2:
        Console.WriteLine("Ingrese el valor que desea buscar:");
        correcto3 = int.TryParse(Console.ReadLine(), out dato);

        for (int i = 0; i < numeros.Length; i++)
        {
            if (dato == numeros[i])
            {
                Console.WriteLine($"Dato encontrado satisfactoriamente: {numeros[i]}");
            }

        }
        break;
}

