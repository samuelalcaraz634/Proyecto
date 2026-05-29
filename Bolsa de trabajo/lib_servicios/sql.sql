CREATE DATABASE db_bolsa_trabajo;
GO

USE db_bolsa_trabajo;
GO
CREATE TABLE [Empresas] (
    [Id] INT NOT NULL PRIMARY KEY IDENTITY(1,1),
    [Nombre] NVARCHAR(200) NOT NULL,
    [Nit] NVARCHAR(50) NOT NULL,
    [Direccion] NVARCHAR(200) NOT NULL,
    [Telefono] NVARCHAR(50) NOT NULL,
    [Correo] NVARCHAR(100) NOT NULL,
    [Ciudad] NVARCHAR(100) NOT NULL,
    [FechaRegistro] DATETIME NOT NULL DEFAULT GETDATE()
);
CREATE TABLE [Candidatos] (
    [Id] INT NOT NULL PRIMARY KEY IDENTITY(1,1),
    [Documento] NVARCHAR(50) NOT NULL,
    [Nombre] NVARCHAR(200) NOT NULL,
    [Apellido] NVARCHAR(200) NOT NULL,
    [Telefono] NVARCHAR(50) NOT NULL,
    [Correo] NVARCHAR(100) NOT NULL,
    [Direccion] NVARCHAR(200) NOT NULL,
    [FechaNacimiento] DATE NOT NULL,
    [Ciudad] NVARCHAR(100) NOT NULL
);
CREATE TABLE Roles (
        Id          INT IDENTITY(1,1) PRIMARY KEY,
        Nombre      NVARCHAR(100)   NOT NULL,
        Descripcion NVARCHAR(255)   NULL,
        Estado      NVARCHAR(50)    NOT NULL DEFAULT 'Activo'
    );
CREATE TABLE [Usuarios] (
    [Id] INT NOT NULL PRIMARY KEY IDENTITY(1,1),
    [Usuario] NVARCHAR(100) NOT NULL,
    [Clave] NVARCHAR(100) NOT NULL,
    [Rol] INT NOT NULL REFERENCES [Roles]([Id]),
    [Estado] NVARCHAR(50) NOT NULL DEFAULT 'Activo'
);
CREATE TABLE [Categorias] (
    [Id] INT NOT NULL PRIMARY KEY IDENTITY(1,1),
    [Nombre] NVARCHAR(100) NOT NULL,
    [Descripcion] NVARCHAR(200)
);
CREATE TABLE [Vacantes] (
    [Id] INT NOT NULL PRIMARY KEY IDENTITY(1,1),
    [Empresa] INT NOT NULL REFERENCES [Empresas]([Id]),
    [Categoria] INT NOT NULL REFERENCES [Categorias]([Id]),
    [Titulo] NVARCHAR(200) NOT NULL,
    [Descripcion] NVARCHAR(500) NOT NULL,
    [Salario] DECIMAL(10,2) NOT NULL,
    [Ciudad] NVARCHAR(100) NOT NULL,
    [FechaPublicacion] DATETIME NOT NULL DEFAULT GETDATE(),
    [Estado] NVARCHAR(50) NOT NULL DEFAULT 'Disponible'
);
CREATE TABLE [HojasdeVida] (
    [Id] INT NOT NULL PRIMARY KEY IDENTITY(1,1),
    [Candidato] INT NOT NULL REFERENCES [Candidatos]([Id]),
    [Perfil] NVARCHAR(500) NOT NULL,
    [Experiencia] NVARCHAR(500) NOT NULL,
    [Estudios] NVARCHAR(500) NOT NULL,
    [FechaRegistro] DATETIME NOT NULL DEFAULT GETDATE()
);
CREATE TABLE [Postulaciones] (
    [Id] INT NOT NULL PRIMARY KEY IDENTITY(1,1),
    [Vacante] INT NOT NULL REFERENCES [Vacantes]([Id]),
    [Candidato] INT NOT NULL REFERENCES [Candidatos]([Id]),
    [FechaPostulacion] DATETIME NOT NULL DEFAULT GETDATE(),
    [Estado] NVARCHAR(50) NOT NULL DEFAULT 'Pendiente'
);
CREATE TABLE [Entrevistas] (
    [Id] INT NOT NULL PRIMARY KEY IDENTITY(1,1),
    [Postulacion] INT NOT NULL REFERENCES [Postulaciones]([Id]),
    [Fecha] DATETIME NOT NULL,
    [Lugar] NVARCHAR(200) NOT NULL,
    [Resultado] NVARCHAR(100)
);

