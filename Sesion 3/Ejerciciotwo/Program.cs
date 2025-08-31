// See https://aka.ms/new-console-template for more information

Console.WriteLine("Programa lee numeros ingresados y muestre cual es mayor y cual es menor. Cuando digites -99 el programa se terminara");
int numero;
int mayor = int.MinValue;
int menor = int.MaxValue;
do
{
    Console.WriteLine("Ingresa un numero: ");
    numero = Convert.ToInt32(Console.ReadLine());
    if (numero != -99)
    {
        if (numero > mayor)
        {
            mayor = numero;
        }
        if (numero < menor)
        {
            menor = numero;
        }
    }
} while (numero != -99);
Console.WriteLine($"El numero mayor es: {mayor}");
Console.WriteLine($"El numero menor es: {menor}");

