using Tarea1.Entyties;

namespace Tarea1

{

    internal class Program

    {

        static void Main(string[] args)

        {

            Estudiante estudiante = new Estudiante();

            estudiante.Nombre = "Joel Ant. Sanchez Rojas";

            estudiante.Edad = 27;

            estudiante.Carrera = "Desarrollo de Software";

            estudiante.Matricula = "20251311";

            Console.WriteLine(estudiante.Nombre);

            Console.WriteLine(estudiante.Edad);

            Console.WriteLine(estudiante.Carrera);

            Console.WriteLine(estudiante.Matricula);

        }

    }

}

