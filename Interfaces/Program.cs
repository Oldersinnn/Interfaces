using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Interfaces
{
    internal class Program
    {
        enum Menu
        {
            Crear = 1,
            Consultar,
            Eliminar,
            Modificar,
            Contar,
            Exportar,
            Salir
        }
        static void Main(string[] args)
        {
            Contrato contrato = new Contrato();
            int opcion = 0;
            do
            {
                Console.WriteLine("Seleccione una opción:");
                Console.WriteLine("1. Crear alumno");
                Console.WriteLine("2. Eliminar alumno");
                Console.WriteLine("3. Consultar alumnos");
                Console.WriteLine("4. Modificar alumno");
                Console.WriteLine("5. Contar alumnos");
                Console.WriteLine("6. Exportar a Excel");
                Console.WriteLine("7. Salir");
                opcion = int.Parse(Console.ReadLine());
                switch (opcion)
                {
                    case (int)Menu.Crear:
                        contrato.CreaAlumno();
                        break;
                    case (int)Menu.Eliminar:
                        contrato.EliminaAlumno();
                        break;
                    case (int)Menu.Consultar:
                        contrato.ConsultaAlumno();
                        break;
                    case (int)Menu.Modificar:
                        contrato.ModificaAlumno();
                        break;
                    case (int)Menu.Contar:
                        contrato.ContarAlumnos();
                        break;
                    case (int)Menu.Salir:
                        Console.WriteLine("Saliendo del programa...");
                        break;
                    case (int)Menu.Exportar:
                         ExportarExcel exportar = new ExportarExcel();
                            exportar.Exportar(contrato.MandarLista());

                        break;
                    default:
                        Console.WriteLine("Opción no válida, intente de nuevo.");
                        break;
                }
            } while (opcion != (int)Menu.Salir);
        }
    }
}
