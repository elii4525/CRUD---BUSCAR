create database DBmetodoBuscar 

go 
use DBmetodoBuscar;
go

CREATE TABLE Categorias (
    Id INT PRIMARY KEY IDENTITY(1,1),
    nombre NVARCHAR(50) NOT NULL
);
go 

CREATE TABLE Productos (
    id INT PRIMARY KEY IDENTITY(1,1),
    categoriaId INT FOREIGN KEY REFERENCES Categorias(Id) ON DELETE CASCADE,
    nombre NVARCHAR(100) NOT NULL,
    cantidad INT NOT NULL
);
go 

Insert into Categorias values ('Electrodomesticos'), ('Limpieza'), ('Alimentos');
Insert into Productos values (1, 'Cocina electrica', 8), (2, 'Jabon de manos', 3), (3, 'Pasta gourmet', 40);
go

Select  *from Categorias;
select *from Productos;
go 

Create view vistaProductos as select Productos.id as [N° de Registro], Productos.nombre as Nombre, C.nombre as Categoria, Productos.cantidad as Cantidad from Productos
INNER JOIN 
Categorias C on Productos.categoriaId = C.Id;

Select *from vistaProductos;

select Productos.id as [N° de Registro], Productos.nombre as Nombre, C.nombre as Categoria, Productos.cantidad as Cantidad from Productos
INNER JOIN 
Categorias C on Productos.categoriaId = C.Id 
where Productos.nombre like '%{termino}%';