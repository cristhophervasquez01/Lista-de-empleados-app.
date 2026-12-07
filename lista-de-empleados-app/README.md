# Lista de empleados

Aplicacion de consola en C# que administra empleados y departamentos mediante SQLite.

## Requisitos

- .NET SDK 10
- Windows con soporte para consolas interactivas

## Ejecutar

Desde la carpeta del proyecto:

```powershell
dotnet run
```

## Funciones

- Ver empleados
- Agregar empleados
- Actualizar empleados
- Eliminar empleados
- Salir

## Base de datos

La aplicacion utiliza `Database/empleados .db`. Si el archivo o la carpeta `Database/` no existen, la aplicacion los crea e inicializa las tablas `empleado` y `departamento` al iniciar. Una base de datos existente se conserva; el esquema se crea solo si las tablas no existen.

El archivo incluido `Database/consulta.sql` contiene un script para crear las tablas y cargar datos de ejemplo. Este script elimina las tablas existentes antes de crearlas, por lo que solo debe ejecutarse manualmente cuando se quiera reiniciar la base de datos.

## Arquitectura

Las carpetas `Models/`, `Database/` y `Services/` contienen, respectivamente, los modelos, la inicializacion/conexion SQLite y la logica de servicio. `GestorService` delega las operaciones de persistencia en `Repository/ListaRepository`; todas las consultas de la aplicacion se mantienen en el repositorio.
