/*
   SQL Server 2022 Express - DDL Script
   Database: developer_utm_DAVL
   Architect: Database Architect Senior
   Description: Creates the core structure for UTM Market (Products, Sales, and Details).
*/

SET NOCOUNT ON;
SET XACT_ABORT ON;

USE developer_utm_DAVL;
GO

-- 1. Tabla: Producto
-- Almacena la información del catálogo de productos disponibles.
IF NOT EXISTS (SELECT * FROM sys.objects WHERE object_id = OBJECT_ID(N'[dbo].[Producto]') AND type in (N'U'))
BEGIN
    CREATE TABLE [dbo].[Producto] (
        [ProductoID] INT IDENTITY(1,1) NOT NULL,
        [Nombre]     NVARCHAR(100)      NOT NULL,
        [SKU]        VARCHAR(20)        NOT NULL,
        [Marca]      NVARCHAR(50)       NULL,
        [Precio]     DECIMAL(19,4)      NOT NULL,
        [Stock]      INT                NOT NULL,
        
        CONSTRAINT [PK_Producto] PRIMARY KEY CLUSTERED ([ProductoID] ASC),
        CONSTRAINT [UQ_Producto_SKU] UNIQUE ([SKU]),
        CONSTRAINT [CK_Producto_Precio] CHECK ([Precio] >= 0),
        CONSTRAINT [CK_Producto_Stock]  CHECK ([Stock] >= 0)
    );
    PRINT 'Tabla [Producto] creada exitosamente.';
END
GO

-- 2. Tabla: Venta
-- Registro de cabecera para las transacciones de venta.
IF NOT EXISTS (SELECT * FROM sys.objects WHERE object_id = OBJECT_ID(N'[dbo].[Venta]') AND type in (N'U'))
BEGIN
    CREATE TABLE [dbo].[Venta] (
        [VentaID]        INT IDENTITY(1,1) NOT NULL,
        [Folio]          VARCHAR(20)       NOT NULL,
        [FechaVenta]     DATETIME          NOT NULL DEFAULT GETDATE(),
        [TotalArticulos] INT               NOT NULL,
        [TotalVenta]     DECIMAL(19,4)     NOT NULL,
        [Estatus]        TINYINT           NOT NULL, -- 1: Pendiente, 2: Completada, 3: Cancelada

        CONSTRAINT [PK_Venta] PRIMARY KEY CLUSTERED ([VentaID] ASC),
        CONSTRAINT [UQ_Venta_Folio] UNIQUE ([Folio]),
        CONSTRAINT [CK_Venta_Estatus] CHECK ([Estatus] IN (1, 2, 3)),
        CONSTRAINT [CK_Venta_TotalVenta] CHECK ([TotalVenta] >= 0),
        CONSTRAINT [CK_Venta_TotalArticulos] CHECK ([TotalArticulos] >= 0)
    );
    PRINT 'Tabla [Venta] creada exitosamente.';
END
GO

-- 3. Tabla: DetalleVenta
-- Relación entre ventas y productos, detallando cantidades y precios en el momento de la venta.
IF NOT EXISTS (SELECT * FROM sys.objects WHERE object_id = OBJECT_ID(N'[dbo].[DetalleVenta]') AND type in (N'U'))
BEGIN
    CREATE TABLE [dbo].[DetalleVenta] (
        [DetalleID]      INT IDENTITY(1,1) NOT NULL,
        [VentaID]        INT               NOT NULL,
        [ProductoID]     INT               NOT NULL,
        [PrecioUnitario] DECIMAL(19,4)     NOT NULL,
        [Cantidad]       INT               NOT NULL,
        [TotalDetalle]   DECIMAL(19,4)     NOT NULL,

        CONSTRAINT [PK_DetalleVenta] PRIMARY KEY CLUSTERED ([DetalleID] ASC),
        CONSTRAINT [FK_DetalleVenta_Venta] FOREIGN KEY ([VentaID]) REFERENCES [dbo].[Venta] ([VentaID]),
        CONSTRAINT [FK_DetalleVenta_Producto] FOREIGN KEY ([ProductoID]) REFERENCES [dbo].[Producto] ([ProductoID]),
        CONSTRAINT [CK_DetalleVenta_PrecioUnitario] CHECK ([PrecioUnitario] >= 0),
        CONSTRAINT [CK_DetalleVenta_Cantidad] CHECK ([Cantidad] > 0),
        CONSTRAINT [CK_DetalleVenta_TotalDetalle] CHECK ([TotalDetalle] >= 0)
    );
    PRINT 'Tabla [DetalleVenta] creada exitosamente.';
END
GO
