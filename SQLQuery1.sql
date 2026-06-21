create database gestor_de_tienda
go

use gestor_de_tienda
go

CREATE TABLE Ventas(
    Id       INT IDENTITY(1,1) PRIMARY KEY,
    Codigo   NVARCHAR(10)  NOT NULL,
    Cliente  NVARCHAR(100) NOT NULL,
    Producto NVARCHAR(100) NOT NULL,
    Cantidad INT           NOT NULL,
    Precio   FLOAT         NOT NULL,
    Total    FLOAT         NOT NULL,
    Estado   NVARCHAR(20)  NOT NULL DEFAULT 'PENDIENTE'
);
go

select * from Ventas
