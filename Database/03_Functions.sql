USE IFSP_BET;
GO

CREATE OR ALTER FUNCTION fn_HashSenha (@Senha VARCHAR(30))
RETURNS VARBINARY(32)
AS
BEGIN
    RETURN HASHBYTES('SHA2_256', @Senha);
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

CREATE OR ALTER FUNCTION fn_TotalResultado (@UsuarioId INT)
RETURNS DECIMAL(12,2)
AS
BEGIN
    DECLARE @total DECIMAL(12,2);

    SELECT @total = ISNULL(SUM(Resultado), 0)
    FROM   Partida
    WHERE  UsuarioId = @UsuarioId;

    RETURN @total;
END;
GO

CREATE OR ALTER FUNCTION fn_TituloJogador (@Total DECIMAL(12,2))
RETURNS VARCHAR(30)
AS
BEGIN
    RETURN CASE
        WHEN @Total >= 100 THEN 'Lenda do Tigrinho'
        WHEN @Total > 0    THEN 'Sortudo de Plantão'
        WHEN @Total = 0    THEN 'Iniciante'
        WHEN @Total > -100 THEN 'Pé-Frio'
        ELSE                    'Doador Oficial da Casa'
    END;
END;
GO

CREATE OR ALTER FUNCTION fn_UltimasPartidas (@UsuarioId INT)
RETURNS TABLE
AS
RETURN
(
    SELECT TOP 10
           j.Nome AS Jogo,
           p.Aposta,
           p.Resultado,
           p.DataHora
    FROM   Partida p
    INNER JOIN Jogo j ON j.Id = p.JogoId
    WHERE  p.UsuarioId = @UsuarioId
    ORDER BY p.DataHora DESC, p.Id DESC
);
GO