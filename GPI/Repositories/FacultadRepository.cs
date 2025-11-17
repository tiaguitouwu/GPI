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
    public class FacultadRepository
    {
        public async Task<IEnumerable<Facultad>> GetAll()
        {
            using var conn = DbConnectionFactory.Create();
            return await conn.QueryAsync<Facultad>("SELECT * FROM facultad ORDER BY nombre");
        }

        public async Task<int> Create(Facultad f)
        {
            using var conn = DbConnectionFactory.Create();
            return await conn.ExecuteAsync(
                "INSERT INTO facultad(nombre) VALUES(@Nombre)",
                f
            );
        }

        public async Task<int> Update(Facultad f)
        {
            using var conn = DbConnectionFactory.Create();
            return await conn.ExecuteAsync(
                "UPDATE facultad SET nombre=@Nombre WHERE id_facultad=@Id_Facultad",
                f
            );
        }

        public async Task<int> Delete(int id)
        {
            using var conn = DbConnectionFactory.Create();
            return await conn.ExecuteAsync(
                "DELETE FROM facultad WHERE id_facultad=@id",
                new { id }
            );
        }
    }
}
