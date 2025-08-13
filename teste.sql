CREATE TABLE Alunos (
	codigo INT IDENTITY (1,1) PRIMARY KEY,
	nome VARCHAR(100) NOT NULL,
	saldo_impressoes INT NOT NULL,
)
 
CREATE TABLE Compras (
	codigo INT IDENTITY (1,1) PRIMARY KEY,
	alunos_codigo INT NOT NULL,
	data_compra DATETIME NOT NULL,
	quantidade_comprada INT NOT NULL,
	FOREIGN KEY (alunos_codigo) REFERENCES Alunos(codigo)
)
 
CREATE TABLE Impressoes (
	codigo INT IDENTITY (1,1) PRIMARY KEY,
	alunos_codigo INT NOT NULL,
	data_impressao DATETIME NOT NULL,
	quantidade_impressa INT NOT NULL,
	FOREIGN KEY (alunos_codigo) REFERENCES Alunos(codigo)
)
 
CREATE TABLE Historico (
	codigo INT IDENTITY (1,1) PRIMARY KEY,
	alunos_codigo INT NOT NULL,
	data_historico DATETIME NOT NULL,
	tipo_movimentacao BIT NOT NULL,
	quantidade_movimentada INT NOT NULL,
	saldo_antes INT NOT NULL,
	saldo_depois INT NOT NULL
)