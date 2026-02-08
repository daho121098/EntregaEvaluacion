CREATE DATABASE ProyectoTickets;
Use ProyectoTickets;

CREATE TABLE Rol (
    Id INT IDENTITY PRIMARY KEY,
    Descripcion NVARCHAR(50) NOT NULL UNIQUE
);

INSERT INTO Rol (Descripcion)
VALUES ('user');
INSERT INTO Rol (Descripcion)
VALUES ('agent');
INSERT INTO Rol (Descripcion)
VALUES ('admin');

CREATE TABLE TipoTicket (
    Id INT IDENTITY PRIMARY KEY,
    Descripcion NVARCHAR(50) NOT NULL UNIQUE
);

INSERT INTO TipoTicket (Descripcion)
VALUES ('incidente');

INSERT INTO TipoTicket (Descripcion)
VALUES ('solicitud');

CREATE TABLE Prioridad (
    Id INT IDENTITY PRIMARY KEY,
    Descripcion NVARCHAR(50) NOT NULL UNIQUE,
    Nivel INT NOT NULL
);

INSERT INTO Prioridad (Descripcion, Nivel)
VALUES ('baja', 1);
INSERT INTO Prioridad (Descripcion, Nivel)
VALUES ('media', 2);
INSERT INTO Prioridad (Descripcion, Nivel)
VALUES ('alta', 3);
INSERT INTO Prioridad (Descripcion, Nivel)
VALUES ('critica', 4);


CREATE TABLE EstadoTicket (
    Id INT IDENTITY PRIMARY KEY,
    Descripcion NVARCHAR(50) NOT NULL UNIQUE
);

INSERT INTO EstadoTicket (Descripcion)
VALUES ('abierto');
INSERT INTO EstadoTicket (Descripcion)
VALUES ('en_progreso');
INSERT INTO EstadoTicket (Descripcion)
VALUES ('resuelto');
INSERT INTO EstadoTicket (Descripcion)
VALUES ('cerrado');


CREATE TABLE Aplicacion (
    Id INT IDENTITY PRIMARY KEY,
    Nombre NVARCHAR(100) NOT NULL UNIQUE
);

INSERT INTO Aplicacion (Nombre)
VALUES ('ERP');
INSERT INTO Aplicacion (Nombre)
VALUES ('CRM');

CREATE TABLE Usuario (
    Id INT IDENTITY PRIMARY KEY,
    Nombre NVARCHAR(100) NOT NULL,
    Email NVARCHAR(150) NOT NULL UNIQUE,
    RolId INT NOT NULL,
    Contrasennia NVARCHAR(25) NOT NULL,
    CreadoEn DATETIME2 NOT NULL DEFAULT SYSDATETIME(),

    CONSTRAINT FK_Users_Roles
        FOREIGN KEY (RolId) REFERENCES Rol(Id)
);


CREATE TABLE Ticket (
    Id INT IDENTITY PRIMARY KEY,
    Titulo NVARCHAR(200) NOT NULL,
    Descripcion NVARCHAR(MAX) NOT NULL,
    TipoId INT NOT NULL,
    AplicacionId INT NOT NULL,
    PrioridadId INT NOT NULL,
    EstadoId INT NOT NULL,
    CreadoEn DATETIME2 NOT NULL DEFAULT SYSDATETIME(),
    ActualizadoEn DATETIME2 NULL,
    CreadoPor INT NOT NULL,
    AsignadoA INT NULL,

    CONSTRAINT FK_Ticket_Tipo
        FOREIGN KEY (TipoId) REFERENCES TipoTicket(Id),

    CONSTRAINT FK_Ticket_Aplicacion
        FOREIGN KEY (AplicacionId) REFERENCES Aplicacion(Id),

    CONSTRAINT FK_Ticket_Prioridad
        FOREIGN KEY (PrioridadId) REFERENCES Prioridad(Id),

    CONSTRAINT FK_Ticket_Estado
        FOREIGN KEY (EstadoId) REFERENCES EstadoTicket(Id),

    CONSTRAINT FK_Ticket_CreadoPor
        FOREIGN KEY (CreadoPor) REFERENCES Usuario(Id),

    CONSTRAINT FK_Ticket_AsignadoA
        FOREIGN KEY (AsignadoA) REFERENCES Usuario(Id)
);


CREATE TABLE Comentario (
    Id INT IDENTITY PRIMARY KEY,
    TicketId INT NOT NULL,
    UsuarioId INT NOT NULL,
    Descripcion NVARCHAR(MAX) NOT NULL,
    CreadoEn DATETIME2 NOT NULL DEFAULT SYSDATETIME(),

    CONSTRAINT FK_Comentario_Ticket
        FOREIGN KEY (TicketId)
        REFERENCES Ticket(Id)
        ON DELETE CASCADE,

    CONSTRAINT FK_Comentario_Usuario
        FOREIGN KEY (UsuarioId)
        REFERENCES Usuario(Id)
);

CREATE INDEX IX_Ticket_EstadoId ON Ticket(EstadoId);
CREATE INDEX IX_Ticket_AplicacionId ON Ticket(AplicacionId);
CREATE INDEX IX_Ticket_PrioridadId ON Ticket(PrioridadId);
CREATE INDEX IX_Ticket_CreadoEn ON Ticket(CreadoEn);
CREATE INDEX IX_Comentario_TicketId ON Comentario(TicketId);


INSERT INTO Usuario (Nombre, Email, Contrasennia, RolId)
VALUES ('Juan Pérez', 'juan@sindominio.com', '12345', 1);
INSERT INTO Usuario (Nombre, Email, Contrasennia, RolId)
VALUES ('Ana López', 'ana@sindominio.com', '12345', 2);
INSERT INTO Usuario (Nombre, Email, Contrasennia, RolId)
VALUES ('Administrador', 'admin@sindominio.com', '12345', 3);