CREATE TABLE [Contratos] (
    [Id] INT NOT NULL PRIMARY KEY IDENTITY(1,1),
    [Candidato] INT NOT NULL REFERENCES [Candidatos]([Id]),
    [Empresa] INT NOT NULL REFERENCES [Empresas]([Id]),
    [FechaInicio] DATE NOT NULL,
    [FechaFin] DATE,
    [Salario] DECIMAL(10,2) NOT NULL,
    [TipoContrato] NVARCHAR(100) NOT NULL
);
CREATE TABLE [Experiencias] (
    [Id] INT NOT NULL PRIMARY KEY IDENTITY(1,1),
    [Candidato] INT NOT NULL REFERENCES [Candidatos]([Id]),
    [Empresa] NVARCHAR(200) NOT NULL,
    [Cargo] NVARCHAR(100) NOT NULL,
    [FechaInicio] DATE NOT NULL,
    [FechaFin] DATE
);
CREATE TABLE [Estudios] (
    [Id] INT NOT NULL PRIMARY KEY IDENTITY(1,1),
    [Candidato] INT NOT NULL REFERENCES [Candidatos]([Id]),
    [Institucion] NVARCHAR(200) NOT NULL,
    [Titulo] NVARCHAR(200) NOT NULL,
    [FechaGraduacion] DATE
);
CREATE TABLE [Habilidades] (
    [Id] INT NOT NULL PRIMARY KEY IDENTITY(1,1),
    [Nombre] NVARCHAR(100) NOT NULL,
    [Descripcion] NVARCHAR(200)
);
CREATE TABLE [CandidatoHabilidades] (
    [Id] INT NOT NULL PRIMARY KEY IDENTITY(1,1),
    [Candidato] INT NOT NULL REFERENCES [Candidatos]([Id]),
    [Habilidad] INT NOT NULL REFERENCES [Habilidades]([Id]),
    [Nivel] NVARCHAR(50) NOT NULL
);
CREATE TABLE [Notificaciones] (
    [Id] INT NOT NULL PRIMARY KEY IDENTITY(1,1),
    [Candidato] INT NOT NULL REFERENCES [Candidatos]([Id]),
    [Mensaje] NVARCHAR(300) NOT NULL,
    [Fecha] DATETIME NOT NULL DEFAULT GETDATE(),
    [Estado] NVARCHAR(50) NOT NULL DEFAULT 'No Leida'
);
CREATE TABLE [Auditorias] (
    [Id]          INT NOT NULL PRIMARY KEY IDENTITY(1,1),
    [RegistroId]  INT NOT NULL DEFAULT 0,
    [Entidad]     NVARCHAR(100) NULL,
    [Descripcion] NVARCHAR(200) NULL,
    [Fecha]       DATETIME NOT NULL DEFAULT GETDATE(),
    [Usuario]   INT NOT NULL DEFAULT 1 REFERENCES [Usuarios]([Id])
);
GO

CREATE TABLE [Idiomas] (
    [Id] INT NOT NULL PRIMARY KEY IDENTITY(1,1),
    [Nombre] NVARCHAR(100) NOT NULL,
    [Nivel] NVARCHAR(50) NOT NULL
);

CREATE TABLE [CandidatoIdiomas] (
    [Id] INT NOT NULL PRIMARY KEY IDENTITY(1,1),
    [Candidato] INT NOT NULL REFERENCES [Candidatos]([Id]),
    [Idioma] INT NOT NULL REFERENCES [Idiomas]([Id])
);

CREATE TABLE [Certificaciones] (
    [Id] INT NOT NULL PRIMARY KEY IDENTITY(1,1),
    [Candidato] INT NOT NULL REFERENCES [Candidatos]([Id]),
    [Nombre] NVARCHAR(200) NOT NULL,
    [Institucion] NVARCHAR(200) NOT NULL,
    [FechaCertificacion] DATE NOT NULL
);


CREATE TABLE [ReferenciasLaborales] (
    [Id] INT NOT NULL PRIMARY KEY IDENTITY(1,1),
    [Candidato] INT NOT NULL REFERENCES [Candidatos]([Id]),
    [NombreReferencia] NVARCHAR(200) NOT NULL,
    [Empresa] NVARCHAR(200) NOT NULL,
    [Telefono] NVARCHAR(50) NOT NULL
);

CREATE TABLE [Favoritos] (
    [Id] INT NOT NULL PRIMARY KEY IDENTITY(1,1),
    [Candidato] INT NOT NULL REFERENCES [Candidatos]([Id]),
    [Vacante] INT NOT NULL REFERENCES [Vacantes]([Id]),
    [Fecha] DATETIME NOT NULL DEFAULT GETDATE()
);

