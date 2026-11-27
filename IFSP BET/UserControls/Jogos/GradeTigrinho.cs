using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.ComponentModel;
using System.Diagnostics;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Windows.Forms;
using IFSP_BET.Jogos;

namespace IFSP_BET.UserControls.Jogos
{
    public class GradeTigrinho : Control
    {
        private enum EstadoRolo { Parado, Girando, Parando }

        private const int Colunas = 3;
        private const int Linhas = 3;


        private const float VelocidadeGiro = 14f;
        private const float VelocidadeParada = 7f;

  
        private static readonly int[] TempoParada = { 600, 950, 1300 };

        private static readonly int TotalSimbolos = Enum.GetValues(typeof(Simbolo)).Length;

        private readonly Random _rnd = new Random();
        private readonly Timer _timer = new Timer { Interval = 16 };
        private readonly Stopwatch _relogio = new Stopwatch();

        private readonly Simbolo[][] _faixa = new Simbolo[Colunas][];
        private readonly float[] _deslocamento = new float[Colunas];  
        private readonly EstadoRolo[] _estado = new EstadoRolo[Colunas];
        private readonly Queue<Simbolo>[] _fila = new Queue<Simbolo>[Colunas];
        private readonly int[] _faltam = new int[Colunas];

        private Simbolo[,] _final;
        private Action _aoTerminar;
        private long _ultimoMs;

        private readonly HashSet<Point> _destaques = new HashSet<Point>(); 
        private bool _jackpot;
        private float _fase;

