
Console.WriteLine("Ingrese el nombre de la Finca: ");
string? tempNombreFinca = Console.ReadLine();
string nombreFinca = string.IsNullOrEmpty(tempNombreFinca) ? "Finca Desconocida" : tempNombreFinca;

Console.WriteLine("Ingrese la longitud del terreno en varas: ");
string Longitud = Console.ReadLine() ?? "";
double longitud;
while (!double.TryParse(Longitud, out longitud) || longitud <= 0)
{
    Console.WriteLine("Por favor, ingrese un valor numérico válido para la longitud (mayor que 0): ");
    Longitud = Console.ReadLine() ?? "";
}
double ancho = 5.0;

double areaVaras = longitud * ancho;

double areaManzanas = areaVaras / 1428.8;

Console.WriteLine($"\nLa finca '{nombreFinca}' tiene un área de {areaVaras:F2} varas cuadradas, lo que equivale a {areaManzanas:F4} manzanas.");
