using ProyectoTarea.Models;
using ProyectoTarea.Repository;

namespace ProyectoTarea.Services;

public class GestorService(ListaRepository repository) {
  private readonly ListaRepository _repository = repository;

  public List<Empleado> FindAll() => _repository.FindAll();

  public bool Delete(int id) => _repository.Delete(id);

  public bool Create(Empleado empleado) => _repository.Create(empleado);

  public bool Update(Empleado empleado) => _repository.Update(empleado);
}