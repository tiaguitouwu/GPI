using Dapper;
using GPI.Data;
using GPI.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace GPI.Repositories
{
    public class CarreraRepository
    {
        public async Task<IEnumerable<dynamic>> GetAll()
        {
            using var conn = DbConnectionFactory.Create();
            return await conn.QueryAsync(
                @"SELECT c.id_carrera,
                    c.nombre,
                    c.duracion_anios,
                    c.id_facultad,
                    f.nombre AS NombreFacultad
                FROM carrera c
                JOIN facultad f ON c.id_facultad = f.id_facultad
                ORDER BY c.nombre"
            );
        }

        public async Task<IEnumerable<Carrera>> GetByFacultad(int idFacultad)
        {
            using var conn = DbConnectionFactory.Create();
            return await conn.QueryAsync<Carrera>(
                "SELECT * FROM carrera WHERE id_facultad=@id ORDER BY nombre",
                new { id = idFacultad }
            );
        }

        public async Task<int> Create(Carrera c)
        {
            using var conn = DbConnectionFactory.Create();
            return await conn.ExecuteAsync(
                @"INSERT INTO carrera(id_facultad, nombre, duracion_anios)
                  VALUES (@Id_Facultad, @Nombre, @Duracion_Anios)",
                c
            );
        }

        public async Task<int> Update(Carrera c)
        {
            using var conn = DbConnectionFactory.Create();
            return await conn.ExecuteAsync(
                @"UPDATE carrera
                  SET id_facultad=@Id_Facultad,
                      nombre=@Nombre,
                      duracion_anios=@Duracion_Anios
                  WHERE id_carrera=@Id_Carrera",
                c
            );
        }

        public async Task<int> Delete(int id)
        {
            using var conn = DbConnectionFactory.Create();
            return await conn.ExecuteAsync(
                "DELETE FROM carrera WHERE id_carrera=@id",
                new { id }
            );
        }
    }
}
