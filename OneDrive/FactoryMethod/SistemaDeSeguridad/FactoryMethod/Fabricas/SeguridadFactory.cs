using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using SistemaDeSeguridad.Interfaces;
using SistemaDeSeguridad.Productos;

namespace SistemaDeSeguridad.Fabricas
{
    public class SeguridadFactory
    {
        public static ISeguridad CrearDispositivo(string tipoDispositivo)
        {
            return tipoDispositivo.ToUpper() switch
            {
                "CAMARA" => new Camara(),
                "SENSOR" => new Sensor(),
                "ALARMA" => new Alarma(),
                _ => throw new ArgumentException($"Tipo de dispositivo '{tipoDispositivo}' no reconocido.")
            };
        }
    }
}
