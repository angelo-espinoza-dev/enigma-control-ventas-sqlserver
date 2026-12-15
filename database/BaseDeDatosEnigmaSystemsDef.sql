CREATE DATABASE EFSRT_v2
go
USE [EFSRT_v2]

GO
/****** Object:  Table [dbo].[CATEGORIA]    Script Date: 24/06/2023 03:04:56 ******/
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO
CREATE TABLE [dbo].[CATEGORIA](
	[IdCategoria] [int] IDENTITY(1,1) NOT NULL,
	[Descripcion] [varchar](100) NULL,
	[Estado] [varchar](50) NULL,
	[FechaRegistro] [datetime] NULL,
PRIMARY KEY CLUSTERED 
(
	[IdCategoria] ASC
)WITH (PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, IGNORE_DUP_KEY = OFF, ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON, OPTIMIZE_FOR_SEQUENTIAL_KEY = OFF) ON [PRIMARY]
) ON [PRIMARY]
GO
/****** Object:  Table [dbo].[CLIENTE]    Script Date: 24/06/2023 03:04:56 ******/
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO
CREATE TABLE [dbo].[CLIENTE](
	[IdCliente] [int] IDENTITY(1,1) NOT NULL,
	[TipoDocumento] [varchar](50) NULL,
	[NumeroDocumento] [varchar](50) NULL,
	[Nombre] [varchar](50) NULL,
	[Apellido] [varchar](50) NULL,
	[Direccion] [varchar](50) NULL,
	[Telefono] [varchar](40) NULL,
	[FechaRegistro] [datetime] NULL,
PRIMARY KEY CLUSTERED 
(
	[IdCliente] ASC
)WITH (PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, IGNORE_DUP_KEY = OFF, ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON, OPTIMIZE_FOR_SEQUENTIAL_KEY = OFF) ON [PRIMARY]
) ON [PRIMARY]
GO
/****** Object:  Table [dbo].[DETALLEVENTA]    Script Date: 24/06/2023 03:04:56 ******/
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO
CREATE TABLE [dbo].[DETALLEVENTA](
	[IdDetalleVenta] [int] IDENTITY(1,1) NOT NULL,
	[IdVenta] [int] NOT NULL,
	[IdProducto] [int] NOT NULL,
	[Precio] [decimal](18, 2) NULL,
	[Cantidad] [int] NOT NULL,
	[Total] [decimal](18, 2) NOT NULL,
	[FechaRegistro] [datetime] NULL,
 CONSTRAINT [PK__DETALLEV__BC1240BD899DD266] PRIMARY KEY CLUSTERED 
(
	[IdDetalleVenta] ASC
)WITH (PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, IGNORE_DUP_KEY = OFF, ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON, OPTIMIZE_FOR_SEQUENTIAL_KEY = OFF) ON [PRIMARY]
) ON [PRIMARY]
GO
/****** Object:  Table [dbo].[PRODUCTO]    Script Date: 24/06/2023 03:04:56 ******/
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO
CREATE TABLE [dbo].[PRODUCTO](
	[IdProducto] [int] IDENTITY(1,1) NOT NULL,
	[Codigo] [varchar](100) NULL,
	[ValorCodigo] [int] NULL,
	[Nombre] [varchar](100) NULL,
	[Descripcion] [varchar](100) NULL,
	[IdCategoria] [int] NULL,
	[Estado] [varchar](100) NULL,
	[FechaRegistro] [datetime] NULL,
	[PrecioUnidadVenta] [decimal](18, 2) NULL,
	[Stock] [int] NULL,
PRIMARY KEY CLUSTERED 
(
	[IdProducto] ASC
)WITH (PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, IGNORE_DUP_KEY = OFF, ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON, OPTIMIZE_FOR_SEQUENTIAL_KEY = OFF) ON [PRIMARY]
) ON [PRIMARY]
GO
/****** Object:  Table [dbo].[ROL]    Script Date: 24/06/2023 03:04:56 ******/
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO
CREATE TABLE [dbo].[ROL](
	[IdRol] [int] IDENTITY(1,1) NOT NULL,
	[Descripcion] [varchar](60) NULL,
	[Estado] [varchar](50) NULL,
	[FechaRegistro] [datetime] NULL,
PRIMARY KEY CLUSTERED 
(
	[IdRol] ASC
)WITH (PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, IGNORE_DUP_KEY = OFF, ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON, OPTIMIZE_FOR_SEQUENTIAL_KEY = OFF) ON [PRIMARY]
) ON [PRIMARY]
GO
/****** Object:  Table [dbo].[USUARIO]    Script Date: 24/06/2023 03:04:56 ******/
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO
CREATE TABLE [dbo].[USUARIO](
	[IdUsuario] [int] IDENTITY(1,1) NOT NULL,
	[Nombres] [varchar](60) NULL,
	[Apellidos] [varchar](60) NULL,
	[Correo] [varchar](60) NULL,
	[Clave] [varchar](100) NULL,
	[IdRol] [int] NULL,
	[Estado] [varchar](50) NULL,
	[FechaRegistro] [datetime] NULL,
PRIMARY KEY CLUSTERED 
(
	[IdUsuario] ASC
)WITH (PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, IGNORE_DUP_KEY = OFF, ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON, OPTIMIZE_FOR_SEQUENTIAL_KEY = OFF) ON [PRIMARY]
) ON [PRIMARY]
GO
/****** Object:  Table [dbo].[VENTA]    Script Date: 24/06/2023 03:04:56 ******/
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO
CREATE TABLE [dbo].[VENTA](
	[IdVenta] [int] IDENTITY(1,1) NOT NULL,
	[IdUsuario] [int] NOT NULL,
	[IdCliente] [int] NOT NULL,
	[Total] [decimal](18, 2) NOT NULL,
	[MontoRecibido] [decimal](18, 2) NOT NULL,
	[Vuelto] [decimal](18, 2) NOT NULL,
	[FechaRegistro] [datetime] NULL,
 CONSTRAINT [PK__VENTA__BC1240BD4D820A76] PRIMARY KEY CLUSTERED 
(
	[IdVenta] ASC
)WITH (PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, IGNORE_DUP_KEY = OFF, ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON, OPTIMIZE_FOR_SEQUENTIAL_KEY = OFF) ON [PRIMARY]
) ON [PRIMARY]
GO
ALTER TABLE [dbo].[CATEGORIA] ADD  DEFAULT (getdate()) FOR [FechaRegistro]
GO
ALTER TABLE [dbo].[CLIENTE] ADD  DEFAULT (getdate()) FOR [FechaRegistro]
GO
ALTER TABLE [dbo].[PRODUCTO] ADD  DEFAULT (getdate()) FOR [FechaRegistro]
GO
ALTER TABLE [dbo].[ROL] ADD  DEFAULT (getdate()) FOR [FechaRegistro]
GO
ALTER TABLE [dbo].[USUARIO] ADD  DEFAULT (getdate()) FOR [FechaRegistro]
GO
ALTER TABLE [dbo].[VENTA] ADD  CONSTRAINT [DF__VENTA__FechaRegi__35BCFE0A]  DEFAULT (getdate()) FOR [FechaRegistro]
GO
ALTER TABLE [dbo].[DETALLEVENTA]  WITH CHECK ADD  CONSTRAINT [FK_DETALLEVENTA_PRODUCTO] FOREIGN KEY([IdProducto])
REFERENCES [dbo].[PRODUCTO] ([IdProducto])
GO
ALTER TABLE [dbo].[DETALLEVENTA] CHECK CONSTRAINT [FK_DETALLEVENTA_PRODUCTO]
GO
ALTER TABLE [dbo].[DETALLEVENTA]  WITH CHECK ADD  CONSTRAINT [FK_DETALLEVENTA_VENTA] FOREIGN KEY([IdVenta])
REFERENCES [dbo].[VENTA] ([IdVenta])
GO
ALTER TABLE [dbo].[DETALLEVENTA] CHECK CONSTRAINT [FK_DETALLEVENTA_VENTA]
GO
ALTER TABLE [dbo].[PRODUCTO]  WITH CHECK ADD FOREIGN KEY([IdCategoria])
REFERENCES [dbo].[CATEGORIA] ([IdCategoria])
GO
ALTER TABLE [dbo].[PRODUCTO]  WITH CHECK ADD FOREIGN KEY([IdCategoria])
REFERENCES [dbo].[CATEGORIA] ([IdCategoria])
GO
ALTER TABLE [dbo].[USUARIO]  WITH CHECK ADD FOREIGN KEY([IdRol])
REFERENCES [dbo].[ROL] ([IdRol])
GO
ALTER TABLE [dbo].[USUARIO]  WITH CHECK ADD FOREIGN KEY([IdRol])
REFERENCES [dbo].[ROL] ([IdRol])
GO
ALTER TABLE [dbo].[VENTA]  WITH CHECK ADD  CONSTRAINT [FK__VENTA__IdCliente__398D8EEE] FOREIGN KEY([IdCliente])
REFERENCES [dbo].[CLIENTE] ([IdCliente])
GO
ALTER TABLE [dbo].[VENTA] CHECK CONSTRAINT [FK__VENTA__IdCliente__398D8EEE]
GO
ALTER TABLE [dbo].[VENTA]  WITH CHECK ADD  CONSTRAINT [FK__VENTA__IdUsuario__3B75D760] FOREIGN KEY([IdUsuario])
REFERENCES [dbo].[USUARIO] ([IdUsuario])
GO
ALTER TABLE [dbo].[VENTA] CHECK CONSTRAINT [FK__VENTA__IdUsuario__3B75D760]
GO
/****** Object:  StoredProcedure [dbo].[usp_EliminarCategoria]    Script Date: 24/06/2023 03:04:56 ******/
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO
CREATE PROCEDURE [dbo].[usp_EliminarCategoria]
    @IdCategoria int,
    @Resultado bit output
