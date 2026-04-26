using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using SistemaDeSeguridad.Interfaces;

namespace SistemaDeSeguridad.Productos
{
    public class Sensor : ISeguridad
    {
        public string ObtenerTipo() => "Sensor de Movimiento";
        public void Activar()
        {
            Console.WriteLine($"[{ObtenerTipo()}] - Sensor activado. Detectando movimiento...");
        }
    }
}
