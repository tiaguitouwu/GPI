using Npgsql;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace GPI.Data
{
    public static class DbConnectionFactory
    {
        private static string connectionString =
            "Host=186.122.249.65;Database=GPI;Username=GPI;Password=GPI1234";

        public static NpgsqlConnection Create()
        {
            return new NpgsqlConnection(connectionString);
        }
    }
}