CREATE TABLE [Mensajes] (
    [Id] INT NOT NULL PRIMARY KEY IDENTITY(1,1),
    [Empresa] INT NOT NULL REFERENCES [Empresas]([Id]),
    [Candidato] INT NOT NULL REFERENCES [Candidatos]([Id]),
    [Mensaje] NVARCHAR(500) NOT NULL,
    [Fecha] DATETIME NOT NULL DEFAULT GETDATE()
);
CREATE TABLE [Pagos] (
    [Id] INT NOT NULL PRIMARY KEY IDENTITY(1,1),
    [Empresa] INT NOT NULL REFERENCES [Empresas]([Id]),
    [Monto] DECIMAL(10,2) NOT NULL,
    [FechaPago] DATETIME NOT NULL DEFAULT GETDATE(),
    [MetodoPago] NVARCHAR(100) NOT NULL
);

CREATE TABLE [Planes] (
    [Id] INT NOT NULL PRIMARY KEY IDENTITY(1,1),
    [Nombre] NVARCHAR(100) NOT NULL,
    [Precio] DECIMAL(10,2) NOT NULL,
    [DuracionMeses] INT NOT NULL
);
CREATE TABLE [EmpresaPlanes] (
    [Id] INT NOT NULL PRIMARY KEY IDENTITY(1,1),
    [Empresa] INT NOT NULL REFERENCES [Empresas]([Id]),
    [Plan] INT NOT NULL REFERENCES [Planes]([Id]),
    [FechaInicio] DATE NOT NULL,
    [FechaFin] DATE NOT NULL
);
CREATE TABLE [Reportes] (
    [Id] INT NOT NULL PRIMARY KEY IDENTITY(1,1),
    [Usuario] INT NOT NULL REFERENCES [Usuarios]([Id]),
    [TipoReporte] NVARCHAR(100) NOT NULL,
    [FechaGeneracion] DATETIME NOT NULL DEFAULT GETDATE(),
    [Descripcion] NVARCHAR(300)
);
GO
-- =========================================
-- ROLES
-- =========================================
INSERT INTO Roles (Nombre, Descripcion)
VALUES 
('Administrador', 'Control total del sistema'),
('Empresa', 'Gestiona vacantes'),
('Candidato', 'Busca empleo');

-- =========================================
-- EMPRESAS
-- =========================================
INSERT INTO Empresas 
(Nombre, Nit, Direccion, Telefono, Correo, Ciudad)
VALUES
('Tech Solutions', '900123456', 'Calle 10 #20-30', '3001234567', 'info@techsolutions.com', 'Medellin'),

('Innova SAS', '901987654', 'Carrera 45 #12-90', '3019876543', 'contacto@innovasas.com', 'Bogota');

-- =========================================
-- CANDIDATOS
-- =========================================
INSERT INTO Candidatos
(Documento, Nombre, Apellido, Telefono, Correo, Direccion, FechaNacimiento, Ciudad)
VALUES
('1001234567', 'Juan', 'Perez', '3101112233', 'juan@gmail.com', 'Calle 50 #20-10', '1998-05-10', 'Medellin'),

('1007654321', 'Maria', 'Gomez', '3114445566', 'maria@gmail.com', 'Carrera 80 #40-20', '1995-08-22', 'Bogota');

-- =========================================
-- USUARIOS
-- =========================================
INSERT INTO Usuarios
(Usuario, Clave, Rol)
VALUES
('admin', '123456', 1),

('empresa1', '123456', 2),

('candidato1', '123456', 3);

-- =========================================
-- CATEGORIAS
-- =========================================
INSERT INTO Categorias
(Nombre, Descripcion)
VALUES
('Desarrollo', 'Vacantes de programacion'),

('Diseño', 'Vacantes de diseño grafico');

-- =========================================
-- VACANTES
-- =========================================
INSERT INTO Vacantes
(Empresa, Categoria, Titulo, Descripcion, Salario, Ciudad)
VALUES
(1, 1, 'Desarrollador Backend', 'Experiencia en .NET', 4500000, 'Medellin'),

(2, 2, 'Diseñador UX/UI', 'Manejo de Figma', 3500000, 'Bogota');

-- =========================================
-- HOJAS DE VIDA
-- =========================================
INSERT INTO HojasdeVida
(Candidato, Perfil, Experiencia, Estudios)
VALUES
(1, 'Backend Developer', '3 años en .NET', 'Ingeniero de Sistemas'),

(2, 'Diseñadora UX', '2 años en diseño', 'Diseñadora Grafica');

-- =========================================
-- POSTULACIONES
-- =========================================
INSERT INTO Postulaciones
(Vacante, Candidato)
VALUES
(1, 1),

(2, 2);

-- =========================================
-- ENTREVISTAS
-- =========================================
INSERT INTO Entrevistas
(Postulacion, Fecha, Lugar, Resultado)
VALUES
(1, '2026-06-10 10:00:00', 'Oficina Medellin', 'Pendiente'),

