using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using SistemaDeSeguridad.Interfaces;

namespace SistemaDeSeguridad.Productos
{
    public class Alarma : ISeguridad
    {
        public string ObtenerTipo() => "Alarma";

        public void Activar()
        {
            Console.WriteLine($"[{ObtenerTipo()}] - ¡ALARMA ACTIVADA! - ¡Monitoreo Necesario!");
        }
    }
}
