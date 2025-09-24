using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DataSerializers.Clases
{
    public class Estudiante
    {
        public string Nombre { get; set; }
        public int Edad { get; set; }
        public double Nota1 { get; set; }
        public double Nota2 { get; set; }
        public double Nota3 { get; set; }
        public string Genero { get; set; }

        public List<string> Actividades { get; set; } = new List<string>();
        public double Promedio
        {
            get { return (Nota1 + Nota2 + Nota3) / 3.0; }
        }
        public string Estado
        {
            get { return Promedio >= 3.0 ? "Aprobado" : "Reprobado"; }
        }
    }
}




