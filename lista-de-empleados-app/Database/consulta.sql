

DROP TABLE IF EXISTS empleado;
DROP TABLE IF EXISTS departamento;

CREATE TABLE departamento (
    id_departamento INTEGER PRIMARY KEY,
    nombre_departamento TEXT NOT NULL
);

CREATE TABLE empleado (
    id_empleado INTEGER PRIMARY KEY,
    nombre TEXT NOT NULL,
    cargo TEXT NOT NULL,
    horario TEXT NOT NULL,
    id_departamento INTEGER NOT NULL,
    FOREIGN KEY (id_departamento)
        REFERENCES departamento(id_departamento)
);

INSERT INTO departamento (
    id_departamento,
    nombre_departamento
) VALUES
(1, 'Administracion'),
(2, 'Tecnologia'),
(3, 'Recursos Humanos'),
(4, 'Finanzas'),
(5, 'Ventas');

INSERT INTO empleado (
    id_empleado,
    nombre,
    cargo,
    horario,
    id_departamento
) VALUES
(1, 'Maria Perez', 'Gerente', '07:00 AM - 03:00 PM', 1),
(2, 'Juan Rodriguez', 'Desarrollador', '09:00 AM - 05:00 PM', 2),
(3, 'Ana Martinez', 'Analista RH', '08:00 AM - 04:00 PM', 3),
(4, 'Carlos Gomez', 'Contador', '08:00 AM - 04:00 PM', 4),
(5, 'Luis Fernandez', 'Vendedor', '10:00 AM - 06:00 PM', 5);

SELECT
    e.id_empleado,
    e.nombre,
    e.cargo,
    e.horario,
    d.nombre_departamento
FROM empleado e
INNER JOIN departamento d
ON e.id_departamento = d.id_departamento;
