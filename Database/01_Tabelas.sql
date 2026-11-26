IF DB_ID('IFSP_BET') IS NULL
    CREATE DATABASE IFSP_BET;
GO

USE IFSP_BET;
GO

-- Apagar: filhas primeiro, mães depois
DROP TABLE IF EXISTS Partida;
DROP TABLE IF EXISTS CreditoAnuncio;
DROP TABLE IF EXISTS Jogo;
DROP TABLE IF EXISTS Usuario;
GO

-- Criar: mães primeiro, filhas depois
CREATE TABLE Usuario (
    Id           INT IDENTITY(1,1) PRIMARY KEY,
    Nome         VARCHAR(20)    NOT NULL UNIQUE,
    Senha        VARBINARY(32)  NOT NULL,
    Foto         VARBINARY(MAX) NOT NULL,
    Saldo        DECIMAL(12,2)  NOT NULL DEFAULT 100,
    DataCadastro DATETIME       NOT NULL DEFAULT GETDATE(),
    CONSTRAINT CK_Usuario_Saldo CHECK (Saldo >= 0)
);
GO

CREATE TABLE Jogo (
    Id   INT IDENTITY(1,1) PRIMARY KEY,
    Nome VARCHAR(30) NOT NULL UNIQUE
);
GO

CREATE TABLE Partida (
    Id        INT IDENTITY(1,1) PRIMARY KEY,
    UsuarioId INT           NOT NULL,
    JogoId    INT           NOT NULL,
    Aposta    DECIMAL(12,2) NOT NULL,
    Resultado DECIMAL(12,2) NOT NULL,
    DataHora  DATETIME      NOT NULL DEFAULT GETDATE(),
    CONSTRAINT FK_Partida_Usuario FOREIGN KEY (UsuarioId) REFERENCES Usuario(Id),
    CONSTRAINT FK_Partida_Jogo    FOREIGN KEY (JogoId)    REFERENCES Jogo(Id),
    CONSTRAINT CK_Partida_Aposta  CHECK (Aposta > 0),
    CONSTRAINT CK_Partida_Resultado CHECK (Resultado >= -Aposta)
);
GO

CREATE TABLE CreditoAnuncio (
    Id        INT IDENTITY(1,1) PRIMARY KEY,
    UsuarioId INT           NOT NULL,
    Valor     DECIMAL(12,2) NOT NULL,
    DataHora  DATETIME      NOT NULL DEFAULT GETDATE(),
    CONSTRAINT FK_CreditoAnuncio_Usuario FOREIGN KEY (UsuarioId) REFERENCES Usuario(Id),
    CONSTRAINT CK_CreditoAnuncio_Valor CHECK (Valor > 0)
);
GO