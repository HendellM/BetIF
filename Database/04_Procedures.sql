USE IFSP_BET;
GO

-- 1) Cadastro
CREATE OR ALTER PROCEDURE usp_CadastrarUsuario
    @Nome  VARCHAR(20),
    @Senha VARCHAR(30),
    @Foto  VARBINARY(MAX)
AS
BEGIN
    SET NOCOUNT ON;

    IF LEN(LTRIM(RTRIM(@Nome))) = 0 OR LEN(@Senha) = 0
        THROW 50001, 'Nome e senha são obrigatórios.', 1;

    IF dbo.fn_NomeEmUso(@Nome) = 1
        THROW 50002, 'Este nome já está em uso.', 1;

    INSERT INTO Usuario (Nome, Senha, Foto)
    VALUES (@Nome, dbo.fn_HashSenha(@Senha), @Foto);

    SELECT SCOPE_IDENTITY() AS Id;
END;
GO

-- 2) Login: devolve os dados do usuário ou dá erro
CREATE OR ALTER PROCEDURE usp_Login
    @Nome  VARCHAR(20),
    @Senha VARCHAR(30)
AS
BEGIN
    SET NOCOUNT ON;

    IF NOT EXISTS (SELECT 1 FROM Usuario
                   WHERE Nome = @Nome AND Senha = dbo.fn_HashSenha(@Senha))
        THROW 50003, 'Nome ou senha inválidos.', 1;

    SELECT Id, Nome, Saldo, Foto
    FROM   Usuario
    WHERE  Nome = @Nome;
END;
GO

-- 3) Registrar partida: grava o histórico e atualiza o saldo, tudo ou nada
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

-- 4) Creditar anúncio em vídeo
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