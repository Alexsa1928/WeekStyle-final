create database weekstyle

use weekstyle;

create table Cliente(
	id int identity(1,1) primary key,
	nome varchar(100) not null,
	telefone varchar(20) not null,
	endereco varchar(200),
	cpf varchar(14) unique,
);

create table produto(
	id int identity(1,1) primary key,
	nome varchar(100) not null,
	valor decimal(10,2) not null, 
);

create table usuario(
	id int identity(1,1) primary key,
	email varchar(100) not null,
	senha varchar(50) not null, 
);


/*drop table dbo.compra = excluir tabela compra*/
create table compra(
	id int identity(1,1) primary key,
	produtoId int not null,
	constraint fk_compra_produto foreign key(produtoId) references produto(id) on delete cascade,
);

insert into Cliente (nome, telefone, endereco, cpf) values ('Alexsa', '(13)99799-7799', 'Rua X, 1121, Jd Rio Branco - SV', '121.121.212-21');
insert into Cliente (nome, telefone, endereco, cpf) values ('Italo', '(13)99799-8877', 'Rua Y, 121, Jd Rio Branco - SV', '222.111.333-56');
insert into Cliente(nome, telefone, endereco, cpf) values ('Amanda', '(13)98987-7887', 'Rua Z, 151, Jd Rio Branco - SV', '555.545.444-25');


insert into Cliente (nome, telefone, endereco, cpf)
values
('James Bond','(13) 99999-9997','São Vicente/SP', '444.444.555-55'), 
('Indiana Jones','(13) 99999-9998','São Vicente/SP', '444.444.555-56'),
('Beto Carreiro','(13) 99999-9999','São Vicente/SP', '444.444.555-57');

select * from Cliente;

/*aparecer só o nome e endereço das pessoas cadastradas*/
select nome, endereco from Cliente;

/*colocar os nomes em ordem alfabética*/
select nome from Cliente order by nome asc;

/*colocar os nomes em ordem decrescente*/
select * from Cliente order by nome desc;

/*pesquisar por nome*/
select * from Cliente where nome = 'Ricardo';

/*pesquisar a letra a em todos os nomes e em qualquer lugar*/
select * from Cliente where nome like '%a%';

/*pesquisar ro no inicio de todos os nomes*/
select * from Cliente where nome like 'ro%';

/*pesquisar a palavra grande, no endereço com o final*/
select * from Cliente where endereco like '%grande';

/*pesquisar todos telefones com ddd 13*/
select * from Cliente where telefone like '(13)%';

/*cadastro de produtos*/

insert into produto (nome, valor)
values
('Camisa Estilosa',  33.50),
('Jaqueta Jeans',  55.90),
('Tênis Confortável', 99.50),
('Boné Moderno', 89.80),
('Calça Casual', 114.80);

select * from Cliente



select * from produto;

INSERT INTO compra (produtoId) VALUES (12);

SELECT * FROM compra;
SELECT c.id, p.nome 
FROM compra c
INNER JOIN produto p ON c.produtoId = p.id;

delete from produto where id=17;

insert into compra (id, produtoId)
values
(1,1), (1,2), (2,3), (3,2);

select * from compra;



/*selecionar os valores dos produtos em ordem do maior para o menor*/
select * from produto order by valor desc;

/*atualização de registro = sintaxe do comando update*/
update [tabela] set [coluna]=[valor novo] where [condição];

/*ex: atualizar o tl da pessoa id 1*/
update Cliente set telefone='(11)99997-1111' where id=3;



/*atualização de vacina contra raiva p antirrabica*/
update produto set nome='Vacina Antirrábica' where id=4;

/*atualizar o valor de todos os produtos aumentando em 30%*/
update produto set valor= valor * 1.3;

/*excluir itens*/
delete from [tabela] where [condição]

/*ex*/
delete from Cliente where id=6;

/*automação - criação de procedimentos armazenados no banco de dados*/
/*ex: criar um procedimento automatizado de cadastros de cliente*/

create procedure novoCliente
@nome varchar (100),
@telefone varchar (20),
@endereco varchar (50),
@cpf varchar (14)

as
begin
insert into Cliente(nome, telefone, endereco, cpf)
values (@nome, @telefone, @endereco, @cpf);
end;

create procedure novoProduto
@nome varchar (100),
@valor decimal (20)

as
begin
insert into Produto (nome, valor)
values (@nome, @valor);
end;


create procedure cadastroUsuario
@email varchar (100),
@senha varchar (20)

as
begin
insert into usuario(email, senha)
values (@email, @senha);
end;


/*executando o procedimento acima*/
exec novoCliente 'Camila', '(11)11111-5555', 'Santos', '123.123.123.45';

exec novoCliente 'Cintia', '(13)11111-5555', 'São Vicente', '123.123.123.50';


