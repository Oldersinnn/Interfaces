using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Interfaces
{
    internal class Persona
    {
        public Persona()
        {
        }
        public Persona(string nombre, int edad, string cURP)
        {
            Nombre = nombre;
            Edad = edad;
            CURP = cURP;
        }

        public string Nombre { get; set; }
        public int Edad { get; set; }
        public string CURP { get; set; }
    }

}
