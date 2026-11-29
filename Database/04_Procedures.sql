USE IFSP_BET;
GO

CREATE OR ALTER PROCEDURE usp_CadastrarUsuario
    @Nome  VARCHAR(100),
    @Senha VARCHAR(100),
    @Foto  VARBINARY(MAX)
AS
BEGIN
    SET NOCOUNT ON;

    DECLARE @erro NVARCHAR(200) = dbo.fn_ValidarCadastro(@Nome, @Senha);
    IF @erro IS NOT NULL
        THROW 50001, @erro, 1;

    IF dbo.fn_NomeEmUso(@Nome) = 1
        THROW 50002, 'Este nome já está em uso.', 1;

    DECLARE @salt VARBINARY(16) = CRYPT_GEN_RANDOM(16);

    BEGIN TRY
        INSERT INTO Usuario (Nome, Salt, Senha, Foto)
        VALUES (@Nome, @salt, dbo.fn_HashSenha(@salt, @Senha), @Foto);
    END TRY
    BEGIN CATCH
        IF ERROR_NUMBER() IN (2601, 2627)
            THROW 50002, 'Este nome já está em uso.', 1;

        THROW;
    END CATCH;

    SELECT SCOPE_IDENTITY() AS Id;
END;
GO

CREATE OR ALTER PROCEDURE usp_Login
    @Nome  VARCHAR(20),
    @Senha VARCHAR(30)
AS
BEGIN
    SET NOCOUNT ON;

    DECLARE @salt VARBINARY(16), @hash VARBINARY(32);

    SELECT @salt = Salt, @hash = Senha
    FROM   Usuario
    WHERE  Nome = @Nome;

    IF @salt IS NULL OR @hash <> dbo.fn_HashSenha(@salt, @Senha)
        THROW 50003, 'Nome ou senha inválidos.', 1;

    SELECT Id, Nome, Saldo, Foto
    FROM   Usuario
    WHERE  Nome = @Nome;
END;
GO

CREATE OR ALTER PROCEDURE usp_RegistrarPartida
    @UsuarioId INT,
    @JogoId    INT,
    @Aposta    DECIMAL(12,2),
    @Resultado DECIMAL(12,2)
AS
BEGIN
    SET NOCOUNT ON;
    SET XACT_ABORT ON;

    BEGIN TRY
        BEGIN TRANSACTION;

        DECLARE @saldo DECIMAL(12,2);

        SELECT @saldo = Saldo
        FROM   Usuario WITH (UPDLOCK)
        WHERE  Id = @UsuarioId;

        IF @saldo IS NULL
            THROW 50004, 'Usuário não encontrado.', 1;

        IF @Aposta > @saldo
            THROW 50005, 'Saldo insuficiente para essa aposta.', 1;

        INSERT INTO Partida (UsuarioId, JogoId, Aposta, Resultado)
        VALUES (@UsuarioId, @JogoId, @Aposta, @Resultado);

        UPDATE Usuario
        SET    Saldo = Saldo + @Resultado
        WHERE  Id = @UsuarioId;

        COMMIT TRANSACTION;

        SELECT Saldo FROM Usuario WHERE Id = @UsuarioId;
    END TRY
    BEGIN CATCH
        IF @@TRANCOUNT > 0 ROLLBACK TRANSACTION;
        THROW;
    END CATCH;
END;
GO

CREATE OR ALTER PROCEDURE usp_CreditarAnuncio
    @UsuarioId INT,
    @Valor     DECIMAL(12,2)
AS
BEGIN
    SET NOCOUNT ON;
    SET XACT_ABORT ON;

    BEGIN TRY
        BEGIN TRANSACTION;

        IF NOT EXISTS (SELECT 1 FROM Usuario WHERE Id = @UsuarioId)
            THROW 50004, 'Usuário não encontrado.', 1;

        INSERT INTO CreditoAnuncio (UsuarioId, Valor)
        VALUES (@UsuarioId, @Valor);

        UPDATE Usuario
        SET    Saldo = Saldo + @Valor
        WHERE  Id = @UsuarioId;

        COMMIT TRANSACTION;

        SELECT Saldo FROM Usuario WHERE Id = @UsuarioId;
    END TRY
    BEGIN CATCH
        IF @@TRANCOUNT > 0 ROLLBACK TRANSACTION;
        THROW;
    END CATCH;
END;
GO