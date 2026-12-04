-- SQL Server schema generated from BookingHubContext and the EF Core SQL Server provider.
-- The commission default and range check are retained from the existing commission migration.
-- Run once against an empty database before DatosIniciales.sql.

SET ANSI_NULLS ON;
SET QUOTED_IDENTIFIER ON;
SET ANSI_PADDING ON;
SET ANSI_WARNINGS ON;
SET ARITHABORT ON;
SET CONCAT_NULL_YIELDS_NULL ON;
SET NUMERIC_ROUNDABORT OFF;
GO

CREATE TABLE [CatalogoItems] (
    [catalogoItemId] int NOT NULL IDENTITY,
    [nombre] nvarchar(100) NOT NULL,
    [descripcion] nvarchar(500) NULL,
    [esServicio] bit NOT NULL DEFAULT CAST(1 AS bit),
    [precio] money NOT NULL,
    [duracionMin] int NULL,
    [activo] bit NOT NULL DEFAULT CAST(1 AS bit),
    [fechaRegistro] datetime2(0) NOT NULL DEFAULT ((sysdatetime())),
    CONSTRAINT [PK__Catalogo__82EA9348DAA509E1] PRIMARY KEY ([catalogoItemId])
);
GO


CREATE TABLE [Clientes] (
    [clienteId] int NOT NULL IDENTITY,
    [nombre] nvarchar(100) NOT NULL,
    [telefono] varchar(20) NOT NULL,
    [email] nvarchar(255) NULL,
    [notas] nvarchar(500) NULL,
    [totalNoShows] int NOT NULL,
    [activo] bit NOT NULL DEFAULT CAST(1 AS bit),
    [fechaRegistro] datetime2(0) NOT NULL DEFAULT ((sysdatetime())),
    CONSTRAINT [PK__Clientes__C2FF245D2364C4BD] PRIMARY KEY ([clienteId])
);
GO


CREATE TABLE [EstadosCita] (
    [estadoCitaId] int NOT NULL IDENTITY,
    [descripcion] nvarchar(50) NOT NULL,
    [liberaHorario] bit NOT NULL,
    CONSTRAINT [PK__EstadosC__31DF88F7F313F23C] PRIMARY KEY ([estadoCitaId])
);
GO


CREATE TABLE [MetodosPago] (
    [metodoPagoId] int NOT NULL IDENTITY,
    [descripcion] nvarchar(50) NOT NULL,
    [activo] bit NOT NULL DEFAULT CAST(1 AS bit),
    CONSTRAINT [PK__MetodosP__FB2CE9535D64B37F] PRIMARY KEY ([metodoPagoId])
);
GO


CREATE TABLE [Roles] (
    [rolId] int NOT NULL IDENTITY,
    [descripcion] nvarchar(50) NOT NULL,
    CONSTRAINT [PK__Roles__54023634E1F692C9] PRIMARY KEY ([rolId])
);
GO


CREATE TABLE [TiposIndisponibilidad] (
    [tipoIndisponibilidadId] int NOT NULL IDENTITY,
    [descripcion] nvarchar(50) NOT NULL,
    CONSTRAINT [PK__TiposInd__BB957600C0D97137] PRIMARY KEY ([tipoIndisponibilidadId])
);
GO


CREATE TABLE [Usuarios] (
    [usuarioId] int NOT NULL IDENTITY,
    [nombre] nvarchar(100) NOT NULL,
    [email] nvarchar(255) NOT NULL,
    [passwordHash] varchar(255) NOT NULL,
    [telefono] varchar(20) NULL,
    [rolId] int NOT NULL,
    [activo] bit NOT NULL DEFAULT CAST(1 AS bit),
    [fotoPerfil] varbinary(max) NULL,
    [ultimoLogin] datetime2(0) NULL,
    [fechaRegistro] datetime2(0) NOT NULL DEFAULT ((sysdatetime())),
    CONSTRAINT [PK__Usuarios__A5B1AB8E3B3B8243] PRIMARY KEY ([usuarioId]),
    CONSTRAINT [FK__Usuarios__rolId__45F365D3] FOREIGN KEY ([rolId]) REFERENCES [Roles] ([rolId])
);
GO


