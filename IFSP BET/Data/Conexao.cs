using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Microsoft.Data.SqlClient;

namespace IFSP_BET.Data
{
    public static class Conexao
    {
        private const string Texto =
            @"Server=localhost\SQLEXPRESS;Database=IFSP_BET;" +
            "Trusted_Connection=True;TrustServerCertificate=True;";

        public static SqlConnection Criar()
        {
            return new SqlConnection(Texto);
        }

        public static string MensagemDeErro(SqlException ex)
        {
            if (ex.Number >= 50000)
                return ex.Message;

            return "Não foi possível acessar o banco de dados.\n" +
                   "Verifique se o SQL Server está em execução.";
        }
    }
}