AS
BEGIN
    SET @Resultado = 1;

    IF EXISTS (SELECT * FROM CATEGORIA WHERE IdCategoria = @IdCategoria)
    BEGIN
        DELETE FROM CATEGORIA WHERE IdCategoria = @IdCategoria;
    END
    ELSE
    BEGIN
        SET @Resultado = 0;
    END
END
GO
/****** Object:  StoredProcedure [dbo].[usp_EliminarCliente]    Script Date: 24/06/2023 03:04:56 ******/
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO
CREATE PROCEDURE [dbo].[usp_EliminarCliente]
    @IdCliente int,
    @Resultado bit OUTPUT
AS
BEGIN
    SET @Resultado = 1

    BEGIN TRY
        DELETE FROM CLIENTE WHERE IdCliente = @IdCliente
    END TRY
    BEGIN CATCH
        SET @Resultado = 0
    END CATCH
END
GO
/****** Object:  StoredProcedure [dbo].[usp_EliminarProducto]    Script Date: 24/06/2023 03:04:56 ******/
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO
CREATE PROCEDURE [dbo].[usp_EliminarProducto]
(
    @IdProducto INT,
    @Resultado BIT OUTPUT
)
AS
BEGIN
    SET @Resultado = 1;

    -- Eliminar el producto sin ninguna restricción adicional
    DELETE FROM PRODUCTO WHERE IdProducto = @IdProducto;

    IF @@ROWCOUNT = 0
        SET @Resultado = 0;
