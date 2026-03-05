/*
==============================================================================
ARQUITECTURA DE BASE DE DATOS - UTM MARKET
Autor: Senior Database Architect
Fecha: 2025-02-26
Descripción: Creación de estructura DDL para Producto, Venta y DetalleVenta.
Motor: Microsoft SQL Server 2022 Express
==============================================================================
*/

USE [develop-utm-cbjd];
GO

SET NOCOUNT ON;
SET XACT_ABORT ON;
GO

-- 1. Tabla: Producto
-- Almacena el catálogo de artículos disponibles en la tienda.
IF NOT EXISTS (SELECT * FROM sys.tables WHERE name = 'Producto' AND schema_id = SCHEMA_ID('dbo'))
BEGIN
    CREATE TABLE dbo.Producto (
        ProductoID INT IDENTITY(1,1) NOT NULL,
        Nombre NVARCHAR(100) NOT NULL,
        SKU VARCHAR(20) NOT NULL,
        Marca NVARCHAR(50) NULL,
        Precio DECIMAL(19,4) NOT NULL,
        Stock INT NOT NULL,
        
        -- Restricciones de Integridad
        CONSTRAINT PK_Producto PRIMARY KEY CLUSTERED (ProductoID),
        CONSTRAINT UQ_Producto_SKU UNIQUE (SKU),
        CONSTRAINT CHK_Producto_Precio CHECK (Precio >= 0),
        CONSTRAINT CHK_Producto_Stock CHECK (Stock >= 0)
    );
    PRINT 'Tabla [Producto] creada exitosamente.';
END
ELSE
BEGIN
    PRINT 'La tabla [Producto] ya existe.';
END
GO

-- 2. Tabla: Venta
-- Registra el encabezado de las transacciones comerciales.
IF NOT EXISTS (SELECT * FROM sys.tables WHERE name = 'Venta' AND schema_id = SCHEMA_ID('dbo'))
BEGIN
    CREATE TABLE dbo.Venta (
        VentaID INT IDENTITY(1,1) NOT NULL,
        Folio VARCHAR(20) NOT NULL,
        FechaVenta DATETIME NOT NULL DEFAULT GETDATE(),
        TotalArticulos INT NOT NULL,
        TotalVenta DECIMAL(19,4) NOT NULL,
        Estatus TINYINT NOT NULL, -- 1: Pendiente, 2: Completada, 3: Cancelada
        
        -- Restricciones de Integridad
        CONSTRAINT PK_Venta PRIMARY KEY CLUSTERED (VentaID),
        CONSTRAINT UQ_Venta_Folio UNIQUE (Folio),
        CONSTRAINT CHK_Venta_Estatus CHECK (Estatus IN (1, 2, 3)),
        CONSTRAINT CHK_Venta_TotalArticulos CHECK (TotalArticulos >= 0),
        CONSTRAINT CHK_Venta_TotalVenta CHECK (TotalVenta >= 0)
    );
    PRINT 'Tabla [Venta] creada exitosamente.';
END
ELSE
BEGIN
    PRINT 'La tabla [Venta] ya existe.';
END
GO

-- 3. Tabla: DetalleVenta
-- Relaciona productos específicos con una venta, permitiendo una relación 1:N.
IF NOT EXISTS (SELECT * FROM sys.tables WHERE name = 'DetalleVenta' AND schema_id = SCHEMA_ID('dbo'))
BEGIN
    CREATE TABLE dbo.DetalleVenta (
        DetalleID INT IDENTITY(1,1) NOT NULL,
        VentaID INT NOT NULL,
        ProductoID INT NOT NULL,
        PrecioUnitario DECIMAL(19,4) NOT NULL,
        Cantidad INT NOT NULL,
        TotalDetalle DECIMAL(19,4) NOT NULL,
        
        -- Restricciones de Integridad y Relaciones
        CONSTRAINT PK_DetalleVenta PRIMARY KEY CLUSTERED (DetalleID),
        CONSTRAINT FK_DetalleVenta_Venta FOREIGN KEY (VentaID) 
            REFERENCES dbo.Venta (VentaID),
        CONSTRAINT FK_DetalleVenta_Producto FOREIGN KEY (ProductoID) 
            REFERENCES dbo.Producto (ProductoID),
        CONSTRAINT CHK_DetalleVenta_PrecioUnitario CHECK (PrecioUnitario >= 0),
        CONSTRAINT CHK_DetalleVenta_Cantidad CHECK (Cantidad > 0),
        CONSTRAINT CHK_DetalleVenta_TotalDetalle CHECK (TotalDetalle >= 0)
    );
    PRINT 'Tabla [DetalleVenta] creada exitosamente.';
END
ELSE
BEGIN
    PRINT 'La tabla [DetalleVenta] ya existe.';
END
GO
