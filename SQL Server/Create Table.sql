 --CREATE TABLE r_Articulo_Tienda (
--  id int primary key identity(1,1)
--, idTienda int FOREIGN KEY references Tiendas(idTienda)
--, idArticulo int FOREIGN KEY references Articulos(idArticulo)
--, Fecha datetime default CURRENT_TIMESTAMP
--)
--GO

--CREATE TABLE r_Cliente_Articulo (
--  id int primary key identity(1,1)
--, idCliente int FOREIGN KEY references Clientes(idCliente)
--, idArticulo int FOREIGN KEY references Articulos(idArticulo)
--, Fecha datetime default CURRENT_TIMESTAMP
--)
--GO

--CREATE DATABASE App_Store_Loyalty
--GO

--USE App_Store_Loyalty
--GO
 
 CREATE TABLE Clientes (
   idCliente int primary key identity(1,1)
 , Nombre varchar(100)
 , Email VARCHAR(200) NOT NULL UNIQUE
 , PasswordHash VARBINARY(MAX) NOT NULL
 , Apellidos varchar(100)
 , Direccion varchar(500)
 , Estatus bit DEFAULT 1
 )
GO

CREATE TABLE Tienda (
  idTienda int primary key identity(1,1)
, Sucursal varchar(100)
, Direccion varchar(500)
, Estatus bit DEFAULT 1
)
GO

CREATE TABLE Articulo (
  idArticulo int primary key identity(1,1)
, idTienda INT FOREIGN KEY REFERENCES Tienda(idTienda)
, Codigo varchar(20)
, Descripcion varchar(500)
, Precio decimal(18,2)
, Imagen varbinary(max)
, Stock int
, Estatus bit DEFAULT 1
)
GO

CREATE TABLE CarritoCompras (
  idCarrito int primary key identity(1,1)
, idCliente int FOREIGN KEY references Clientes(idCliente)
, fechaAdd datetime
, Estatus bit DEFAULT 1
)
GO

CREATE TABLE CarritoCompras_Detalle(
  id int primary key identity(1,1)
, idCarrito int FOREIGN KEY references CarritoCompras(idCarrito)
, idArticulo int FOREIGN KEY references Articulo(idArticulo)
)
GO

CREATE TABLE App_Log_Errors (
  id int primary key identity(1,1)
, Usuario varchar(50)
, ErrorMessage varchar(500)
, ErrorProcedure varchar(200)
, ErrorLine int
, ErrorNumber int
, Params varchar(max)
, fechaAdd datetime
)


CREATE TABLE App_Log (
  id int primary key identity(1,1)
, STP varchar(200)
, Params varchar(max)
, fechaAdd datetime
, Usuario varchar(50)
)
GO

CREATE TABLE Usuario (
  id int primary key identity(1,1)
, idCliente int FOREIGN KEY references Clientes(idCliente)
, fechaAdd datetime default CURRENT_TIMESTAMP
)
GO