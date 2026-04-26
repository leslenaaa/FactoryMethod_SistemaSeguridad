using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using SistemaDeSeguridad.Interfaces;

namespace SistemaDeSeguridad.Productos
{
    public class Camara : ISeguridad
    {
        public string ObtenerTipo() => "Camara de Seguridad";

        public void Activar()
        {
            Console.WriteLine($"[{ObtenerTipo()}] - Cámara activada. Transmitiendo video en vivo...");
        }
    }
}
