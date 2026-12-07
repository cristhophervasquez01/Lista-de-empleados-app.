using Microsoft.Data.Sqlite;
using ProyectoTarea.Infrastructure;
using ProyectoTarea.Models;

namespace ProyectoTarea.Repository;

public class ListaRepository(Database database) {
  private readonly Database _database = database;

  public List<Empleado> FindAll() {
    using SqliteConnection connection = _database.GetConnection();
    using SqliteCommand command = connection.CreateCommand();
    command.CommandText = """
      SELECT e.id_empleado, e.nombre, e.cargo, e.horario, d.nombre_departamento
      FROM empleado e
      INNER JOIN departamento d
        ON e.id_departamento = d.id_departamento
      ORDER BY e.id_empleado;
      """;

    using SqliteDataReader reader = command.ExecuteReader();
    var empleados = new List<Empleado>();

    while (reader.Read()) {
      empleados.Add(new Empleado {
        Id = reader.GetInt32(0),
        Nombre = reader.GetString(1),
        Cargo = reader.GetString(2),
        Horario = reader.GetString(3),
        Departamento = reader.GetString(4)
      });
    }

    return empleados;
  }

  public bool Delete(int id) {
    using SqliteConnection connection = _database.GetConnection();
    using SqliteCommand command = connection.CreateCommand();
    command.CommandText = "DELETE FROM empleado WHERE id_empleado = @id;";
    command.Parameters.AddWithValue("@id", id);
    return command.ExecuteNonQuery() > 0;
  }

  public bool Create(Empleado empleado) {
    using SqliteConnection connection = _database.GetConnection();
    int departmentId = GetOrCreateDepartmentId(connection, empleado.Departamento);

    using SqliteCommand command = connection.CreateCommand();
    command.CommandText = """
      INSERT INTO empleado (id_empleado, nombre, cargo, horario, id_departamento)
      VALUES (@id, @nombre, @cargo, @horario, @departamento);
      """;
    command.Parameters.AddWithValue("@id", empleado.Id);
    command.Parameters.AddWithValue("@nombre", empleado.Nombre);
    command.Parameters.AddWithValue("@cargo", empleado.Cargo);
    command.Parameters.AddWithValue("@horario", empleado.Horario);
    command.Parameters.AddWithValue("@departamento", departmentId);
    return command.ExecuteNonQuery() > 0;
  }

  public bool Update(Empleado empleado) {
    using SqliteConnection connection = _database.GetConnection();
    int departmentId = GetOrCreateDepartmentId(connection, empleado.Departamento);

    using SqliteCommand command = connection.CreateCommand();
    command.CommandText = """
      UPDATE empleado
      SET nombre = @nombre,
          cargo = @cargo,
          horario = @horario,
          id_departamento = @departamento
      WHERE id_empleado = @id;
      """;
    command.Parameters.AddWithValue("@id", empleado.Id);
    command.Parameters.AddWithValue("@nombre", empleado.Nombre);
    command.Parameters.AddWithValue("@cargo", empleado.Cargo);
    command.Parameters.AddWithValue("@horario", empleado.Horario);
    command.Parameters.AddWithValue("@departamento", departmentId);
    return command.ExecuteNonQuery() > 0;
  }

  private static int GetOrCreateDepartmentId(SqliteConnection connection, string department) {
    using SqliteCommand findCommand = connection.CreateCommand();
    findCommand.CommandText = """
      SELECT id_departamento
      FROM departamento
      WHERE nombre_departamento = @departamento
      LIMIT 1;
      """;
    findCommand.Parameters.AddWithValue("@departamento", department);

    object? departmentId = findCommand.ExecuteScalar();
    if (departmentId is not null && departmentId is not DBNull) {
      return Convert.ToInt32(departmentId);
    }

    using SqliteCommand insertCommand = connection.CreateCommand();
    insertCommand.CommandText = """
      INSERT INTO departamento (nombre_departamento)
      VALUES (@departamento);
      SELECT last_insert_rowid();
      """;
    insertCommand.Parameters.AddWithValue("@departamento", department);
    return Convert.ToInt32(insertCommand.ExecuteScalar());
  }
}
