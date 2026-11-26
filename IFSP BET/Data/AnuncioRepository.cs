using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Data;
using Microsoft.Data.SqlClient;

namespace IFSP_BET.Data
{
    public static class AnuncioRepository
    {
        public static decimal Creditar(int usuarioId, decimal valor)
        {
            using (var con = Conexao.Criar())
            using (var cmd = new SqlCommand("usp_CreditarAnuncio", con))
            {
                cmd.CommandType = CommandType.StoredProcedure;
                cmd.Parameters.Add("@UsuarioId", SqlDbType.Int).Value = usuarioId;
                cmd.Parameters.Add(new SqlParameter("@Valor", SqlDbType.Decimal)
                {
                    Precision = 12,
                    Scale = 2,
                    Value = valor
                });

                con.Open();
                return (decimal)cmd.ExecuteScalar();
            }
        }
    }
}