END
GO
/****** Object:  StoredProcedure [dbo].[usp_EliminarProductoTienda]    Script Date: 24/06/2023 03:04:56 ******/
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO
create procedure [dbo].[usp_EliminarProductoTienda](
@IdProductoTienda int,
@Resultado bit output
)
as
begin
	SET @Resultado = 1

	IF NOT EXISTS (SELECT * FROM PRODUCTO_TIENDA WHERE IdProductoTienda = @IdProductoTienda  )

		delete from PRODUCTO_TIENDA where IdProductoTienda = @IdProductoTienda

	ELSE
		SET @Resultado = 0

end
GO
/****** Object:  StoredProcedure [dbo].[usp_EliminarProveedor]    Script Date: 24/06/2023 03:04:56 ******/
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO
CREATE PROCEDURE [dbo].[usp_EliminarProveedor]
    @IdProveedor int,
    @Resultado bit OUTPUT
AS
BEGIN
    SET @Resultado = 1

    BEGIN TRY
        DELETE FROM PROVEEDOR WHERE IdProveedor = @IdProveedor
    END TRY
    BEGIN CATCH
        SET @Resultado = 0
    END CATCH
END
GO
/****** Object:  StoredProcedure [dbo].[usp_EliminarRol]    Script Date: 24/06/2023 03:04:56 ******/
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO
CREATE PROCEDURE [dbo].[usp_EliminarRol]
    @IdRol int,
    @Resultado bit OUTPUT
AS
BEGIN
    SET @Resultado = 1;

    IF EXISTS (SELECT * FROM ROL WHERE IdRol = @IdRol)
    BEGIN
        DELETE FROM ROL WHERE IdRol = @IdRol;
    END
    ELSE
    BEGIN
        SET @Resultado = 0;
    END
