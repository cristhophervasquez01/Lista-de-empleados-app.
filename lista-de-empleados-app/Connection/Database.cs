using Microsoft.Data.Sqlite;

namespace ProyectoTarea.Infrastructure;

public class Database {
  private readonly string _stringConnection;

  public Database(string dbPath) {
    ArgumentException.ThrowIfNullOrWhiteSpace(dbPath);

    string fullPath = Path.GetFullPath(dbPath);
    string? directory = Path.GetDirectoryName(fullPath);
    if (!string.IsNullOrEmpty(directory)) {
      Directory.CreateDirectory(directory);
    }

    _stringConnection = new SqliteConnectionStringBuilder {
      DataSource = fullPath,
      Mode = SqliteOpenMode.ReadWriteCreate
    }.ToString();

    Initialize();
  }

  private void Initialize() {
    using SqliteConnection connection = new(_stringConnection);
    connection.Open();

    using SqliteCommand command = connection.CreateCommand();
    command.CommandText = """
      CREATE TABLE IF NOT EXISTS departamento (
        id_departamento INTEGER PRIMARY KEY,
        nombre_departamento TEXT NOT NULL
      );

      CREATE TABLE IF NOT EXISTS empleado (
        id_empleado INTEGER PRIMARY KEY,
        nombre TEXT NOT NULL,
        cargo TEXT NOT NULL,
        horario TEXT NOT NULL,
        id_departamento INTEGER NOT NULL,
        FOREIGN KEY (id_departamento)
          REFERENCES departamento(id_departamento)
      );
      """;
    command.ExecuteNonQuery();
  }

  /// <summary>
  /// Devuelve una conexión abierta a la base de datos SQLite.
  /// </summary>
  public SqliteConnection GetConnection() {
    var connection = new SqliteConnection(_stringConnection);
    connection.Open();
    return connection;
  }
}
