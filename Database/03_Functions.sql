USE IFSP_BET;
GO

CREATE OR ALTER FUNCTION fn_HashSenha (@Salt VARBINARY(16), @Senha VARCHAR(30))
RETURNS VARBINARY(32)
AS
BEGIN
    RETURN HASHBYTES('SHA2_256', @Salt + CAST(@Senha AS VARBINARY(60)));
END;
GO

CREATE OR ALTER FUNCTION fn_NomeEmUso (@Nome VARCHAR(20))
RETURNS BIT
AS
BEGIN
    RETURN CASE WHEN EXISTS (SELECT 1 FROM Usuario WHERE Nome = @Nome)
                THEN 1 ELSE 0 END;
END;
GO

CREATE OR ALTER FUNCTION fn_ValidarCadastro (@Nome VARCHAR(100), @Senha VARCHAR(100))
RETURNS NVARCHAR(200)
AS
BEGIN
    IF @Nome IS NULL OR LEN(@Nome) NOT BETWEEN 3 AND 20
        RETURN N'O nome deve ter de 3 a 20 caracteres.';

    IF @Nome COLLATE Latin1_General_BIN2 LIKE '%[^A-Za-z0-9_]%'
        RETURN N'O nome só pode ter letras, números e _ (sem espaços ou acentos).';

    IF @Nome COLLATE Latin1_General_BIN2 NOT LIKE '[A-Za-z]%'
        RETURN N'O nome deve começar com uma letra.';

    IF @Senha IS NULL OR LEN(@Senha) NOT BETWEEN 8 AND 30
        RETURN N'A senha deve ter de 8 a 30 caracteres.';

    IF @Senha COLLATE Latin1_General_BIN2 LIKE '%[^!-~]%'
        RETURN N'A senha só pode ter caracteres visíveis, sem espaços ou acentos.';

    IF @Senha COLLATE Latin1_General_BIN2 NOT LIKE '%[a-z]%'
        RETURN N'A senha precisa de uma letra minúscula.';

    IF @Senha COLLATE Latin1_General_BIN2 NOT LIKE '%[A-Z]%'
        RETURN N'A senha precisa de uma letra maiúscula.';

    IF @Senha COLLATE Latin1_General_BIN2 NOT LIKE '%[0-9]%'
        RETURN N'A senha precisa de um número.';

    IF @Senha COLLATE Latin1_General_BIN2 NOT LIKE '%[^A-Za-z0-9]%'
        RETURN N'A senha precisa de um caractere especial, como @ # $ ! ou %.';

    IF CHARINDEX(LOWER(@Nome), LOWER(@Senha)) > 0
        RETURN N'A senha não pode conter o nome de usuário.';

    RETURN NULL;
END;
GO