END
GO
/****** Object:  StoredProcedure [dbo].[usp_EliminarTienda]    Script Date: 24/06/2023 03:04:56 ******/
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO
CREATE PROCEDURE [dbo].[usp_EliminarTienda]
    @IdTienda int,
    @Resultado bit output
AS
BEGIN
    SET @Resultado = 1;

    IF EXISTS (SELECT * FROM TIENDA WHERE IdTienda = @IdTienda)
    BEGIN
        DELETE FROM TIENDA WHERE IdTienda = @IdTienda;
    END
    ELSE
    BEGIN
        SET @Resultado = 0; -- La tienda no existe
    END
END
GO
/****** Object:  StoredProcedure [dbo].[usp_EliminarUsuario]    Script Date: 24/06/2023 03:04:56 ******/
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO
CREATE PROCEDURE [dbo].[usp_EliminarUsuario]
    @idUsuario int,
    @Resultado bit output
AS
BEGIN
    SET @Resultado = 1;

    IF EXISTS (SELECT * FROM USUARIO WHERE idUsuario = @idUsuario)
    BEGIN
        DELETE FROM USUARIO WHERE idUsuario = @idUsuario;
    END
    ELSE
    BEGIN
        SET @Resultado = 0; -- El usuario no existe
    END
END
GO
/****** Object:  StoredProcedure [dbo].[usp_LoginUsuario]    Script Date: 24/06/2023 03:04:56 ******/
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO
create procedure [dbo].[usp_LoginUsuario](
@Correo varchar(60),
@Clave varchar(100),
@IdUsuario int output
)
as
begin
	set @IdUsuario = 0
	if exists(select * from USUARIO where Correo COLLATE Latin1_General_CS_AS = @Correo and Clave COLLATE Latin1_General_CS_AS = @Clave and Estado = 'Activo')
		set @IdUsuario = (select top 1 IdUsuario from USUARIO where Correo  COLLATE Latin1_General_CS_AS = @Correo and Clave COLLATE Latin1_General_CS_AS = @Clave and Estado = 'Activo')
end


GO
/****** Object:  StoredProcedure [dbo].[usp_ModificarCategoria]    Script Date: 24/06/2023 03:04:56 ******/
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO
CREATE PROCEDURE [dbo].[usp_ModificarCategoria]
(
    @IdCategoria int,
    @Descripcion varchar(100),
    @Estado varchar(50),
    @Resultado bit OUTPUT
)
AS
BEGIN
    SET @Resultado = 1;
    
    IF NOT EXISTS (SELECT * FROM CATEGORIA WHERE Descripcion = @Descripcion AND IdCategoria != @IdCategoria)
    BEGIN
        UPDATE CATEGORIA
        SET Descripcion = @Descripcion,
            Estado = @Estado
        WHERE IdCategoria = @IdCategoria;
    END
    ELSE
    BEGIN
        SET @Resultado = 0;
    END
END
GO
/****** Object:  StoredProcedure [dbo].[usp_ModificarCliente]    Script Date: 24/06/2023 03:04:56 ******/
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO
CREATE PROCEDURE [dbo].[usp_ModificarCliente]
    @IdCliente int,
    @TipoDocumento varchar(50),
    @NumeroDocumento varchar(50),
    @Nombre varchar(50),
    @Apellido varchar(50),
    @Direccion varchar(50),
    @Telefono varchar(40),
    @Resultado bit OUTPUT
AS
BEGIN
    SET @Resultado = 1

    IF NOT EXISTS (SELECT 1 FROM CLIENTE WHERE NumeroDocumento = @NumeroDocumento AND IdCliente != @IdCliente)
    BEGIN
        UPDATE CLIENTE
        SET TipoDocumento = @TipoDocumento,
            NumeroDocumento = @NumeroDocumento,
            Nombre = @Nombre,
            Apellido = @Apellido,
            Direccion = @Direccion,
            Telefono = @Telefono
        WHERE IdCliente = @IdCliente
    END
    ELSE
    BEGIN
        SET @Resultado = 0
    END
