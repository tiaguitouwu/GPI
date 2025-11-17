using Dapper;
using GPI.Data;
using GPI.Models;
using GPI.Models.DTO;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace GPI.Repositories
{
    public class MallaRepository
    {
        public async Task<IEnumerable<MallaDTO>> GetByCarrera(int idCarrera)
        {
            using var conn = DbConnectionFactory.Create();
            var sql = @"
            SELECT 
                m.id_malla,
                m.id_carrera,
                m.id_materia,
                m.semestre,
                m.tipo,
                mat.nombre AS NombreMateria,
                mat.codigo AS CodigoMateria,
                c.nombre AS NombreCarrera
            FROM malla m
            JOIN materia mat ON mat.id_materia = m.id_materia
            JOIN carrera c ON c.id_carrera = m.id_carrera
            WHERE m.id_carrera = @idCarrera
            ORDER BY m.semestre, mat.nombre;
        ";

            var list = await conn.QueryAsync<MallaDTO>(sql, new { idCarrera });
            return list;
        }

        public async Task<int> Create(Malla m)
        {
            using var conn = DbConnectionFactory.Create();
            return await conn.ExecuteAsync(
                @"INSERT INTO malla(id_carrera,id_materia,semestre,tipo)
                  VALUES(@Id_Carrera,@Id_Materia,@Semestre,@Tipo)",
                m
            );
        }

        public async Task<int> Update(Malla m)
        {
            using var conn = DbConnectionFactory.Create();
            return await conn.ExecuteAsync(
                @"UPDATE malla
                  SET id_carrera=@Id_Carrera,
                      id_materia=@Id_Materia,
                      semestre=@Semestre,
                      tipo=@Tipo
                  WHERE id_malla=@Id_Malla",
                m
            );
        }

        public async Task<int> Delete(int id)
        {
            using var conn = DbConnectionFactory.Create();
            return await conn.ExecuteAsync(
                "DELETE FROM malla WHERE id_malla=@id",
                new { id }
            );
        }
    }
}
