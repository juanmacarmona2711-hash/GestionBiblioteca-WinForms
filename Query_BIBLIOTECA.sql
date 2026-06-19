CREATE DATABASE BibliotecaEscritorio

USE BibliotecaEscritorio;
GO

CREATE TABLE usuarios (
    usuario VARCHAR(50) PRIMARY KEY NOT NULL,
        clave VARCHAR(50) NOT NULL,
            rol VARCHAR(20) NOT NULL,

);
GO

CREATE TABLE lectores (
    identificacion INT PRIMARY KEY NOT NULL,
        nombre NVARCHAR(80) NOT NULL,
            tipo NVARCHAR(20) NOT NULL CHECK (tipo IN ('Estudiante', 'Profesor')),
                telefono VARCHAR(20)
);
GO

CREATE TABLE libros (
    codigo INT PRIMARY KEY NOT NULL,
        titulo NVARCHAR(100) NOT NULL,
            autor NVARCHAR(80) NOT NULL,
                ruta_imagen VARCHAR(255),
                    estado NVARCHAR(20) NOT NULL DEFAULT 'Disponible' CHECK (estado IN ('Disponible', 'Prestado'))
);
GO

CREATE TABLE prestamos (
    id_prestamo INT IDENTITY(1,1) PRIMARY KEY NOT NULL,
        identificacion_lector INT FOREIGN KEY REFERENCES lectores(identificacion),
            codigo_libro INT FOREIGN KEY REFERENCES libros(codigo),
                fecha_prestamo DATE NOT NULL DEFAULT GETDATE(),
                    fecha_devolucion DATE,
                        estado_prestamo NVARCHAR(20) NOT NULL DEFAULT 'Activo' CHECK (estado_prestamo IN ('Activo', 'Reintegrado'))
);
GO

INSERT INTO usuarios VALUES 
('ad101', 'admin123', 'Administrador'),
('bi101', 'clave456', 'Bibliotecario'),
('inv101', 'leer789', 'Invitado'),
('ad102', 'admin123', 'Administrador'),
('bi102', 'clave456', 'Bibliotecario'),
('inv102', 'leer789', 'Invitado'), 
('ad103', 'admin123', 'Administrador'),
('bi103', 'clave456', 'Bibliotecario'),
('inv103', 'leer789', 'Invitado');
GO

INSERT INTO lectores VALUES 
(1001, 'Carlos Ramirez', 'Estudiante', '3110000001'),
(1002, 'Maria Gomez', 'Profesor', '3120000002'),
(1003, 'Andres Castro', 'Estudiante', '3130000003'),
(1004, 'Lucia Fernandez', 'Profesor', '3140000004');
GO

INSERT INTO libros (codigo, titulo, autor, ruta_imagen, estado) VALUES 
(101, 'Cien Años de Soledad', 'Gabriel Garcia Marquez', 'libro1.jpg', 'Disponible'),
(102, 'El Quijote de la Mancha', 'Miguel de Cervantes', 'libro2.jpg', 'Prestado'),
(103, 'Sapiens', 'Yuval Noah Harari', 'libro3.jpg', 'Disponible'),
(104, 'Calculo Integral', 'James Stewart', 'libro4.jpg', 'Prestado'),
(105, 'Programacion en C#', 'Luis Joyanes', 'libro5.jpg', 'Disponible');
GO

INSERT INTO prestamos (identificacion_lector, codigo_libro, fecha_prestamo, fecha_devolucion, estado_prestamo) VALUES 
(1001, 102, '2023-10-01', NULL, 'Activo'),
(1002, 104, '2023-10-15', NULL, 'Activo'),
(1003, 101, '2023-09-10', '2023-09-20', 'Reintegrado');
GO