END
GO
/****** Object:  StoredProcedure [dbo].[usp_ModificarProducto]    Script Date: 24/06/2023 03:04:56 ******/
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO
CREATE PROCEDURE [dbo].[usp_ModificarProducto](
    @IdProducto int,
    @Nombre varchar(100),
    @Descripcion varchar(100),
    @IdCategoria int,
    @Estado varchar(100),
    @Stock int,
    @Precio decimal(18, 2),
    @Resultado bit OUTPUT
)
AS
BEGIN
    SET @Resultado = 1

    IF NOT EXISTS (SELECT * FROM PRODUCTO WHERE RTRIM(LTRIM(Nombre)) = RTRIM(LTRIM(@Nombre)) AND IdProducto != @IdProducto)
    BEGIN
        UPDATE PRODUCTO
        SET Nombre = @Nombre,
            Descripcion = @Descripcion,
            IdCategoria = @IdCategoria,
            Estado = @Estado,
            Stock = @Stock,
            PrecioUnidadVenta = @Precio
        WHERE IdProducto = @IdProducto
    END
    ELSE
        SET @Resultado = 0
END
GO
/****** Object:  StoredProcedure [dbo].[usp_ModificarProductoTienda]    Script Date: 24/06/2023 03:04:56 ******/
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO
create procedure [dbo].[usp_ModificarProductoTienda](
@IdProductoTienda int,
@IdProducto varchar(60),
@IdTienda varchar(60),
@Resultado bit output
)
as
begin
	SET @Resultado = 1
	IF NOT EXISTS (SELECT * FROM PRODUCTO_TIENDA WHERE @IdProductoTienda = @IdProductoTienda and Iniciado = 1 )
		
		update PRODUCTO_TIENDA set 
		IdProducto = @IdProducto,
		IdTienda = @IdTienda
		where IdProductoTienda = @IdProductoTienda
	ELSE
		SET @Resultado = 0

end


GO
/****** Object:  StoredProcedure [dbo].[usp_ModificarProveedor]    Script Date: 24/06/2023 03:04:56 ******/
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO
CREATE PROCEDURE [dbo].[usp_ModificarProveedor]
    @IdProveedor int,
    @RUC varchar(50),
    @NombreProveedor varchar(100),
    @Telefono varchar(50),
    @Correo varchar(50),
    @Direccion varchar(50),
    @Estado varchar(50),
    @Resultado bit OUTPUT
AS
BEGIN
    SET @Resultado = 1

    IF NOT EXISTS (SELECT 1 FROM PROVEEDOR WHERE RUC = @RUC AND IdProveedor != @IdProveedor)
    BEGIN
        UPDATE PROVEEDOR
        SET RUC = @RUC,
            NombreProveedor = @NombreProveedor,
            Telefono = @Telefono,
            Correo = @Correo,
            Direccion = @Direccion,
            Estado = @Estado
        WHERE IdProveedor = @IdProveedor
    END
    ELSE
    BEGIN
        SET @Resultado = 0
    END
END
GO
/****** Object:  StoredProcedure [dbo].[usp_ModificarRol]    Script Date: 24/06/2023 03:04:56 ******/
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO
CREATE PROCEDURE [dbo].[usp_ModificarRol]
(
    @IdRol int,
    @Descripcion varchar(100),
    @Estado varchar(50),
    @Resultado bit OUTPUT
)
AS
BEGIN
    SET @Resultado = 1;
    
    IF NOT EXISTS (SELECT * FROM ROL WHERE Descripcion = @Descripcion AND IdRol != @IdRol)
    BEGIN
        UPDATE ROL
        SET Descripcion = @Descripcion,
            Estado = @Estado
        WHERE IdRol = @IdRol;
    END
    ELSE
    BEGIN
        SET @Resultado = 0;
    END
END
GO
/****** Object:  StoredProcedure [dbo].[usp_ModificarTienda]    Script Date: 24/06/2023 03:04:56 ******/
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO
-- PROCEDIMIENTO PARA MODIFICAR TIENDA
CREATE PROCEDURE [dbo].[usp_ModificarTienda](
    @IdTienda int,
    @Nombre varchar(60),
    @RUC varchar(60),
    @Direccion varchar(100),
    @Telefono varchar(50),
    @Estado varchar(50),
    @Resultado bit output
)
AS
BEGIN
    SET @Resultado = 1

    IF NOT EXISTS (SELECT * FROM TIENDA WHERE Nombre = @Nombre AND IdTienda != @IdTienda)
    BEGIN
        UPDATE TIENDA
        SET Nombre = @Nombre,
            RUC = @RUC,
            Direccion = @Direccion,
            Telefono = @Telefono,
            Estado = @Estado
        WHERE IdTienda = @IdTienda
    END
    ELSE
    BEGIN
        SET @Resultado = 0
    END
