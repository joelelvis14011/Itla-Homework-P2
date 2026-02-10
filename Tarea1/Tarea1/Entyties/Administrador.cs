using System;
using System.Collections.Generic;
using System.Text;

namespace Tarea1.Entyties
{
    public class Administrador : Docente
    {
        public string AreaResponsable { get; set; }
        public int NivelJerarquico { get; set; }
    }
}