CREATE TABLE [Barberos] (
    [barberoId] int NOT NULL IDENTITY,
    [usuarioId] int NOT NULL,
    [apodo] nvarchar(50) NULL,
    [cedula] varchar(13) NOT NULL,
    [colorHex] char(7) NOT NULL DEFAULT '#000000',
    [activo] bit NOT NULL DEFAULT CAST(1 AS bit),
    [comisionPorcentaje] decimal(5,2) NOT NULL CONSTRAINT [DF_Barberos_comisionPorcentaje] DEFAULT (50) CONSTRAINT [CK_Barberos_comisionPorcentaje] CHECK ([comisionPorcentaje] BETWEEN 0 AND 100),
    [fechaRegistro] datetime2(0) NOT NULL DEFAULT ((sysdatetime())),
    CONSTRAINT [PK__Barberos__A416D4C3C62749FB] PRIMARY KEY ([barberoId]),
    CONSTRAINT [FK__Barberos__usuari__4CA06362] FOREIGN KEY ([usuarioId]) REFERENCES [Usuarios] ([usuarioId])
);
GO


CREATE TABLE [Citas] (
    [citaId] int NOT NULL IDENTITY,
    [clienteId] int NOT NULL,
    [barberoId] int NOT NULL,
    [estadoCitaId] int NOT NULL,
    [total] money NOT NULL,
    [notas] nvarchar(500) NULL,
    [fechaInicio] datetime2(0) NOT NULL,
    [fechaFin] datetime2(0) NOT NULL,
    [fechaRegistro] datetime2(0) NOT NULL DEFAULT ((sysdatetime())),
    CONSTRAINT [PK__Citas__A9534E0CC61306E7] PRIMARY KEY ([citaId]),
    CONSTRAINT [FK__Citas__barberoId__6D0D32F4] FOREIGN KEY ([barberoId]) REFERENCES [Barberos] ([barberoId]),
    CONSTRAINT [FK__Citas__clienteId__6C190EBB] FOREIGN KEY ([clienteId]) REFERENCES [Clientes] ([clienteId]),
    CONSTRAINT [FK__Citas__estadoCit__6E01572D] FOREIGN KEY ([estadoCitaId]) REFERENCES [EstadosCita] ([estadoCitaId])
);
GO


CREATE TABLE [HorariosBarberos] (
    [horarioId] int NOT NULL IDENTITY,
    [barberoId] int NOT NULL,
    [diaSemana] tinyint NOT NULL,
    [horaInicio] time(0) NOT NULL,
    [horaFin] time(0) NOT NULL,
    [activo] bit NOT NULL DEFAULT CAST(1 AS bit),
    [fechaRegistro] datetime2(0) NOT NULL DEFAULT ((sysdatetime())),
    CONSTRAINT [PK__Horarios__BFF858F3181405BA] PRIMARY KEY ([horarioId]),
    CONSTRAINT [FK__HorariosB__barbe__5FB337D6] FOREIGN KEY ([barberoId]) REFERENCES [Barberos] ([barberoId])
);
GO


CREATE TABLE [IndisponibilidadBarberos] (
    [indisponibilidadId] int NOT NULL IDENTITY,
    [barberoId] int NULL,
    [tipoIndisponibilidadId] int NOT NULL,
    [descripcion] nvarchar(500) NULL,
    [fechaInicio] datetime2(0) NOT NULL,
    [fechaFin] datetime2(0) NOT NULL,
    [fechaRegistro] datetime2(0) NOT NULL DEFAULT ((sysdatetime())),
    CONSTRAINT [PK__Indispon__265EEA1F810BFDCC] PRIMARY KEY ([indisponibilidadId]),
    CONSTRAINT [FK__Indisponi__barbe__66603565] FOREIGN KEY ([barberoId]) REFERENCES [Barberos] ([barberoId]),
    CONSTRAINT [FK__Indisponi__tipoI__6754599E] FOREIGN KEY ([tipoIndisponibilidadId]) REFERENCES [TiposIndisponibilidad] ([tipoIndisponibilidadId])
);
GO


