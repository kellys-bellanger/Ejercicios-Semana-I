// See https://aka.ms/new-console-template for more information

Console.WriteLine("Programa que sume los numeros pares e impares del 1 al 100");
int sumapares = 0;
int sumaimpares = 0;
for (int i = 1; i <= 100; i++)
{
    if (i % 2 == 0)
    {
        sumapares += i;
    }
    else
    {
        sumaimpares += i;
    }
}
Console.WriteLine($"La suma de los numeros pares es: {sumapares}");
Console.WriteLine($"La suma de los numeros impares es: {sumaimpares}");
