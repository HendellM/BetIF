using System;
using System.Collections.Generic;
using System.Linq;

namespace IFSP_BET.Jogos
{
    public enum Simbolo { Xibungo, Aguia, Ioio, Stalin, Loxodontus, Trick }

    public class LinhaPremiada
    {
        public int Linha { get; set; }
        public Simbolo Simbolo { get; set; }
        public decimal Premio { get; set; }
        public bool Jackpot { get; set; }
    }

    public class ResultadoGiro
    {
        public Simbolo[,] Grade { get; set; }
        public List<LinhaPremiada> Premiadas { get; set; }
        public decimal PremioTotal { get; set; }
        public bool Jackpot { get; set; }
    }

    public static class MotorTigrinho
    {
        private static readonly int[] Pesos = { 6, 10, 14, 20, 24, 26 };
        private static readonly decimal[] Multiplicadores = { 150m, 10m, 5m, 2.5m, 1m, 0.5m };
        private const double ChanceDeLiberarPremio = 0.51;

        private static readonly int TotalPesos = Pesos.Sum();
        private static readonly Random Rnd = new Random();

        public static bool ForcarGanhoMaximo { get; set; }

        public static readonly int[][][] Linhas =
        {
            new[] { new[] {0,0}, new[] {0,1}, new[] {0,2} },
            new[] { new[] {1,0}, new[] {1,1}, new[] {1,2} },
            new[] { new[] {2,0}, new[] {2,1}, new[] {2,2} },
            new[] { new[] {0,0}, new[] {1,0}, new[] {2,0} },
            new[] { new[] {0,1}, new[] {1,1}, new[] {2,1} },
            new[] { new[] {0,2}, new[] {1,2}, new[] {2,2} },
            new[] { new[] {0,0}, new[] {1,1}, new[] {2,2} },
            new[] { new[] {2,0}, new[] {1,1}, new[] {0,2} },
        };

        public static readonly string[] NomesLinhas =
        {
            "Topo", "Meio", "Base",
            "Coluna esquerda", "Coluna central", "Coluna direita",
            "Diagonal descendo", "Diagonal subindo"
        };

        private static Simbolo SortearSimbolo()
        {
            int sorteado = Rnd.Next(TotalPesos);
            int acumulado = 0;

            for (int i = 0; i < Pesos.Length; i++)
            {
                acumulado += Pesos[i];
                if (sorteado < acumulado)
                    return (Simbolo)i;
            }
            return Simbolo.Trick;
        }

        private static Simbolo[,] SortearGrade()
        {
            var grade = new Simbolo[3, 3];
            for (int l = 0; l < 3; l++)
                for (int c = 0; c < 3; c++)
                    grade[l, c] = SortearSimbolo();

            return grade;
        }

        public static ResultadoGiro Girar(decimal aposta)
        {
            if (ForcarGanhoMaximo)
            {
                ForcarGanhoMaximo = false;
                Simbolo[,] forcada = SortearGrade();
                for (int c = 0; c < 3; c++)
                    forcada[1, c] = Simbolo.Xibungo;

                return Avaliar(forcada, aposta);
            }

            ResultadoGiro r = Avaliar(SortearGrade(), aposta);

            if (r.Premiadas.Count > 0 && !r.Jackpot && Rnd.NextDouble() > ChanceDeLiberarPremio)
            {
                do
                {
                    r = Avaliar(SortearGrade(), aposta);
                }
                while (r.Premiadas.Count > 0);
            }

            return r;
        }

        public static ResultadoGiro Avaliar(Simbolo[,] grade, decimal aposta)
        {
            var resultado = new ResultadoGiro
            {
                Grade = grade,
                Premiadas = new List<LinhaPremiada>()
            };

            for (int i = 0; i < Linhas.Length; i++)
            {
                var normais = new HashSet<Simbolo>();
                foreach (int[] pos in Linhas[i])
                {
                    Simbolo s = grade[pos[0], pos[1]];
                    if (s != Simbolo.Xibungo)
                        normais.Add(s);
                }

                if (normais.Count > 1) continue;

                Simbolo pago = normais.Count == 0 ? Simbolo.Xibungo : normais.First();
                decimal premio = Math.Round(aposta * Multiplicadores[(int)pago], 2);

                resultado.Premiadas.Add(new LinhaPremiada
                {
                    Linha = i,
                    Simbolo = pago,
                    Premio = premio,
                    Jackpot = pago == Simbolo.Xibungo
                });
                resultado.PremioTotal += premio;

                if (pago == Simbolo.Xibungo)
                    resultado.Jackpot = true;
            }

            return resultado;
        }

        public static string Simular(int giros)
        {
            decimal pago = 0;
            int premiados = 0, jackpots = 0;

            for (int i = 0; i < giros; i++)
            {
                ResultadoGiro r = Girar(1m);
                pago += r.PremioTotal;
                if (r.PremioTotal > 0) premiados++;
                if (r.Jackpot) jackpots++;
            }

            return string.Format("Retorno: {0:P1}\nGiros premiados: {1:P1}\nGanho máximo: {2}",
                                 pago / giros,
                                 (decimal)premiados / giros,
                                 jackpots == 0 ? "nenhum nesta amostra"
                                               : "1 a cada " + (giros / jackpots) + " giros");
        }
    }
}