END
GO
/****** Object:  StoredProcedure [dbo].[usp_ModificarUsuario]    Script Date: 24/06/2023 03:04:56 ******/
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO
CREATE PROCEDURE [dbo].[usp_ModificarUsuario]
(
    @IdUsuario int,
    @Nombres varchar(60),
    @Apellidos varchar(60),
    @Correo varchar(60),
    @Clave varchar(100),
   
    @IdRol int,
    @Estado varchar(50),
    @Resultado bit OUTPUT
)
AS
BEGIN
    SET @Resultado = 1;
    
    IF NOT EXISTS (SELECT * FROM USUARIO WHERE Correo = @Correo AND IdUsuario != @IdUsuario)
    BEGIN
        UPDATE USUARIO
        SET 
            Nombres = @Nombres,
            Apellidos = @Apellidos,
            Correo = @Correo,
            Clave = @Clave,
    
            IdRol = @IdRol,
            Estado = @Estado
        WHERE IdUsuario = @IdUsuario;
    END
    ELSE
    BEGIN
        SET @Resultado = 0;
    END
END


GO
/****** Object:  StoredProcedure [dbo].[usp_ObtenerDatosUsuarios]    Script Date: 24/06/2023 03:04:56 ******/
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO
CREATE PROCEDURE [dbo].[usp_ObtenerDatosUsuarios]
AS
BEGIN
    SELECT U.*, R.Descripcion AS DescripcionRol
    FROM USUARIO U
    
    JOIN ROL R ON U.IdRol = R.IdRol
END
GO
/****** Object:  StoredProcedure [dbo].[usp_ObtenerDetalleVenta]    Script Date: 24/06/2023 03:04:56 ******/
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO
CREATE PROCEDURE [dbo].[usp_ObtenerDetalleVenta]
    @IdVenta INT
AS
BEGIN
SELECT V.IdVenta, V.IdUsuario, V.IdCliente, V.Total, V.MontoRecibido, V.Vuelto, V.FechaRegistro,
                         C.Nombre AS NombreCliente, C.Apellido AS ApellidoCliente ,C.Direccion AS DireccionCliente, C.NumeroDocumento AS NumeroDocumentoCliente, C.Telefono AS TelefonoCliente,
                         U.Nombres AS NombreUsuario , U.Apellidos AS ApellidoUsuario,
                         P.IdProducto As IdProducto, P.Descripcion AS DescripcionProducto,
                         DV.IdVenta AS IdVentaDV,DV.Cantidad, DV.Precio, DV.Total
                         FROM VENTA V
                         INNER JOIN CLIENTE C ON V.IdCliente = C.IdCliente
                         INNER JOIN USUARIO U ON V.IdUsuario = U.IdUsuario
                         INNER JOIN DETALLEVENTA DV ON V.IdVenta = DV.IdVenta 
                         INNER JOIN PRODUCTO P ON DV.IdProducto = P.IdProducto 
                         WHERE V.IdVenta = @IdVenta
END
GO
/****** Object:  StoredProcedure [dbo].[usp_ObtenerProductos]    Script Date: 24/06/2023 03:04:56 ******/
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO
CREATE PROC [dbo].[usp_ObtenerProductos]
as
begin
 SELECT P.*, C.Descripcion AS CategoriaDescripcion
FROM PRODUCTO P
JOIN CATEGORIA C ON P.IdCategoria = C.IdCategoria;


end


GO
/****** Object:  StoredProcedure [dbo].[usp_ObtenerProductoTienda]    Script Date: 24/06/2023 03:04:56 ******/
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO
CREATE PROC   [dbo].[usp_ObtenerProductoTienda]
as
begin
 select pt.IdProductoTienda,p.IdProducto,p.Codigo[CodigoProducto], p.Nombre[NombreProducto],p.Descripcion[DescripcionProducto],
 t.IdTienda,t.RUC,t.Nombre[NombreTienda] ,t.Direccion[DireccionTienda],pt.PrecioUnidadVenta,pt.Stock
 --,pt.Iniciado
 from PRODUCTO_TIENDA pt
 inner join PRODUCTO p on p.IdProducto = pt.IdProducto
 inner join TIENDA t on t.IdTienda = pt.IdTienda
