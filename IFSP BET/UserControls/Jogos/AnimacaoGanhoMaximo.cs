using System;
using System.ComponentModel;
using System.Diagnostics;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Windows.Forms;

namespace IFSP_BET.UserControls.Jogos
{
    public class AnimacaoGanhoMaximo : Control
    {
        private const int TotalMoedas = 70;
        private const float FimContagem = 4.2f;
        private const float DuracaoTotal = 9f;

        private sealed class Moeda
        {
            public float X;
            public float Y;
            public float Velocidade;
            public float Tamanho;
            public float Fase;
            public float Giro;
        }

        private static readonly FontFamily Familia = CriarFamilia();

        private readonly Timer _timer = new Timer { Interval = 16 };
        private readonly Stopwatch _relogio = new Stopwatch();
        private readonly Random _rnd = new Random();
        private readonly Moeda[] _moedas = new Moeda[TotalMoedas];

        private decimal _premio;
        private float _t;
        private long _ultimoMs;

        public event EventHandler Concluida;

        [Browsable(false), DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
        public Image Imagem { get; set; }

        public AnimacaoGanhoMaximo()
        {
            DoubleBuffered = true;
            SetStyle(ControlStyles.ResizeRedraw, true);
            Cursor = Cursors.Hand;
            _timer.Tick += Timer_Tick;
        }

        private static FontFamily CriarFamilia()
        {
            try
            {
                return new FontFamily("Arial Black");
            }
            catch (ArgumentException)
            {
                return FontFamily.GenericSansSerif;
            }
        }

        public void Iniciar(decimal premio)
        {
            _premio = premio;
            _t = 0f;

            for (int i = 0; i < TotalMoedas; i++)
                _moedas[i] = NovaMoeda(true);

            _relogio.Restart();
            _ultimoMs = 0;
            _timer.Start();
        }

        private Moeda NovaMoeda(bool inicial)
        {
            float tamanho = 22f + (float)_rnd.NextDouble() * 26f;

            return new Moeda
            {
                X = (float)_rnd.NextDouble(),
                Y = inicial ? -(float)_rnd.NextDouble() * Height * 1.2f : -tamanho,
                Velocidade = Height * (0.30f + (float)_rnd.NextDouble() * 0.5f),
                Tamanho = tamanho,
                Fase = (float)(_rnd.NextDouble() * Math.PI * 2),
                Giro = 4f + (float)_rnd.NextDouble() * 5f
            };
        }

        private void Timer_Tick(object sender, EventArgs e)
        {
            long agora = _relogio.ElapsedMilliseconds;
            float dt = (agora - _ultimoMs) / 1000f;
            _ultimoMs = agora;
            _t += dt;

            for (int i = 0; i < _moedas.Length; i++)
            {
                Moeda m = _moedas[i];
                m.Y += m.Velocidade * dt;

                if (m.Y > Height + m.Tamanho)
                    _moedas[i] = NovaMoeda(false);
            }

            if (_t >= DuracaoTotal)
            {
                Fechar();
                return;
            }

            Invalidate();
        }

        private void Fechar()
        {
            _timer.Stop();
            Visible = false;

            EventHandler evento = Concluida;
            if (evento != null)
                evento(this, EventArgs.Empty);
        }

        protected override void OnMouseDown(MouseEventArgs e)
        {
            base.OnMouseDown(e);

            if (!_timer.Enabled) return;

            if (_t < FimContagem)
                _t = FimContagem;
            else
                Fechar();
        }

        protected override void OnPaint(PaintEventArgs e)
        {
            Graphics g = e.Graphics;
            g.SmoothingMode = SmoothingMode.AntiAlias;
            g.InterpolationMode = InterpolationMode.HighQualityBicubic;

            float w = Width;
            float h = Height;
            if (w < 50f || h < 50f) return;

            DesenharFundo(g, w, h);
            DesenharRaios(g, w, h);
            DesenharMoedas(g);
            DesenharImagem(g, w, h);
            DesenharTextos(g, w, h);
            DesenharClarao(g, w, h);
        }

        private static void DesenharFundo(Graphics g, float w, float h)
        {
            g.Clear(Color.FromArgb(25, 0, 12));

            float raio = Math.Max(w, h);
            using (var caminho = new GraphicsPath())
            {
                caminho.AddEllipse(w / 2f - raio, h / 2f - raio, raio * 2f, raio * 2f);
                using (var pincel = new PathGradientBrush(caminho))
                {
                    pincel.CenterColor = Color.FromArgb(170, 20, 20);
                    pincel.SurroundColors = new[] { Color.FromArgb(25, 0, 12) };
                    pincel.CenterPoint = new PointF(w / 2f, h / 2f);
                    g.FillRectangle(pincel, 0f, 0f, w, h);
                }
            }
        }

        private void DesenharRaios(Graphics g, float w, float h)
        {
            const int Raios = 16;

            float cx = w / 2f;
            float cy = h * 0.46f;
            float alcance = (float)Math.Sqrt(w * w + h * h);
            float rotacao = _t * 18f;
            float passo = 360f / Raios;
            int alfa = (int)(70f * Math.Min(1f, _t / 0.6f));

            using (var pincel = new SolidBrush(Color.FromArgb(alfa, 255, 200, 40)))
            {
                for (int i = 0; i < Raios; i++)
                {
                    float a1 = (rotacao + i * passo) * (float)Math.PI / 180f;
                    float a2 = (rotacao + i * passo + passo / 2f) * (float)Math.PI / 180f;

                    var pontos = new[]
                    {
                        new PointF(cx, cy),
                        new PointF(cx + alcance * (float)Math.Cos(a1), cy + alcance * (float)Math.Sin(a1)),
                        new PointF(cx + alcance * (float)Math.Cos(a2), cy + alcance * (float)Math.Sin(a2))
                    };
                    g.FillPolygon(pincel, pontos);
                }
            }
        }

        private void DesenharMoedas(Graphics g)
        {
            using (var ouro = new SolidBrush(Color.Gold))
            using (var brilho = new SolidBrush(Color.FromArgb(255, 255, 230, 120)))
            using (var borda = new Pen(Color.FromArgb(255, 184, 134, 11), 2f))
            {
                foreach (Moeda m in _moedas)
                {
                    float largura = m.Tamanho * Math.Abs((float)Math.Cos(m.Fase + _t * m.Giro));
                    if (largura < 2f) largura = 2f;

                    float x = m.X * Width;
                    var r = new RectangleF(x - largura / 2f, m.Y - m.Tamanho / 2f, largura, m.Tamanho);

                    g.FillEllipse(ouro, r);
                    g.DrawEllipse(borda, r);

                    if (largura > 8f)
                    {
                        RectangleF interno = RectangleF.Inflate(r, -largura * 0.22f, -m.Tamanho * 0.22f);
                        g.FillEllipse(brilho, interno);
                    }
                }
            }
        }

        private void DesenharImagem(Graphics g, float w, float h)
        {
            if (Imagem == null) return;

            float entrada = Math.Min(1f, _t / 0.6f);
            float pulso = 1f + 0.06f * (float)Math.Sin(_t * 5f);
            float alturaMax = h * 0.36f * EaseOutBack(entrada) * pulso;

            float f = Math.Min(alturaMax / Imagem.Height, (w * 0.5f) / Imagem.Width);
            float iw = Imagem.Width * f;
            float ih = Imagem.Height * f;
            if (iw < 1f || ih < 1f) return;

            g.DrawImage(Imagem, w / 2f - iw / 2f, h * 0.46f - ih / 2f, iw, ih);
        }

        private void DesenharTextos(Graphics g, float w, float h)
        {
            float entrada = Math.Min(1f, _t / 0.5f);
            float escalaTitulo = EaseOutBack(entrada) * (1f + 0.03f * (float)Math.Sin(_t * 6f));
            float baseTitulo = Math.Min(h * 0.11f, w * 0.062f);

            DesenharTextoContornado(g, "GANHO MÁXIMO!",
                                    new RectangleF(0f, h * 0.04f, w, h * 0.18f),
                                    baseTitulo * escalaTitulo);

            float progresso = Math.Max(0f, Math.Min(1f, (_t - 0.8f) / (FimContagem - 0.8f)));
            float suave = 1f - (float)Math.Pow(1f - progresso, 3);
            decimal valor = Math.Round(_premio * (decimal)suave, 2);

            DesenharTextoContornado(g, valor.ToString("C"),
                                    new RectangleF(0f, h * 0.68f, w, h * 0.16f),
                                    Math.Min(h * 0.095f, w * 0.07f));

            if (_t < FimContagem) return;

            int alfa = (int)(160f + 95f * Math.Sin(_t * 4f));
            using (var fonte = new Font(Familia, h * 0.03f, FontStyle.Regular, GraphicsUnit.Pixel))
            using (var pincel = new SolidBrush(Color.FromArgb(alfa, 255, 255, 255)))
            using (var formato = new StringFormat { Alignment = StringAlignment.Center, LineAlignment = StringAlignment.Center })
            {
                g.DrawString("Clique para continuar", fonte, pincel,
                             new RectangleF(0f, h * 0.88f, w, h * 0.08f), formato);
            }
        }

        private static void DesenharTextoContornado(Graphics g, string texto, RectangleF area, float tamanho)
        {
            if (tamanho < 4f) return;

            using (var formato = new StringFormat(StringFormat.GenericTypographic))
            {
                formato.Alignment = StringAlignment.Center;
                formato.LineAlignment = StringAlignment.Center;
                formato.FormatFlags = StringFormatFlags.NoWrap | StringFormatFlags.NoClip;
                formato.Trimming = StringTrimming.None;

                float ajustado = tamanho;
                using (var medida = new GraphicsPath())
                {
                    medida.AddString(texto, Familia, (int)FontStyle.Regular, tamanho, area, formato);
                    RectangleF limites = medida.GetBounds();
                    float largura = area.Width * 0.94f;

                    if (limites.Width > largura)
                        ajustado = tamanho * largura / limites.Width;
                }

                using (var caminho = new GraphicsPath())
                {
                    caminho.AddString(texto, Familia, (int)FontStyle.Regular, ajustado, area, formato);

                    using (var contorno = new Pen(Color.FromArgb(120, 20, 0), Math.Max(3f, ajustado * 0.12f)))
                    using (var preenchimento = new LinearGradientBrush(area, Color.FromArgb(255, 250, 160), Color.FromArgb(255, 150, 0), 90f))
                    {
                        contorno.LineJoin = LineJoin.Round;
                        g.DrawPath(contorno, caminho);
                        g.FillPath(preenchimento, caminho);
                    }
                }
            }
        }
        private void DesenharClarao(Graphics g, float w, float h)
        {
            if (_t >= 0.4f) return;

            int alfa = (int)(255f * (1f - _t / 0.4f));
            using (var pincel = new SolidBrush(Color.FromArgb(alfa, 255, 255, 255)))
                g.FillRectangle(pincel, 0f, 0f, w, h);
        }

        private static float EaseOutBack(float x)
        {
            const float c1 = 1.70158f;
            const float c3 = c1 + 1f;
            float p = x - 1f;
            return 1f + c3 * p * p * p + c1 * p * p;
        }

        protected override void Dispose(bool disposing)
        {
            if (disposing) _timer.Dispose();
            base.Dispose(disposing);
        }
    }
}