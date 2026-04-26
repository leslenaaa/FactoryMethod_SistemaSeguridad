using System;
using SistemaDeSeguridad.Interfaces;
using SistemaDeSeguridad.Productos;
using SistemaDeSeguridad.Fabricas;

Console.WriteLine("==== SISTEMA DE SEGURIDAD CON FACTORY METHOD ====");
Console.WriteLine("Dispositivos disponibles: Alarma, Camara, Sensor.");
Console.WriteLine("=================================================");

string[] solicitudes = { "Alarma", "Camara", "Sensor", "Laser" };

foreach (var solicitud in solicitudes)
{
    try
    {
        Console.WriteLine($"\nInstalando dispositivo: {solicitud}");
        ISeguridad dispositivo = SeguridadFactory.CrearDispositivo(solicitud);
        Console.WriteLine($"Dispositivo creado: {dispositivo.ObtenerTipo()}");
        dispositivo.Activar();
    }
    catch (Exception ex)
    {
        Console.WriteLine($"Error: {ex.Message}");
    }
}
Console.WriteLine("Presione cualquier tecla para salir...");
Console.ReadKey();

