using System;
using System.Collections.Generic;
using System.Text;

namespace Tarea1.Entyties
{
    public class Empleado : MiembroDeLaComunidad
    {
        public string Cargo { get; set; }
        public double Salario { get; set; }
    }
}