CREATE TABLE [CitaDetalles] (
    [citaDetalleId] int NOT NULL IDENTITY,
    [citaId] int NOT NULL,
    [catalogoItemId] int NOT NULL,
    [cantidad] int NOT NULL DEFAULT 1,
    [precioUnitario] money NOT NULL,
    [descuento] money NOT NULL,
    [fechaRegistro] datetime2(0) NOT NULL DEFAULT ((sysdatetime())),
    CONSTRAINT [PK__CitaDeta__4EB3D73E5D51069B] PRIMARY KEY ([citaDetalleId]),
    CONSTRAINT [FK__CitaDetal__catal__75A278F5] FOREIGN KEY ([catalogoItemId]) REFERENCES [CatalogoItems] ([catalogoItemId]),
    CONSTRAINT [FK__CitaDetal__citaI__74AE54BC] FOREIGN KEY ([citaId]) REFERENCES [Citas] ([citaId])
);
GO


CREATE TABLE [Pagos] (
    [pagoId] int NOT NULL IDENTITY,
    [citaId] int NOT NULL,
    [metodoPagoId] int NOT NULL,
    [monto] money NOT NULL,
    [propina] money NOT NULL,
    [referencia] nvarchar(100) NULL,
    [fechaPago] datetime2(0) NOT NULL DEFAULT ((sysdatetime())),
    CONSTRAINT [PK__Pagos__5736FC0C87330DF0] PRIMARY KEY ([pagoId]),
    CONSTRAINT [FK__Pagos__citaId__7E37BEF6] FOREIGN KEY ([citaId]) REFERENCES [Citas] ([citaId]),
    CONSTRAINT [FK__Pagos__metodoPag__7F2BE32F] FOREIGN KEY ([metodoPagoId]) REFERENCES [MetodosPago] ([metodoPagoId])
);
GO


CREATE UNIQUE INDEX [UQ__Barberos__415B7BE5270817B2] ON [Barberos] ([cedula]);
GO


CREATE UNIQUE INDEX [UQ__Barberos__A5B1AB8F0F5A7797] ON [Barberos] ([usuarioId]);
GO


CREATE INDEX [IX_CitaDetalles_catalogoItemId] ON [CitaDetalles] ([catalogoItemId]);
GO


CREATE INDEX [IX_CitaDetalles_Cita] ON [CitaDetalles] ([citaId]);
GO


CREATE INDEX [IX_Citas_Barbero_Fecha] ON [Citas] ([barberoId], [fechaInicio], [fechaFin]);
GO


CREATE INDEX [IX_Citas_Cliente] ON [Citas] ([clienteId]);
GO


CREATE INDEX [IX_Citas_estadoCitaId] ON [Citas] ([estadoCitaId]);
GO


CREATE UNIQUE INDEX [IX_Clientes_Email] ON [Clientes] ([email]) WHERE ([email] IS NOT NULL);
GO


CREATE UNIQUE INDEX [UQ__EstadosC__298336B68A370D1C] ON [EstadosCita] ([descripcion]);
GO


CREATE INDEX [IX_Horarios_Barbero_Dia] ON [HorariosBarberos] ([barberoId], [diaSemana]);
GO


CREATE INDEX [IX_Indisponibilidad_Barbero_Fecha] ON [IndisponibilidadBarberos] ([barberoId], [fechaInicio], [fechaFin]);
GO


CREATE INDEX [IX_IndisponibilidadBarberos_tipoIndisponibilidadId] ON [IndisponibilidadBarberos] ([tipoIndisponibilidadId]);
GO


CREATE UNIQUE INDEX [UQ__MetodosP__298336B6600A352C] ON [MetodosPago] ([descripcion]);
GO


CREATE INDEX [IX_Pagos_Cita] ON [Pagos] ([citaId]);
GO


CREATE INDEX [IX_Pagos_metodoPagoId] ON [Pagos] ([metodoPagoId]);
GO


CREATE UNIQUE INDEX [UQ__Roles__298336B627D0CAB2] ON [Roles] ([descripcion]);
GO


CREATE UNIQUE INDEX [UQ__TiposInd__298336B6C45F609E] ON [TiposIndisponibilidad] ([descripcion]);
GO


CREATE INDEX [IX_Usuarios_rolId] ON [Usuarios] ([rolId]);
GO


CREATE UNIQUE INDEX [UQ__Usuarios__AB6E6164B5D1948C] ON [Usuarios] ([email]);
GO
