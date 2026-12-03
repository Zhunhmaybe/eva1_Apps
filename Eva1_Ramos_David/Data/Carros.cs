using Dapper;
using Eva1_Ramos_David.Models;
using Microsoft.Data.Sqlite;

namespace Eva1_Ramos_David.Data
{
    public class Carros
    {
        private readonly SqliteConnection _conexion;

        public Carros(string nombreBdd)
        {
            string rutaBdd = Path.Combine(
                Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData),
                nombreBdd);
            _conexion = new SqliteConnection($"Data Source={rutaBdd}");
            _conexion.Open();
            _conexion.Execute("PRAGMA foreign_keys = ON;");

            string sqlMarcas = @"CREATE TABLE IF NOT EXISTS Marcas (
                                     Id INTEGER PRIMARY KEY AUTOINCREMENT,
                                     Nombre TEXT NOT NULL,
                                     Pais TEXT NOT NULL
                                 );";
            _conexion.Execute(sqlMarcas);

            string sqlCarros = @"CREATE TABLE IF NOT EXISTS Carros (
                                     Id INTEGER PRIMARY KEY AUTOINCREMENT,
                                     Modelo TEXT NOT NULL,
                                     Anio INTEGER NOT NULL,
                                     Color TEXT NOT NULL,
                                     Precio REAL NOT NULL,
                                     IdMarca INTEGER NOT NULL,
                                     FOREIGN KEY (IdMarca) REFERENCES Marcas(Id) ON DELETE CASCADE
                                 );";
            _conexion.Execute(sqlCarros);
        }

        public Carro InsertarCarro(Carro carro)
        {
            string sql = @"INSERT INTO Carros (Modelo, Anio, Color, Precio, IdMarca)
                           VALUES (@Modelo, @Anio, @Color, @Precio, @IdMarca);
                           SELECT last_insert_rowid();";
            carro.Id = _conexion.ExecuteScalar<int>(sql, carro);
            return carro;
        }

        public List<Carro> LeerCarros()
        {
            string sql = "SELECT * FROM Carros ORDER BY Id;";
            return _conexion.Query<Carro>(sql).AsList();
        }

        public List<Carro> LeerPorMarca(int idMarca)
        {
            string sql = "SELECT * FROM Carros WHERE IdMarca = @IdMarca ORDER BY Id;";
            return _conexion.Query<Carro>(sql, new { IdMarca = idMarca }).AsList();
        }

        public bool ActualizarCarro(Carro carro)
        {
            string sql = @"UPDATE Carros
                           SET Modelo = @Modelo,
                               Anio = @Anio,
                               Color = @Color,
                               Precio = @Precio,
                               IdMarca = @IdMarca
                           WHERE Id = @Id;";
            return _conexion.Execute(sql, carro) > 0;
        }

        public bool EliminarCarro(int id)
        {
            string sql = "DELETE FROM Carros WHERE Id = @Id;";
            return _conexion.Execute(sql, new { Id = id }) > 0;
        }
    }
}
