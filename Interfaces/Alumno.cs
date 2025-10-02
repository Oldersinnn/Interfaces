using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Interfaces
{
    internal class Alumno : Persona
    {
        public Alumno()
        {
        }

        public Alumno(string nombre, int edad, string cURP, int matricula) : base(nombre, edad, cURP)
        {
            Matricula = matricula;
        }
        public int Matricula { get; set; }
    }
}
