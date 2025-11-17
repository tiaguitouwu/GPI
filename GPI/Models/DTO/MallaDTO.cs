using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace GPI.Models.DTO
{
    public class MallaDTO
    {
        public int Id_Malla { get; set; }
        public int Id_Carrera { get; set; }
        public int Id_Materia { get; set; }
        public int Semestre { get; set; }
        public string Tipo { get; set; }

        public string NombreMateria { get; set; }
        public string CodigoMateria { get; set; }
        public string NombreCarrera { get; set; }
    }

}
