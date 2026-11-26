using System;

Console.Write("Introduce tu edad: ");
string? entrada = Console.ReadLine();

try
{
    int edad = int.Parse(entrada ?? string.Empty);

    if (edad < 0 || edad > 120)
    {
        throw new EdadInvalidaException("La edad debe estar entre 0 y 120 años");
    }

    Console.WriteLine($"Edad válida: {edad} años.");
}
catch (FormatException)
{
    Console.WriteLine("Error: Debes introducir un número válido");
}
catch (EdadInvalidaException ex)
{
    Console.WriteLine($"Error: {ex.Message}");
}
finally
{
    Console.WriteLine("Proceso de validación finalizado");
}