using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SistemaDeSeguridad.Interfaces
{
    public interface ISeguridad
    {
        string ObtenerTipo();
        void Activar();
    }
}
