using Dapper;
using Eva1_Ramos_David.Models;
using Microsoft.Data.Sqlite;

namespace Eva1_Ramos_David.Data
{
    public class Marcas
    {
        private readonly SqliteConnection _conexion;

        public Marcas(string nombreBdd)
        {
            string rutaBdd = Path.Combine(
                Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData),
                nombreBdd);
            _conexion = new SqliteConnection($"Data Source={rutaBdd}");
            _conexion.Open();
            _conexion.Execute("PRAGMA foreign_keys = ON;");

            string sql = @"CREATE TABLE IF NOT EXISTS Marcas (
                               Id INTEGER PRIMARY KEY AUTOINCREMENT,
                               Nombre TEXT NOT NULL,
                               Pais TEXT NOT NULL
                           );";
            _conexion.Execute(sql);
        }

        public Marca InsertarMarca(Marca marca)
        {
            string sql = @"INSERT INTO Marcas (Nombre, Pais)
                           VALUES (@Nombre, @Pais);
                           SELECT last_insert_rowid();";
            marca.Id = _conexion.ExecuteScalar<int>(sql, marca);
            return marca;
        }

        public List<Marca> LeerMarcas()
        {
            string sql = "SELECT * FROM Marcas ORDER BY Id;";
            return _conexion.Query<Marca>(sql).AsList();
        }

        public Marca? LeerMarcaPorId(int id)
        {
            string sql = "SELECT * FROM Marcas WHERE Id = @Id;";
            return _conexion.QueryFirstOrDefault<Marca>(sql, new { Id = id });
        }

        public List<Marca> LeerMarcasPorNombre(string nombre)
        {
            string sql = "SELECT * FROM Marcas WHERE Nombre LIKE @Patron COLLATE NOCASE ORDER BY Id;";
            return _conexion.Query<Marca>(sql, new { Patron = $"%{nombre}%" }).AsList();
        }

        public bool ActualizarMarca(Marca marca)
        {
            string sql = @"UPDATE Marcas
                           SET Nombre = @Nombre,
                               Pais = @Pais
                           WHERE Id = @Id;";
            return _conexion.Execute(sql, marca) > 0;
        }

        public bool EliminarMarca(int id)
        {
            string sql = "DELETE FROM Marcas WHERE Id = @Id;";
            return _conexion.Execute(sql, new { Id = id }) > 0;
        }
    }
}
