using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Text;
using Microsoft.Data.SqlClient;
using System.Threading.Tasks;

namespace IFSP_BET.Data
{
    internal class PartidaRepository
    {
    
        public static decimal Registrar(int usuarioId, int jogoId, decimal aposta, decimal resultado)
        {
            using (var con = Conexao.Criar())
            using (var cmd = new SqlCommand("usp_RegistrarPartida", con))
            {
                cmd.CommandType = CommandType.StoredProcedure;
                cmd.Parameters.Add("@UsuarioId", SqlDbType.Int).Value = usuarioId;
                cmd.Parameters.Add("@JogoId", SqlDbType.Int).Value = jogoId;
                cmd.Parameters.Add(Dinheiro("@Aposta", aposta));
                cmd.Parameters.Add(Dinheiro("@Resultado", resultado));

                con.Open();
                return (decimal)cmd.ExecuteScalar();
            }
        }

        private static SqlParameter Dinheiro(string nome, decimal valor)
        {
            return new SqlParameter(nome, SqlDbType.Decimal)
            {
                Precision = 12,
                Scale = 2,
                Value = valor
            };
        }

        public static int IdDoJogo(string nome)
        {
            using (var con = Conexao.Criar())
            using (var cmd = new SqlCommand("SELECT Id FROM Jogo WHERE Nome = @Nome", con))
            {
                cmd.Parameters.Add("@Nome", SqlDbType.VarChar, 30).Value = nome;

                con.Open();
                object resultado = cmd.ExecuteScalar();
                return resultado == null ? 0 : (int)resultado;
            }
        }
    }
}
