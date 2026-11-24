USE BaseConhecimento;
GO

CREATE TABLE Usuarios(
	Id INT IDENTITY(1,1),
	Nome VARCHAR(75) NOT NULL,
	Cpf CHAR(11) NOT NULL UNIQUE,
	Senha VARCHAR(255) NOT NULL,
	Ativo BIT NOT NULL CONSTRAINT DF_Usuarios_Ativo DEFAULT 1,  
	CONSTRAINT PK_Usuario PRIMARY KEY (Id)
);

CREATE TABLE Categorias(
	Id INT IDENTITY(1,1),
	Nome VARCHAR(45) NOT NULL UNIQUE,
	Descricao VARCHAR(150),
	CONSTRAINT PK_Categoria PRIMARY KEY (Id)
);

CREATE TABLE Conhecimentos(
	Id INT IDENTITY(1,1),
	IdCategoria INT NOT NULL,
	IdResponsavel INT NOT NULL,
	Titulo VARCHAR(75) NOT NULL,
	DescricaoProblema VARCHAR(MAX) NOT NULL,
	PalavrasChave NVARCHAR(75) NOT NULL,
	Resposta VARCHAR(MAX) NOT NULL,
	SistemaRelacionado VARCHAR(75) NOT NULL,
	Procedimento VARCHAR(150) NOT NULL,
	Rota NVARCHAR(150) NOT NULL,
	DataCadastro DATETIME2(0) NOT NULL CONSTRAINT DF_Conhecimento_DataCriacao DEFAULT SYSDATETIME(),
	Ativo BIT NOT NULL CONSTRAINT DF_Conhecimento_Ativo DEFAULT 1,  
	CONSTRAINT PK_Conhecimento PRIMARY KEY (Id),
	CONSTRAINT FK_Conhecimento_Categoria FOREIGN KEY (IdCategoria)
		REFERENCES Categorias (Id),
	CONSTRAINT FK_Conhecimento_Usuario FOREIGN KEY (IdResponsavel)
		REFERENCES Usuarios (Id)
);

CREATE TABLE Anexos(
	Id INT IDENTITY(1,1),
	IdConhecimento INT NOT NULL,
	Nome varchar(255) NOT NULL,
	ConteudoBase64 VARCHAR(MAX) NOT NULL,
	CONSTRAINT PK_ConhecimentoAnexo PRIMARY KEY (Id),
	CONSTRAINT FK_Anexo_Conhecimento FOREIGN KEY (IdConhecimento)
		REFERENCES Conhecimentos (Id)
		ON DELETE CASCADE
);

CREATE INDEX IX_Anexos_IdConhecimento ON Anexos (IdConhecimento);

GO