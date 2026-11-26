using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Drawing;
using IFSP_BET.Models;

namespace IFSP_BET.Services
{
    public static class Sessao
    {
        public static bool Logado { get; set; }
        public static int Id { get; set; }
        public static string Nome { get; set; }
        public static decimal Saldo { get; set; }
        public static Image Foto { get; set; }

        public static void Iniciar(Usuario u)
        {
            Logado = true;
            Id = u.Id;
            Nome = u.Nome;
            Saldo = u.Saldo;
            Foto = u.Foto;
        }
        public const decimal ApostaMinima = 1m;

        public static bool SemDinheiro
        {
            get { return Logado && Saldo < ApostaMinima; }
        }

        public static void Encerrar()
        {
            Logado = false;
            Id = 0;
            Nome = null;
            Saldo = 0;
            Foto = null;
        }
    }

}