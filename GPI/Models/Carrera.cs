using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace GPI.Models
{
    public class Carrera
    {
        public int Id_Carrera { get; set; }
        public int Id_Facultad { get; set; }
        public string Nombre { get; set; }
        public int Duracion_Anios { get; set; }
    }
}