end
GO
/****** Object:  StoredProcedure [dbo].[usp_ObtenerVenta]    Script Date: 24/06/2023 03:04:56 ******/
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO
CREATE PROCEDURE [dbo].[usp_ObtenerVenta]
AS
BEGIN
select 1
    --SELECT V.*, C.Descripcion AS CategoriaDescripcion, U.Nombres AS NombreUsuario, 
    --       CL.Nombre AS NombreCliente, P.Nombre AS NombreProducto, P.Stock, P.PrecioUnidadVenta
    --FROM VENTA V
    ----INNER JOIN CATEGORIA C ON V.IdCategoria = C.IdCategoria
    --INNER JOIN USUARIO U ON V.IdUsuario = U.IdUsuario
    --INNER JOIN CLIENTE CL ON V.IdCliente = CL.IdCliente
    ----INNER JOIN PRODUCTO P ON V.IdProducto = P.IdProducto
END
GO
/****** Object:  StoredProcedure [dbo].[usp_RegistrarCategoria]    Script Date: 24/06/2023 03:04:56 ******/
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO
CREATE PROC [dbo].[usp_RegistrarCategoria] (
    @Descripcion VARCHAR(50),
    @Estado VARCHAR(50),
    @Resultado BIT OUTPUT
)
AS
BEGIN
    SET @Resultado = 1
    
    IF NOT EXISTS (SELECT * FROM CATEGORIA WHERE Descripcion = @Descripcion)
        INSERT INTO CATEGORIA (Descripcion, Estado) VALUES (@Descripcion, @Estado)
    ELSE
        SET @Resultado = 0
END
GO
/****** Object:  StoredProcedure [dbo].[usp_RegistrarCliente]    Script Date: 24/06/2023 03:04:56 ******/
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO
CREATE PROCEDURE [dbo].[usp_RegistrarCliente]
    @TipoDocumento varchar(50),
    @NumeroDocumento varchar(50),
    @Nombre varchar(50),
    @Apellido varchar(50),
    @Direccion varchar(50),
    @Telefono varchar(40),
    @Resultado bit OUTPUT
AS
BEGIN
    SET @Resultado = 1

    IF NOT EXISTS (SELECT 1 FROM CLIENTE WHERE NumeroDocumento = @NumeroDocumento)
    BEGIN
        INSERT INTO CLIENTE (TipoDocumento, NumeroDocumento, Nombre, Apellido, Direccion, Telefono)
        VALUES (@TipoDocumento, @NumeroDocumento, @Nombre, @Apellido, @Direccion, @Telefono)
    END
    ELSE
    BEGIN
        SET @Resultado = 0
    END
END
GO
/****** Object:  StoredProcedure [dbo].[usp_RegistrarProducto]    Script Date: 24/06/2023 03:04:56 ******/
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO
CREATE PROC [dbo].[usp_RegistrarProducto](
    @Nombre varchar(50),
    @Descripcion varchar(50),
    @IdCategoria int,
    @Estado varchar(50),
    @Stock int,
    @Precio decimal(18, 2),
    @Resultado bit output
) AS
BEGIN
    SET @Resultado = 1
    IF NOT EXISTS (SELECT * FROM PRODUCTO WHERE RTRIM(LTRIM(Nombre)) = RTRIM(LTRIM(@Nombre)))
    BEGIN
        INSERT INTO PRODUCTO (Codigo, ValorCodigo, Nombre, Descripcion, IdCategoria, Estado, Stock, PrecioUnidadVenta)
        VALUES (
            RIGHT('000000' + CONVERT(varchar(max), (SELECT ISNULL(MAX(ValorCodigo), 0) + 1 FROM PRODUCTO)), 6),
            (SELECT ISNULL(MAX(ValorCodigo), 0) + 1 FROM PRODUCTO),
            @Nombre,
            @Descripcion,
            @IdCategoria,
            @Estado,
            @Stock,
            @Precio
        )
    END
    ELSE
        SET @Resultado = 0