(2, '2026-06-11 14:00:00', 'Virtual', 'Aprobado');

-- =========================================
-- CONTRATOS
-- =========================================
INSERT INTO Contratos
(Candidato, Empresa, FechaInicio, FechaFin, Salario, TipoContrato)
VALUES
(1, 1, '2026-07-01', '2027-07-01', 4500000, 'Termino fijo'),

(2, 2, '2026-07-15', NULL, 3500000, 'Indefinido');

-- =========================================
-- EXPERIENCIAS
-- =========================================
INSERT INTO Experiencias
(Candidato, Empresa, Cargo, FechaInicio, FechaFin)
VALUES
(1, 'SoftDev', 'Programador', '2022-01-01', '2024-01-01'),

(2, 'Creative Studio', 'Diseñadora', '2021-03-01', '2023-12-01');

-- =========================================
-- ESTUDIOS
-- =========================================
INSERT INTO Estudios
(Candidato, Institucion, Titulo, FechaGraduacion)
VALUES
(1, 'Universidad Nacional', 'Ingenieria de Sistemas', '2021-12-01'),

(2, 'Universidad de Antioquia', 'Diseño Grafico', '2020-11-15');

-- =========================================
-- HABILIDADES
-- =========================================
INSERT INTO Habilidades
(Nombre, Descripcion)
VALUES
('C#', 'Programacion backend'),

('Figma', 'Diseño UX/UI');

-- =========================================
-- CANDIDATO HABILIDADES
-- =========================================
INSERT INTO CandidatoHabilidades
(Candidato, Habilidad, Nivel)
VALUES
(1, 1, 'Avanzado'),

(2, 2, 'Intermedio');

-- =========================================
-- NOTIFICACIONES
-- =========================================
INSERT INTO Notificaciones
(Candidato, Mensaje)
VALUES
(1, 'Tu postulacion fue recibida'),

(2, 'Nueva vacante disponible');

-- =========================================
-- AUDITORIAS
-- =========================================
INSERT INTO Auditorias
(Usuario, Descripcion)
VALUES
(1, 'Inicio de sesion'),

(2, 'Publico una vacante');

-- =========================================
-- IDIOMAS
-- =========================================
INSERT INTO Idiomas
(Nombre, Nivel)
VALUES
('Ingles', 'Avanzado'),

('Frances', 'Basico');

-- =========================================
-- CANDIDATO IDIOMAS
-- =========================================
INSERT INTO CandidatoIdiomas
(Candidato, Idioma)
VALUES
(1, 1),

(2, 2);

-- =========================================
-- CERTIFICACIONES
-- =========================================
INSERT INTO Certificaciones
(Candidato, Nombre, Institucion, FechaCertificacion)
VALUES
(1, 'Azure Fundamentals', 'Microsoft', '2025-06-01'),

(2, 'UX Design', 'Google', '2024-09-01');

-- =========================================
-- REFERENCIAS LABORALES
-- =========================================
INSERT INTO ReferenciasLaborales
(Candidato, NombreReferencia, Empresa, Telefono)
VALUES
(1, 'Carlos Ramirez', 'SoftDev', '3009988776'),

(2, 'Ana Torres', 'Creative Studio', '3011122334');

-- =========================================
-- FAVORITOS
-- =========================================
INSERT INTO Favoritos
(Candidato, Vacante)
VALUES
(1, 2),

(2, 1);

-- =========================================
-- MENSAJES
-- =========================================
INSERT INTO Mensajes
(Empresa, Candidato, Mensaje)
VALUES
(1, 1, 'Queremos agendar entrevista'),

(2, 2, 'Tu perfil nos interesa');

-- =========================================
-- PAGOS
-- =========================================
INSERT INTO Pagos
(Empresa, Monto, MetodoPago)
VALUES
(1, 1200000, 'Tarjeta'),

(2, 900000, 'Transferencia');

-- =========================================
-- PLANES
-- =========================================
INSERT INTO Planes
(Nombre, Precio, DuracionMeses)
VALUES
('Basico', 500000, 1),

('Premium', 1200000, 6);

-- =========================================
-- EMPRESA PLANES
-- =========================================
INSERT INTO EmpresaPlanes
(Empresa, [Plan], FechaInicio, FechaFin)
VALUES
(1, 1, '2026-01-01', '2026-02-01'),

(2, 2, '2026-01-01', '2026-07-01');

-- =========================================
-- REPORTES
-- =========================================
INSERT INTO Reportes
(Usuario, TipoReporte, Descripcion)
VALUES
(1, 'Vacantes', 'Reporte general de vacantes'),

(2, 'Pagos', 'Reporte mensual de pagos');