        [Browsable(false), DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
        public Dictionary<Simbolo, Image> Imagens { get; set; }

        [Browsable(false), DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
        public bool Girando { get; private set; }
        [Browsable(false), DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
        public bool Turbo { get; set; }

        private float VelocidadeDeGiro
        {
            get { return Turbo ? VelocidadeGiro * 2.3f : VelocidadeGiro; }
        }

        private float VelocidadeDeParada
        {
            get { return Turbo ? VelocidadeParada * 3f : VelocidadeParada; }
        }

        private int TempoDeParada(int coluna)
        {
            return Turbo ? 130 + coluna * 110 : TempoParada[coluna];
        }

        public GradeTigrinho()
        {
            DoubleBuffered = true;
            SetStyle(ControlStyles.ResizeRedraw, true);
            BackColor = Color.FromArgb(40, 10, 60);
            Padding = new Padding(20);

            for (int c = 0; c < Colunas; c++)
            {
                _faixa[c] = new Simbolo[4];
                _fila[c] = new Queue<Simbolo>();
                for (int k = 0; k < 4; k++)
                    _faixa[c][k] = Sortear();
            }

            _timer.Tick += Timer_Tick;
        }

        private Simbolo Sortear()
        {
            return (Simbolo)_rnd.Next(TotalSimbolos);
        }

       
        public void Mostrar(Simbolo[,] grade)
        {
            for (int c = 0; c < Colunas; c++)
            {
                _faixa[c][0] = Sortear();
                for (int l = 0; l < Linhas; l++)
                    _faixa[c][l + 1] = grade[l, c];

                _deslocamento[c] = 0f;
                _estado[c] = EstadoRolo.Parado;
            }
            LimparDestaques();
        }

        // Gira e para exatamente na grade "final"; chama aoTerminar quando tudo parou
        public void Girar(Simbolo[,] final, Action aoTerminar)
        {
            if (Girando) return;

            _final = final;
            _aoTerminar = aoTerminar;
            LimparDestaques();

            for (int c = 0; c < Colunas; c++)
            {
                _estado[c] = EstadoRolo.Girando;
                _fila[c].Clear();
            }

            Girando = true;
            _relogio.Restart();
            _ultimoMs = 0;
            _timer.Start();
        }


        public void Destacar(IEnumerable<int[]> posicoes, bool jackpot)
        {
            _destaques.Clear();
            foreach (int[] p in posicoes)
                _destaques.Add(new Point(p[1], p[0]));

            _jackpot = jackpot;
            _fase = 0f;

            if (!_relogio.IsRunning) _relogio.Start();
            _ultimoMs = _relogio.ElapsedMilliseconds;
            _timer.Start();
        }

        public void LimparDestaques()
        {
            _destaques.Clear();
            Invalidate();
        }

        

        private void Timer_Tick(object sender, EventArgs e)
        {
            long agora = _relogio.ElapsedMilliseconds;
            float dt = (agora - _ultimoMs) / 1000f;
            _ultimoMs = agora;

            _fase += dt * 6f;  

            if (Girando)
                AvancarRolos(agora, dt);
            else if (_destaques.Count == 0)
                _timer.Stop();

            Invalidate();
        }

        private void AvancarRolos(long agora, float dt)
        {
            bool todosParados = true;

            for (int c = 0; c < Colunas; c++)
            {
                if (_estado[c] == EstadoRolo.Parado) continue;
                todosParados = false;

                if (_estado[c] == EstadoRolo.Girando && agora >= TempoDeParada(c))
                {
                    _estado[c] = EstadoRolo.Parando;

                    for (int l = Linhas - 1; l >= 0; l--)
                        _fila[c].Enqueue(_final[l, c]);

                    _faltam[c] = Linhas + 1;
                }

                float velocidade = _estado[c] == EstadoRolo.Parando ? VelocidadeDeParada : VelocidadeDeGiro;
                _deslocamento[c] += velocidade * dt;

                while (_deslocamento[c] >= 1f)
                {
                    _deslocamento[c] -= 1f;
                    Deslizar(c);

                    if (_estado[c] == EstadoRolo.Parando)
                    {
                        _faltam[c]--;
                        if (_faltam[c] == 0)
                        {
                            _deslocamento[c] = 0f;
                            _estado[c] = EstadoRolo.Parado;
                            break;
                        }
                    }
                }
            }

            if (todosParados)
                Terminar();
        }

        private void Deslizar(int c)
        {
            for (int k = 3; k > 0; k--)
                _faixa[c][k] = _faixa[c][k - 1];

            _faixa[c][0] = _fila[c].Count > 0 ? _fila[c].Dequeue() : Sortear();
        }

        private void Terminar()
        {
            Girando = false;
            Action acao = _aoTerminar;
            _aoTerminar = null;
            Invalidate();

            if (acao != null) acao();
        }

        

        protected override void OnPaint(PaintEventArgs e)
        {
            base.OnPaint(e);

            Graphics g = e.Graphics;
            g.SmoothingMode = SmoothingMode.AntiAlias;
            g.InterpolationMode = InterpolationMode.HighQualityBicubic;

            var area = new Rectangle(Padding.Left, Padding.Top,
                                     Width - Padding.Horizontal, Height - Padding.Vertical);
            if (Imagens == null || area.Width < 30 || area.Height < 30) return;

            float cw = area.Width / (float)Colunas;
            float ch = area.Height / (float)Linhas;

            for (int c = 0; c < Colunas; c++)
            {
                for (int l = 0; l < Linhas; l++)
                {
                    var casa = new RectangleF(area.Left + c * cw + 4, area.Top + l * ch + 4, cw - 8, ch - 8);
                    g.FillRectangle(Brushes.White, casa);
                }
            }


            g.SetClip(area);
            for (int c = 0; c < Colunas; c++)
            {
                for (int k = 0; k < 4; k++)
                {
                    if (!Girando && _destaques.Contains(new Point(c, k - 1))) continue;

                    float y = area.Top + (k - 1 + _deslocamento[c]) * ch;
                    DesenharSimbolo(g, _faixa[c][k], new RectangleF(area.Left + c * cw, y, cw, ch), 1f);
                }
            }
            g.ResetClip();

            
            if (Girando || _destaques.Count == 0) return;

            float pulso = 0.5f + 0.5f * (float)Math.Sin(_fase);  
            float escala = 1.05f + 0.15f * pulso;
            Color cor = _jackpot ? Color.OrangeRed : Color.Gold;

            foreach (Point p in _destaques)
                DesenharBrilho(g, CelulaDe(area, cw, ch, p), cor, pulso);

            foreach (Point p in _destaques)
                DesenharSimbolo(g, _faixa[p.X][p.Y + 1], CelulaDe(area, cw, ch, p), escala);

            foreach (Point p in _destaques)
                DesenharFaiscas(g, CelulaDe(area, cw, ch, p));
        }

        private static RectangleF CelulaDe(Rectangle area, float cw, float ch, Point p)
        {
            return new RectangleF(area.Left + p.X * cw, area.Top + p.Y * ch, cw, ch);
        }

        private void DesenharSimbolo(Graphics g, Simbolo s, RectangleF celula, float escala)
        {
            Image img;
            if (!Imagens.TryGetValue(s, out img)) return;

            float margem = Math.Min(celula.Width, celula.Height) * 0.08f;
            float caixaL = celula.Width - 2 * margem;
            float caixaA = celula.Height - 2 * margem;


            float f = Math.Min(caixaL / img.Width, caixaA / img.Height) * escala;
            float w = img.Width * f;
            float h = img.Height * f;

            g.DrawImage(img, celula.X + (celula.Width - w) / 2f, celula.Y + (celula.Height - h) / 2f, w, h);
        }

        private static void DesenharBrilho(Graphics g, RectangleF celula, Color cor, float pulso)
        {
            float crescer = celula.Width * (0.10f + 0.12f * pulso);
            RectangleF r = RectangleF.Inflate(celula, crescer, crescer);

            using (var caminho = new GraphicsPath())
            {
                caminho.AddEllipse(r);
                using (var pincel = new PathGradientBrush(caminho))
                {
                    pincel.CenterColor = Color.FromArgb(230, cor);
                    pincel.SurroundColors = new[] { Color.FromArgb(0, cor) };
                    g.FillPath(pincel, caminho);
                }
            }
        }

        private void DesenharFaiscas(Graphics g, RectangleF celula)
        {
            
            float[,] pos = { { 0.20f, 0.25f }, { 0.80f, 0.30f }, { 0.30f, 0.80f }, { 0.75f, 0.75f } };

            for (int i = 0; i < 4; i++)
            {
                float t = (float)Math.Sin(_fase * 1.7f + i * 1.6f);
                if (t <= 0f) continue;
                float tamanho = celula.Width * 0.09f * t;
                DesenharEstrela(g,
                                celula.X + celula.Width * pos[i, 0],
                                celula.Y + celula.Height * pos[i, 1],
                                tamanho);
            }
        }

        private static void DesenharEstrela(Graphics g, float x, float y, float s)
        {
            var pontos = new[]
            {
                new PointF(x, y - s),            new PointF(x + s * 0.25f, y - s * 0.25f),
                new PointF(x + s, y),            new PointF(x + s * 0.25f, y + s * 0.25f),
                new PointF(x, y + s),            new PointF(x - s * 0.25f, y + s * 0.25f),
                new PointF(x - s, y),            new PointF(x - s * 0.25f, y - s * 0.25f),
            };
            g.FillPolygon(Brushes.White, pontos);
        }

        protected override void Dispose(bool disposing)
        {
            if (disposing) _timer.Dispose();
            base.Dispose(disposing);
        }
    }
}
