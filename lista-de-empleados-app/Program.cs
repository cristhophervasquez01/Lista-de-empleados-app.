using ProyectoTarea.Services;
using ProyectoTarea.Screens;
using ProyectoTarea.Infrastructure;
using ProyectoTarea.Repository;

class Program {
  public static void Main() {
    try {
      string dbPath = FindDatabasePath();
      var database = new Database(dbPath);
      var repository = new ListaRepository(database);
      var gestorService = new GestorService(repository);
      var mainScreen = new MainScreen(gestorService);
      mainScreen.ShowUI();
    }
    catch (Exception exception) {
      Console.ForegroundColor = ConsoleColor.Red;
      Console.WriteLine($"Error al iniciar la aplicación: {exception.Message}");
      Console.ResetColor();
    }
  }

  private static string FindDatabasePath() {
    foreach (string startPath in new[] {
      Directory.GetCurrentDirectory(),
      AppContext.BaseDirectory
    }) {
      var directory = new DirectoryInfo(startPath);

      while (directory is not null) {
        string candidate = Path.Combine(directory.FullName, "Database", "empleados .db");
        if (Directory.Exists(Path.GetDirectoryName(candidate))) {
          return candidate;
        }

        directory = directory.Parent;
      }
    }

    return Path.Combine(Directory.GetCurrentDirectory(), "Database", "empleados .db");
  }
}