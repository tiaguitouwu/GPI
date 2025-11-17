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
    public class MateriaRepository
    {
        public async Task<IEnumerable<Materia>> GetAll()
        {
            using var conn = DbConnectionFactory.Create();
            return await conn.QueryAsync<Materia>(
                "SELECT * FROM materia ORDER BY codigo"
            );
        }

        public async Task<int> Create(Materia m)
        {
            using var conn = DbConnectionFactory.Create();
            return await conn.ExecuteAsync(
                @"INSERT INTO materia(codigo, nombre, creditos)
                  VALUES (@Codigo, @Nombre, @Creditos)",
                m
            );
        }

        public async Task<int> Update(Materia m)
        {
            using var conn = DbConnectionFactory.Create();
            return await conn.ExecuteAsync(
                @"UPDATE materia 
                  SET codigo=@Codigo, nombre=@Nombre, creditos=@Creditos
                  WHERE id_materia=@Id_Materia",
                m
            );
        }

        public async Task<int> Delete(int id)
        {
            using var conn = DbConnectionFactory.Create();
            return await conn.ExecuteAsync(
                "DELETE FROM materia WHERE id_materia=@id",
                new { id }
            );
        }
    }
}
