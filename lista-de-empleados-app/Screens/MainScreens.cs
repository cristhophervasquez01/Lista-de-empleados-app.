using ProyectoTarea.Models;
using ProyectoTarea.Services;
using Spectre.Console;

namespace ProyectoTarea.Screens;

public class MainScreen(GestorService gestorService) {
  private readonly GestorService _gestorService = gestorService;

  private readonly (string Text, int Value)[] choices = [
    ("1. Ver empleados", 1),
    ("2. Eliminar empleado", 2),
    ("3. Agregar empleado", 3),
    ("4. Actualizar empleado", 4),
    ("5. Salir", 0),
  ];

  public void ShowUI() {
    AnsiConsole.Clear();

    var figlet = new FigletText("Lista de empleados") {
      Color = Color.Green,
      Justification = Justify.Center
    };

    AnsiConsole.Write(figlet);

    while (true) {
      var prompt = new SelectionPrompt<(string Text, int Value)>()
        .Title("Indica una acción a realizar:")
        .AddChoices(choices)
        .HighlightStyle("DarkViolet_1")
        .WrapAround()
        .UseConverter(choice => choice.Text);

      var option = AnsiConsole.Prompt(prompt);

      switch (option.Value) {
        case 1:
          MostrarEmpleados();
          break;

        case 2:
          EliminarEmpleado();
          break;

        case 3:
          AgregarEmpleado();
          break;

        case 4:
          ActualizarEmpleado();
          break;

        case 0:
          AnsiConsole.Clear();
          AnsiConsole.MarkupLine("[DarkViolet_1]¡Fin del programa![/]");
          return;
      }
    }
  }

  private void MostrarEmpleados() {
    AnsiConsole.Clear();
    List<Empleado> empleados = _gestorService.FindAll();

    if (empleados.Count == 0) {
      AnsiConsole.MarkupLine("[DarkOrange]¡No hay empleados para mostrar![/]");
      return;
    }

    var table = new Table();
    table.AddColumn("Id");
    table.AddColumn("Nombre");
    table.AddColumn("Cargo");
    table.AddColumn("Departamento");
    table.AddColumn("Horario");

    foreach (Empleado empleado in empleados) {
      table.AddRow(
        empleado.Id.ToString(),
        empleado.Nombre,
        empleado.Cargo,
        empleado.Departamento,
        empleado.Horario
      );
    }

    AnsiConsole.Write(table);
  }

  private void EliminarEmpleado() {
    AnsiConsole.Clear();

    if (_gestorService.FindAll().Count == 0) {
      AnsiConsole.MarkupLine("[DarkOrange]¡No hay empleados para eliminar![/]");
      return;
    }

    int id = AnsiConsole.Ask<int>("Indica el id que quieres eliminar: ");
    AnsiConsole.WriteLine("");

    if (!AnsiConsole.Confirm("¿Estás seguro?")) {
      AnsiConsole.MarkupLine("\n[yellow]Operación cancelada![/]\n");
      return;
    }

    if (_gestorService.Delete(id)) {
      AnsiConsole.MarkupLine("\n[DarkViolet_1]Empleado eliminado![/]\n");
      return;
    }

    AnsiConsole.MarkupLine("\n[red]Empleado no encontrado![/]\n");
  }

  private void AgregarEmpleado() {
    AnsiConsole.Clear();

    string nombre = AnsiConsole.Ask<string>("[DarkGoldenrod]Nombre del empleado: [/]");
    string cargo = AnsiConsole.Ask<string>("[DarkGoldenrod]Cargo: [/]");
    string departamento = AnsiConsole.Ask<string>("[DarkGoldenrod]Departamento: [/]");
    string horario = AnsiConsole.Ask<string>("[DarkGoldenrod]Horario: [/]");

    List<Empleado> empleados = _gestorService.FindAll();
    int maxId = empleados.Count > 0 ? empleados.Max(empleado => empleado.Id) : 0;

    var empleado = new Empleado {
      Id = maxId + 1,
      Nombre = nombre,
      Cargo = cargo,
      Departamento = departamento,
      Horario = horario
    };

    if (AnsiConsole.Confirm("¿Estás seguro?")) {
      _gestorService.Create(empleado);
      AnsiConsole.MarkupLine("\n[DarkViolet_1]Empleado agregado![/]\n");
    }
    else {
      AnsiConsole.MarkupLine("\n[yellow]Operación cancelada![/]\n");
    }
  }

  private void ActualizarEmpleado() {
    AnsiConsole.Clear();

    List<Empleado> empleados = _gestorService.FindAll();
    if (empleados.Count == 0) {
      AnsiConsole.MarkupLine("[DarkOrange]¡No hay empleados para actualizar![/]");
      return;
    }

    int id = AnsiConsole.Ask<int>("Indica el id que quieres actualizar: ");
    Empleado? empleadoActual = empleados.FirstOrDefault(empleado => empleado.Id == id);

    if (empleadoActual is null) {
      AnsiConsole.MarkupLine("\n[red]Empleado no encontrado![/]\n");
      return;
    }

    string nombre = AnsiConsole.Ask(
      $"Nombre actual: [green]{empleadoActual.Nombre}[/]\nNuevo nombre:",
      empleadoActual.Nombre
    );
    string cargo = AnsiConsole.Ask(
      $"Cargo actual: [green]{empleadoActual.Cargo}[/]\nNuevo cargo:",
      empleadoActual.Cargo
    );
    string departamento = AnsiConsole.Ask(
      $"Departamento actual: [green]{empleadoActual.Departamento}[/]\nNuevo departamento:",
      empleadoActual.Departamento
    );
    string horario = AnsiConsole.Ask(
      $"Horario actual: [green]{empleadoActual.Horario}[/]\nNuevo horario:",
      empleadoActual.Horario
    );

    var empleadoActualizado = new Empleado {
      Id = id,
      Nombre = nombre,
      Cargo = cargo,
      Departamento = departamento,
      Horario = horario
    };

    if (AnsiConsole.Confirm("¿Estás seguro?")) {
      if (_gestorService.Update(empleadoActualizado)) {
        AnsiConsole.MarkupLine("\n[DarkViolet_1]Empleado actualizado![/]\n");
      }
      else {
        AnsiConsole.MarkupLine("\n[red]No fue posible actualizar el empleado![/]\n");
      }
    }
    else {
      AnsiConsole.MarkupLine("\n[yellow]Operación cancelada![/]\n");
    }
  }
}
