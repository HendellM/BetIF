# BetIF

Simulação fictícia de plataforma de apostas, feita em C# Windows Forms com SQL Server, para fins de diversão e conscientização. Nenhum dinheiro real é movimentado.

## O que instalar

1. Visual Studio com a carga de trabalho "Desenvolvimento para desktop com .NET". O projeto usa arquivo .slnx, então o Visual Studio precisa estar atualizado (2022 versão 17.13 ou mais nova).
2. SQL Server Express, instalação "Básica" (cria a instância SQLEXPRESS).
3. SQL Server Management Studio (SSMS).
4. Git.

## Baixar o projeto

    git clone https://github.com/HendellM/BetIF.git

Use uma pasta curta, como C:\dev, e evite pastas sincronizadas pelo OneDrive.

## Criar o banco de dados

1. Abra o SSMS e conecte em `localhost\SQLEXPRESS` com Autenticação do Windows (se pedir, marque "Confiar no certificado do servidor").
2. Abra e execute (F5), um por vez e nesta ordem, os arquivos da pasta `Database`:
   1. 01_Tabelas.sql
   2. 02_Views.sql
   3. 03_Functions.sql
   4. 04_Procedures.sql
   5. 05_DadosIniciais.sql
3. Conferir: `SELECT Id, Nome FROM Jogo;` deve listar Tigrinho (Id 1), ApostaEsportiva, CaraCoroa e VinteUm.

O 01_Tabelas.sql apaga e recria as tabelas. Só rode de novo se quiser zerar tudo.

## Abrir e rodar

1. Abra o arquivo .slnx no Visual Studio.
2. Botão direito na solução, "Restaurar Pacotes NuGet".
3. Menu Compilar, "Recompilar Solução".
4. F5.
5. Cadastre um usuário novo. Os usuários da outra máquina não vêm junto, porque o banco é local.

## Se a instância do SQL Server tiver outro nome

Na classe `Conexao`, troque `Server=localhost\SQLEXPRESS` pelo nome da sua instância. Exemplos: `Server=localhost;` (instância padrão) ou `Server=(localdb)\MSSQLLocalDB;`. O nome aparece na tela de conexão do SSMS.

## Problemas comuns

| Sintoma | O que fazer |
|---|---|
| "O designer não pôde ser mostrado" | Fechar as abas do designer, Compilar, Limpar Solução, Recompilar. Se persistir, fechar o Visual Studio e apagar as pastas bin, obj e .vs. |
| Erro de conexão ou "servidor não encontrado" | Abrir services.msc e iniciar o serviço "SQL Server (SQLEXPRESS)". Conferir o nome da instância. |
| "O jogo X não está cadastrado na tabela Jogo" | Executar o 05_DadosIniciais.sql. |
| Vídeos dos anúncios não tocam | Conferir se a pasta Resources\Videos foi copiada para bin\Debug. Windows edição "N" precisa do Media Feature Pack. |
| Risada não toca | O som precisa estar ligado no botão do jogo, e o arquivo é um WAV. |
| Erro de certificado no SQL | A string de conexão já usa TrustServerCertificate=True. Atualizar o pacote Microsoft.Data.SqlClient. |
