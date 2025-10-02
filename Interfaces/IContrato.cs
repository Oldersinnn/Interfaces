using DocumentFormat.OpenXml.Office2010.ExcelAc;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Interfaces
{
    internal interface IContrato
    {
        void CreaAlumno();
        void EliminaAlumno();
        void ConsultaAlumno();
        void ModificaAlumno();
        int ContarAlumnos();
        List<Alumno> MandarLista();
    }
}
