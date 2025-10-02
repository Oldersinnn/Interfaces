using DocumentFormat.OpenXml.Wordprocessing;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Interfaces
{
    internal class Contrato : IContrato
    {
        private List<Alumno> alumnos = new List<Alumno>();
        Alumno alumno = new Alumno();
        public void ConsultaAlumno()
        {
            foreach (var item in alumnos)
            {
                Console.WriteLine($"Nombre: {item.Nombre}, Edad: {item.Edad}, CURP: {item.CURP}, Matricula: {item.Matricula}");
            }
        }

        public int ContarAlumnos()
        {
            int count = alumnos.Count;
            Console.WriteLine($"Número total de alumnos registrados: {count}");
            return count;
        }

        public void CreaAlumno()
        {
            Console.WriteLine($"Número de alumnos a registrar: ");
            int numeroAlumnos = int.Parse(Console.ReadLine());
            for (int i = 0; i < numeroAlumnos; i++)
            {
                Console.WriteLine("Ingrese el nombre del alumno:");
                string nombre = Console.ReadLine();
                Console.WriteLine("Ingrese la edad del alumno:");
                int edad = int.Parse(Console.ReadLine());
                Console.WriteLine("Ingrese la CURP del alumno:");
                string curp = Console.ReadLine();
                Console.WriteLine("Ingrese la matrícula del alumno:");
                int matricula = int.Parse(Console.ReadLine());
                alumnos.Add(new Alumno(nombre, edad, curp, matricula));
            }

        }

        public void EliminaAlumno()
        {
            Console.WriteLine("Ingrese la matrícula del alumno a eliminar:");
            int matricula = int.Parse(Console.ReadLine());
            var alumnoAEliminar = alumnos.FirstOrDefault(a => a.Matricula == matricula);
            if (alumnoAEliminar != null)
            {
                alumnos.Remove(alumnoAEliminar);
                Console.WriteLine("Alumno eliminado exitosamente.");
            }
            else
            {
                Console.WriteLine("Alumno no encontrado.");
            }
        }

        public void ModificaAlumno()
        {
            Console.WriteLine("Ingrese la matrícula del alumno a modificar:");
            int matricula = int.Parse(Console.ReadLine());
            var alumnoAModificar = alumnos.FirstOrDefault(a => a.Matricula == matricula);
            if (alumnoAModificar != null)
            {
                Console.WriteLine("Ingrese el nuevo nombre del alumno:");
                alumnoAModificar.Nombre = Console.ReadLine();
                Console.WriteLine("Ingrese la nueva edad del alumno:");
                alumnoAModificar.Edad = int.Parse(Console.ReadLine());
                Console.WriteLine("Ingrese la nueva CURP del alumno:");
                alumnoAModificar.CURP = Console.ReadLine();
                Console.WriteLine("Alumno modificado exitosamente.");
            }
            else
            {
                Console.WriteLine("Alumno no encontrado.");
            }
        }
        public List<Alumno> MandarLista()
        {
            return alumnos;
        }
    }
}
