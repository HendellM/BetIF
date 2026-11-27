using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Data;
using IFSP_BET.Models;
using Microsoft.Data.SqlClient;

namespace IFSP_BET.Data
{
    public static class UsuarioRepository
    {
        public static void Cadastrar(string nome, string senha, byte[] foto)
        {
            using (var con = Conexao.Criar())
            using (var cmd = new SqlCommand("usp_CadastrarUsuario", con))
            {
                cmd.CommandType = CommandType.StoredProcedure;
                cmd.Parameters.Add("@Nome", SqlDbType.VarChar, 20).Value = nome;
                cmd.Parameters.Add("@Senha", SqlDbType.VarChar, 30).Value = senha;
                cmd.Parameters.Add("@Foto", SqlDbType.VarBinary, -1).Value = foto;

                con.Open();
                cmd.ExecuteNonQuery();
            }
        }

        public static Usuario Login(string nome, string senha)
        {
            using (var con = Conexao.Criar())
            using (var cmd = new SqlCommand("usp_Login", con))
            {
                cmd.CommandType = CommandType.StoredProcedure;
                cmd.Parameters.Add("@Nome", SqlDbType.VarChar, 20).Value = nome;
                cmd.Parameters.Add("@Senha", SqlDbType.VarChar, 30).Value = senha;

                con.Open();
                using (var leitor = cmd.ExecuteReader())
                {
                    leitor.Read(); 
                    return new Usuario
                    {
                        Id = leitor.GetInt32(0),
                        Nome = leitor.GetString(1),
                        Saldo = leitor.GetDecimal(2),
                        Foto = ImagemUtil.ParaImagem(leitor.GetFieldValue<byte[]>(3))
                    };
                }
            }
        }

        public static DataTable RankingSaldo()
        {
            var tabela = new DataTable();

            using (var con = Conexao.Criar())
            using (var adaptador = new SqlDataAdapter(
                "SELECT Jogador, Saldo, Partidas FROM vw_RankingSaldo ORDER BY Saldo DESC, Jogador", con))
                adaptador.Fill(tabela);

            return tabela;
        }
    }
}