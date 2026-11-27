USE IFSP_BET;
GO

-- Quem mais ganhou
CREATE OR ALTER VIEW vw_RankingGanhos AS
SELECT TOP 10
       u.Nome            AS Jogador,
       COUNT(p.Id)       AS Partidas,
       SUM(p.Resultado)  AS TotalGanho
FROM   Usuario u
INNER JOIN Partida p ON p.UsuarioId = u.Id
GROUP BY u.Id, u.Nome
HAVING SUM(p.Resultado) > 0
ORDER BY TotalGanho DESC;
GO

-- Quem mais perdeu
CREATE OR ALTER VIEW vw_RankingPerdas AS
SELECT TOP 10
       u.Nome            AS Jogador,
       COUNT(p.Id)       AS Partidas,
       -SUM(p.Resultado) AS TotalPerdido
FROM   Usuario u
INNER JOIN Partida p ON p.UsuarioId = u.Id
GROUP BY u.Id, u.Nome
HAVING SUM(p.Resultado) < 0
ORDER BY TotalPerdido DESC;
GO

-- Histórico detalhado (junta três tabelas)
CREATE OR ALTER VIEW vw_HistoricoPartidas AS
SELECT p.Id,
       u.Nome AS Jogador,
       j.Nome AS Jogo,
       p.Aposta,
       p.Resultado,
       p.DataHora
FROM   Partida p
INNER JOIN Usuario u ON u.Id = p.UsuarioId
INNER JOIN Jogo    j ON j.Id = p.JogoId;
GO

USE IFSP_BET;
GO

CREATE OR ALTER VIEW vw_RankingSaldo AS
SELECT TOP 10
       u.Nome         AS Jogador,
       u.Saldo        AS Saldo,
       COUNT(p.Id)    AS Partidas
FROM   Usuario u
LEFT JOIN Partida p ON p.UsuarioId = u.Id
GROUP BY u.Id, u.Nome, u.Saldo, u.DataCadastro
ORDER BY u.Saldo DESC, u.DataCadastro;
GO