END
GO
/****** Object:  StoredProcedure [dbo].[usp_RegistrarProductoTienda]    Script Date: 24/06/2023 03:04:56 ******/
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO
--PROCEDIMIENTO PARA GUARDAR PRODUCTO_TIENDA
CREATE PROC [dbo].[usp_RegistrarProductoTienda](
@IdProducto int,
@IdTienda int,
@Resultado bit output
)as
begin
	SET @Resultado = 1
	IF NOT EXISTS (SELECT * FROM PRODUCTO_TIENDA WHERE IdProducto = @IdProducto and IdTienda = @IdTienda)

		insert into PRODUCTO_TIENDA(IdProducto,IdTienda) values (
		@IdProducto,@IdTienda
		)
	ELSE
		SET @Resultado = 0
	
end


GO
/****** Object:  StoredProcedure [dbo].[usp_RegistrarProveedor]    Script Date: 24/06/2023 03:04:56 ******/
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO
CREATE PROCEDURE [dbo].[usp_RegistrarProveedor]
    @RUC varchar(50),
    @NombreProveedor varchar(100),
    @Telefono varchar(50),
    @Correo varchar(50),
    @Direccion varchar(50),
    @Estado varchar(50),
    @Resultado bit OUTPUT
AS
BEGIN
    SET @Resultado = 1

    IF NOT EXISTS (SELECT 1 FROM PROVEEDOR WHERE RUC = @RUC)
    BEGIN
        INSERT INTO PROVEEDOR (RUC, NombreProveedor, Telefono, Correo, Direccion, Estado)
        VALUES (@RUC, @NombreProveedor, @Telefono, @Correo, @Direccion, @Estado)
    END
    ELSE
    BEGIN
        SET @Resultado = 0
    END
END
GO
/****** Object:  StoredProcedure [dbo].[usp_RegistrarRol]    Script Date: 24/06/2023 03:04:56 ******/
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO
CREATE PROCEDURE [dbo].[usp_RegistrarRol]
(
    @Descripcion varchar(100),
    @Estado varchar(50),
    @Resultado bit OUTPUT
)
AS
BEGIN
    SET @Resultado = 1;
    
    IF NOT EXISTS (SELECT * FROM ROL WHERE Descripcion = @Descripcion)
    BEGIN
        INSERT INTO ROL (Descripcion, Estado)
        VALUES (@Descripcion, @Estado);
    END
    ELSE
    BEGIN
        SET @Resultado = 0;
    END
END
GO
/****** Object:  StoredProcedure [dbo].[usp_RegistrarTienda]    Script Date: 24/06/2023 03:04:56 ******/
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO

-- PROCEDIMIENTO PARA REGISTRAR TIENDA
CREATE PROC [dbo].[usp_RegistrarTienda](
    @Nombre varchar(60),
    @RUC varchar(60),
    @Direccion varchar(100),
    @Telefono varchar(50),
    @Estado varchar(50),
    @Resultado bit output
)
AS
BEGIN
    SET @Resultado = 1

    IF NOT EXISTS (SELECT * FROM TIENDA WHERE Nombre = @Nombre)
    BEGIN
        INSERT INTO TIENDA(Nombre, RUC, Direccion, Telefono, Estado)
        VALUES (@Nombre, @RUC, @Direccion, @Telefono, @Estado)
    END
    ELSE
    BEGIN
        SET @Resultado = 0
    END
END
GO
/****** Object:  StoredProcedure [dbo].[usp_RegistrarUsuario]    Script Date: 24/06/2023 03:04:56 ******/
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO
CREATE PROC [dbo].[usp_RegistrarUsuario] (
    @Nombres varchar(60),
    @Apellidos varchar(60),
    @Correo varchar(60),
    @Clave varchar(100),
    @IdRol int,
    @Estado varchar(50),
    @Resultado bit OUTPUT
)
AS
BEGIN
    SET @Resultado = 1

    IF NOT EXISTS (SELECT * FROM USUARIO WHERE Correo = @Correo)
    BEGIN
        INSERT INTO USUARIO (Nombres, Apellidos, Correo, Clave,  IdRol, Estado)
        VALUES (@Nombres, @Apellidos, @Correo, @Clave,  @IdRol, @Estado)
    END
    ELSE
    BEGIN
        SET @Resultado = 0
    END
END
GO

-- Datos iniciales para pruebas de acceso
INSERT INTO ROL (Descripcion, Estado)
VALUES ('Supervisor', 'Activo'), ('Empleado', 'Activo');
GO

INSERT INTO USUARIO (Nombres, Apellidos, Correo, Clave, IdRol, Estado)
VALUES ('Admin', 'Demo', 'admin@enigmasystems.com', '123456', 1, 'Activo');
GO
