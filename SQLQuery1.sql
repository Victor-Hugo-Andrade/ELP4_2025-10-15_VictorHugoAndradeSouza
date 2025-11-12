create table paises(
id int not null identity (10,1) primary key,
pais varchar(50) not null,
sigla varchar(3),
ddi varchar(5) not null, 
moeda varchar (3)

);