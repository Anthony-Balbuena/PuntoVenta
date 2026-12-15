IF OBJECT_ID(N'[__EFMigrationsHistory]') IS NULL
BEGIN
    CREATE TABLE [__EFMigrationsHistory] (
        [MigrationId] nvarchar(150) NOT NULL,
        [ProductVersion] nvarchar(32) NOT NULL,
        CONSTRAINT [PK___EFMigrationsHistory] PRIMARY KEY ([MigrationId])
    );
END;
GO

BEGIN TRANSACTION;
IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261215004520_InitialCreate'
)
BEGIN
    CREATE SEQUENCE [dbo].[FacturaNumeroSeq] START WITH 1 INCREMENT BY 1 NO CYCLE;
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261215004520_InitialCreate'
)
BEGIN
    CREATE TABLE [Categoria] (
        [Id] int NOT NULL IDENTITY,
        [Nombre] nvarchar(100) NOT NULL,
        [Descripcion] nvarchar(250) NULL,
        CONSTRAINT [PK_Categoria] PRIMARY KEY ([Id])
    );
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261215004520_InitialCreate'
)
BEGIN
    CREATE TABLE [Cliente] (
        [Id] int NOT NULL IDENTITY,
        [Nombre] nvarchar(150) NOT NULL,
        [CedulaORnc] nvarchar(20) NULL,
        [Telefono] nvarchar(20) NULL,
        [Correo] nvarchar(254) NULL,
        CONSTRAINT [PK_Cliente] PRIMARY KEY ([Id])
    );
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261215004520_InitialCreate'
)
BEGIN
    CREATE TABLE [Producto] (
        [Id] int NOT NULL IDENTITY,
        [Nombre] nvarchar(150) NOT NULL,
        [Precio] decimal(18,2) NOT NULL,
        [Stock] int NOT NULL,
        [CategoriaId] int NOT NULL,
        [RowVersion] rowversion NOT NULL,
        CONSTRAINT [PK_Producto] PRIMARY KEY ([Id]),
        CONSTRAINT [CK_Producto_Precio_NoNegativo] CHECK ([Precio] >= 0),
        CONSTRAINT [CK_Producto_Stock_NoNegativo] CHECK ([Stock] >= 0),
        CONSTRAINT [FK_Producto_Categoria_CategoriaId] FOREIGN KEY ([CategoriaId]) REFERENCES [Categoria] ([Id]) ON DELETE NO ACTION
    );
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261215004520_InitialCreate'
)
BEGIN
    CREATE TABLE [Venta] (
        [Id] int NOT NULL IDENTITY,
        [Fecha] datetime2 NOT NULL,
        [ClienteId] int NOT NULL,
        [Total] decimal(18,2) NOT NULL,
        CONSTRAINT [PK_Venta] PRIMARY KEY ([Id]),
        CONSTRAINT [CK_Venta_Total_NoNegativo] CHECK ([Total] >= 0),
        CONSTRAINT [FK_Venta_Cliente_ClienteId] FOREIGN KEY ([ClienteId]) REFERENCES [Cliente] ([Id]) ON DELETE NO ACTION
    );
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261215004520_InitialCreate'
)
BEGIN
    CREATE TABLE [DetalleVenta] (
        [Id] int NOT NULL IDENTITY,
        [VentaId] int NOT NULL,
        [ProductoId] int NOT NULL,
        [Cantidad] int NOT NULL,
        [PrecioUnitario] decimal(18,2) NOT NULL,
        [Subtotal] decimal(18,2) NOT NULL,
        CONSTRAINT [PK_DetalleVenta] PRIMARY KEY ([Id]),
        CONSTRAINT [CK_DetalleVenta_Cantidad_Positive] CHECK ([Cantidad] > 0),
        CONSTRAINT [CK_DetalleVenta_PrecioUnitario_NoNegativo] CHECK ([PrecioUnitario] >= 0),
        CONSTRAINT [CK_DetalleVenta_Subtotal_NoNegativo] CHECK ([Subtotal] >= 0),
        CONSTRAINT [FK_DetalleVenta_Producto_ProductoId] FOREIGN KEY ([ProductoId]) REFERENCES [Producto] ([Id]) ON DELETE NO ACTION,
        CONSTRAINT [FK_DetalleVenta_Venta_VentaId] FOREIGN KEY ([VentaId]) REFERENCES [Venta] ([Id]) ON DELETE NO ACTION
    );
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261215004520_InitialCreate'
)
BEGIN
    CREATE TABLE [Factura] (
        [Id] int NOT NULL IDENTITY,
        [Numero] nvarchar(20) NOT NULL,
        [Fecha] datetime2 NOT NULL,
        [VentaId] int NOT NULL,
        [Total] decimal(18,2) NOT NULL,
        CONSTRAINT [PK_Factura] PRIMARY KEY ([Id]),
        CONSTRAINT [CK_Factura_Total_NoNegativo] CHECK ([Total] >= 0),
        CONSTRAINT [FK_Factura_Venta_VentaId] FOREIGN KEY ([VentaId]) REFERENCES [Venta] ([Id]) ON DELETE NO ACTION
    );
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261215004520_InitialCreate'
)
BEGIN
    IF EXISTS (SELECT * FROM [sys].[identity_columns] WHERE [name] IN (N'Id', N'Descripcion', N'Nombre') AND [object_id] = OBJECT_ID(N'[Categoria]'))
        SET IDENTITY_INSERT [Categoria] ON;
    EXEC(N'INSERT INTO [Categoria] ([Id], [Descripcion], [Nombre])
    VALUES (1, N''Cables de demostración'', N''Cables''),
    (2, N''Accesorios de demostración'', N''Accesorios'')');
    IF EXISTS (SELECT * FROM [sys].[identity_columns] WHERE [name] IN (N'Id', N'Descripcion', N'Nombre') AND [object_id] = OBJECT_ID(N'[Categoria]'))
        SET IDENTITY_INSERT [Categoria] OFF;
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261215004520_InitialCreate'
)
BEGIN
    IF EXISTS (SELECT * FROM [sys].[identity_columns] WHERE [name] IN (N'Id', N'CedulaORnc', N'Correo', N'Nombre', N'Telefono') AND [object_id] = OBJECT_ID(N'[Cliente]'))
        SET IDENTITY_INSERT [Cliente] ON;
    EXEC(N'INSERT INTO [Cliente] ([Id], [CedulaORnc], [Correo], [Nombre], [Telefono])
    VALUES (1, NULL, NULL, N''Cliente de prueba'', NULL)');
    IF EXISTS (SELECT * FROM [sys].[identity_columns] WHERE [name] IN (N'Id', N'CedulaORnc', N'Correo', N'Nombre', N'Telefono') AND [object_id] = OBJECT_ID(N'[Cliente]'))
        SET IDENTITY_INSERT [Cliente] OFF;
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261215004520_InitialCreate'
)
BEGIN
    IF EXISTS (SELECT * FROM [sys].[identity_columns] WHERE [name] IN (N'Id', N'CategoriaId', N'Nombre', N'Precio', N'Stock') AND [object_id] = OBJECT_ID(N'[Producto]'))
        SET IDENTITY_INSERT [Producto] ON;
    EXEC(N'INSERT INTO [Producto] ([Id], [CategoriaId], [Nombre], [Precio], [Stock])
    VALUES (1, 1, N''Cable USB-C de prueba'', 450.0, 20),
    (2, 2, N''Funda de prueba'', 350.0, 15)');
    IF EXISTS (SELECT * FROM [sys].[identity_columns] WHERE [name] IN (N'Id', N'CategoriaId', N'Nombre', N'Precio', N'Stock') AND [object_id] = OBJECT_ID(N'[Producto]'))
        SET IDENTITY_INSERT [Producto] OFF;
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261215004520_InitialCreate'
)
BEGIN
    CREATE INDEX [IX_DetalleVenta_ProductoId] ON [DetalleVenta] ([ProductoId]);
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261215004520_InitialCreate'
)
BEGIN
    CREATE UNIQUE INDEX [IX_DetalleVenta_VentaId_ProductoId] ON [DetalleVenta] ([VentaId], [ProductoId]);
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261215004520_InitialCreate'
)
BEGIN
    CREATE UNIQUE INDEX [IX_Factura_Numero] ON [Factura] ([Numero]);
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261215004520_InitialCreate'
)
BEGIN
    CREATE UNIQUE INDEX [IX_Factura_VentaId] ON [Factura] ([VentaId]);
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261215004520_InitialCreate'
)
BEGIN
    CREATE INDEX [IX_Producto_CategoriaId] ON [Producto] ([CategoriaId]);
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261215004520_InitialCreate'
)
BEGIN
    CREATE INDEX [IX_Venta_ClienteId] ON [Venta] ([ClienteId]);
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261215004520_InitialCreate'
)
BEGIN
    INSERT INTO [__EFMigrationsHistory] ([MigrationId], [ProductVersion])
    VALUES (N'20261215004520_InitialCreate', N'10.0.14');
END;

COMMIT;
GO
