USE IFSP_BET;
GO

CREATE OR ALTER VIEW vw_RankingSaldo AS
SELECT TOP 10
       u.Nome      AS Jogador,
       u.Saldo     AS Saldo,
       COUNT(p.Id) AS Partidas
FROM   Usuario u
LEFT JOIN Partida p ON p.UsuarioId = u.Id
GROUP BY u.Id, u.Nome, u.Saldo, u.DataCadastro
ORDER BY u.Saldo DESC, u.DataCadastro;
GO