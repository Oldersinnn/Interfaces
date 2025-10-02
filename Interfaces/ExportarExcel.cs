using ClosedXML.Excel;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Interfaces
{
    internal class ExportarExcel
    {
        Alumno alumno = new Alumno();

        public void Exportar(List<Alumno> alumnos)
        {
            using (var workbook = new XLWorkbook())
            {

                var worksheet = workbook.Worksheets.Add("Alumnos");
                string ruta = Environment.GetFolderPath(Environment.SpecialFolder.Desktop) + @"\Alumnos.xlsx";
                // Encabezados
                worksheet.Cell(1, 1).Value = "Nombre";
                worksheet.Cell(1, 2).Value = "Edad";
                worksheet.Cell(1, 3).Value = "CURP";
                worksheet.Cell(1, 4).Value = "Matricula";

                // Datos
                for (int i = 0; i < alumnos.Count; i++)
                {
                    worksheet.Cell(i + 2, 1).Value = alumnos[i].Nombre;
                    worksheet.Cell(i + 2, 2).Value = alumnos[i].Edad;
                    worksheet.Cell(i + 2, 3).Value = alumnos[i].CURP;
                    worksheet.Cell(i + 2, 4).Value = alumnos[i].Matricula;
                }

                workbook.SaveAs(ruta);
            }
        }
    }
}
