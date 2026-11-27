using IFSP_BET.Data;
using IFSP_BET.Properties;
using IFSP_BET.Services;
using Microsoft.Data.SqlClient;
using System;
using System.Diagnostics;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Windows.Forms;

namespace IFSP_BET.UserControls.Jogos
{
    public class UCAviator : UserControl
    {
        private const string NomeDoJogo = "Aviator";
        private const double Margem = 0.07;
        private const double MaximoDoVoo = 1000.0;
        private const int AlturaLogo = 67;

        private enum Fase { Parado, Voando, Explodindo }

        public event EventHandler Voltar;

        private static readonly Random Rnd = new Random();

        private static readonly Color VerdeBarra = Color.FromArgb(190,22, 26);
        private static readonly Color VerdeBotao = Color.FromArgb(4, 84, 62);
        private static readonly Color Laranja = Color.FromArgb(214, 112, 0);

        private readonly Timer _timer = new Timer { Interval = 16 };
        private readonly Stopwatch _relogio = new Stopwatch();

        private readonly Panel pnlTopo = new Panel();
        private readonly Panel pnlLogo = new Panel();
        private readonly PictureBox picLogo = new PictureBox();
        private readonly Label lblTitulo = CriarRotulo(20f, ContentAlignment.MiddleLeft, Color.White);
        private readonly Label lblSaldo = CriarRotulo(11f, ContentAlignment.MiddleRight, Color.White);
        private readonly AreaVoo _voo = new AreaVoo { Dock = DockStyle.Fill };
        private readonly Label lblMensagem = CriarRotulo(10.5f, ContentAlignment.MiddleCenter, Color.Black);
        private readonly Panel pnlRodape = new Panel();
        private readonly Label lblValor = CriarRotulo(10f, ContentAlignment.MiddleCenter, Color.White);
        private readonly Label lblSaque = CriarRotulo(10.5f, ContentAlignment.MiddleCenter, Color.White);
        private readonly NumericUpDown nudValor = new NumericUpDown();
        private readonly Button btnVoltar = CriarBotao("Voltar", false);
        private readonly Button btnAcao = CriarBotao("APOSTAR", true);

        private Fase _fase = Fase.Parado;
        private decimal _aposta;
        private double _ponto;
        private int _jogoId;

        public UCAviator()
        {
            DoubleBuffered = true;
            BackColor = Color.White;

            MontarInterface();

            _timer.Tick += Timer_Tick;
            Load += UCAviator_Load;
        }

        private static Font Fonte(float pontos)
        {
            return new Font("Segoe UI", pontos, FontStyle.Bold, GraphicsUnit.Point);
        }

        private static Label CriarRotulo(float pontos, ContentAlignment alinhamento, Color cor)
        {
            return new Label
            {
                AutoSize = false,
                Font = Fonte(pontos),
                ForeColor = cor,
                TextAlign = alinhamento,
                BackColor = Color.Transparent
            };
        }

        private static Button CriarBotao(string texto, bool principal)
        {
            var botao = new Button
            {
                Text = texto,
                Dock = DockStyle.Fill,
                Margin = new Padding(4),
                FlatStyle = FlatStyle.Flat,
                Font = Fonte(12f),
                Cursor = Cursors.Hand,
                ForeColor = Color.White,
                BackColor = principal ? VerdeBotao : VerdeBarra
            };
            botao.FlatAppearance.BorderColor = Color.White;
            botao.FlatAppearance.BorderSize = 2;
            botao.FlatAppearance.MouseOverBackColor = principal ? Color.FromArgb(3, 104, 77) : Color.FromArgb(20, 148, 115);
            botao.FlatAppearance.MouseDownBackColor = principal ? Color.FromArgb(2, 66, 49) : Color.FromArgb(3, 104, 77);
            return botao;
        }

        private static Image CarregarImagem(string nome)
        {
            if (string.IsNullOrEmpty(nome)) return null;
            return Resources.ResourceManager.GetObject(nome) as Image;
        }

        private void MontarInterface()
        {
            Image logo = CarregarImagem("aviator_logo");

            lblTitulo.Text = "IFBetão";
            lblTitulo.Dock = DockStyle.Left;
            lblTitulo.Width = 200;
            lblTitulo.Padding = new Padding(12, 0, 0, 0);
            lblTitulo.Visible = logo == null;

            picLogo.Dock = DockStyle.Fill;
            picLogo.SizeMode = PictureBoxSizeMode.Zoom;
            picLogo.BackColor = VerdeBarra;
            picLogo.Image = logo;

            pnlLogo.Dock = DockStyle.Left;
            pnlLogo.Padding = new Padding(10, 4, 6, 4);
            pnlLogo.BackColor = VerdeBarra;
            pnlLogo.Visible = logo != null;
            pnlLogo.Controls.Add(picLogo);

            if (logo != null)
            {
                int largura = (int)Math.Round(AlturaLogo * (double)logo.Width / logo.Height);
                pnlLogo.Width = Math.Min(largura, 300) + 16;
            }

            lblSaldo.Dock = DockStyle.Fill;
            lblSaldo.Padding = new Padding(0, 0, 12, 0);

            pnlTopo.Dock = DockStyle.Top;
            pnlTopo.Height = 64;
            pnlTopo.BackColor = VerdeBarra;
            pnlTopo.Controls.Add(lblSaldo);
            pnlTopo.Controls.Add(pnlLogo);
            pnlTopo.Controls.Add(lblTitulo);

            lblValor.Text = "Valor (R$)";
            lblSaque.Text = "Saque: " + 0m.ToString("C");

            nudValor.DecimalPlaces = 0;
            nudValor.Minimum = Sessao.ApostaMinima;
            nudValor.Maximum = 1000;
            nudValor.Value = Math.Max(nudValor.Minimum, 5m);
            nudValor.Font = Fonte(13f);
            nudValor.TextAlign = HorizontalAlignment.Center;
            nudValor.BackColor = Color.White;
            nudValor.ForeColor = Color.Black;
            nudValor.Anchor = AnchorStyles.Left | AnchorStyles.Right;
            nudValor.Margin = new Padding(6, 0, 6, 0);

            btnVoltar.Click += (s, e) => Voltar?.Invoke(this, EventArgs.Empty);
            btnAcao.Click += btnAcao_Click;

            var tabela = new TableLayoutPanel
            {
                Dock = DockStyle.Fill,
                ColumnCount = 3,
                RowCount = 2,
                Padding = new Padding(6),
                BackColor = VerdeBarra
            };
            tabela.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 25f));
            tabela.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 25f));
            tabela.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 50f));
            tabela.RowStyles.Add(new RowStyle(SizeType.Absolute, 46f));
            tabela.RowStyles.Add(new RowStyle(SizeType.Absolute, 60f));

            lblValor.Dock = DockStyle.Fill;
            lblSaque.Dock = DockStyle.Fill;

            tabela.Controls.Add(lblValor, 0, 0);
            tabela.Controls.Add(nudValor, 1, 0);
            tabela.Controls.Add(lblSaque, 2, 0);
            tabela.Controls.Add(btnVoltar, 0, 1);
            tabela.Controls.Add(btnAcao, 1, 1);
            tabela.SetColumnSpan(btnAcao, 2);

            pnlRodape.Dock = DockStyle.Bottom;
            pnlRodape.Height = 128;
            pnlRodape.BackColor = VerdeBarra;
            pnlRodape.Controls.Add(tabela);

            lblMensagem.Dock = DockStyle.Bottom;
            lblMensagem.Height = 46;

            _voo.Aviao = CarregarImagem("aviao");

            Controls.Add(_voo);
            Controls.Add(lblMensagem);
            Controls.Add(pnlRodape);
            Controls.Add(pnlTopo);
        }

        private void UCAviator_Load(object sender, EventArgs e)
        {
            try
            {
                _jogoId = PartidaRepository.IdDoJogo(NomeDoJogo);
            }
            catch (SqlException ex)
            {
                MessageBox.Show(Conexao.MensagemDeErro(ex), "Erro",
                                MessageBoxButtons.OK, MessageBoxIcon.Error);
            }

            AtualizarSaldo();
            lblMensagem.Text = Sessao.SemDinheiro
                ? "Sem dinheiro! Volte ao menu e assista um anúncio."
                : "Defina o valor e aposte. Saque antes que o avião exploda!";
            AtualizarControles();
        }

        private void AtualizarSaldo()
        {
            lblSaldo.Text = "Saldo: " + Sessao.Saldo.ToString("C");

            nudValor.Maximum = Math.Max(nudValor.Minimum, Math.Min(1000m, Math.Floor(Sessao.Saldo)));
            if (nudValor.Value > nudValor.Maximum)
                nudValor.Value = nudValor.Maximum;
        }

        private void AtualizarControles()
        {
            bool voando = _fase == Fase.Voando;
            bool parado = _fase == Fase.Parado;
            bool semDinheiro = Sessao.SemDinheiro;

            nudValor.Enabled = parado && !semDinheiro;
            btnVoltar.Enabled = parado;
            btnAcao.Enabled = voando || (parado && !semDinheiro);

            if (voando)
            {
                btnAcao.Text = "SACAR";
                btnAcao.BackColor = Laranja;
                btnAcao.FlatAppearance.MouseOverBackColor = Color.FromArgb(235, 130, 10);
                btnAcao.FlatAppearance.MouseDownBackColor = Color.FromArgb(170, 90, 0);
            }
            else
            {
                btnAcao.Text = "APOSTAR";
                btnAcao.BackColor = VerdeBotao;
                btnAcao.FlatAppearance.MouseOverBackColor = Color.FromArgb(3, 104, 77);
                btnAcao.FlatAppearance.MouseDownBackColor = Color.FromArgb(2, 66, 49);
            }
        }

        private void AvisarSemDinheiro()
        {
            if (!Sessao.SemDinheiro) return;

            BeginInvoke(new Action(() =>
                MessageBox.Show("Acabou o seu dinheiro! Volte ao menu e assista um anúncio para ganhar mais.",
                                "Sem dinheiro", MessageBoxButtons.OK, MessageBoxIcon.Information)));
        }

        private static double SortearPonto()
        {
            double u = Rnd.NextDouble();
            double ponto = (1.0 - Margem) / (1.0 - u);
            ponto = Math.Floor(ponto * 100.0) / 100.0;
            return Math.Max(1.0, Math.Min(MaximoDoVoo, ponto));
        }

        private void btnAcao_Click(object sender, EventArgs e)
        {
            if (_fase == Fase.Parado)
                Iniciar();
            else if (_fase == Fase.Voando)
                Sacar();
        }

        private void Iniciar()
        {
            if (_jogoId == 0)
            {
                MessageBox.Show("O jogo " + NomeDoJogo + " não está cadastrado na tabela Jogo.", "Erro",
                                MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            decimal aposta = nudValor.Value;
            if (aposta > Sessao.Saldo)
            {
                MessageBox.Show("Saldo insuficiente para essa aposta.", "Atenção",
                                MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            _aposta = aposta;
            _ponto = SortearPonto();

            lblSaldo.Text = "Saldo: " + (Sessao.Saldo - _aposta).ToString("C");
            lblSaque.Text = "Saque: " + _aposta.ToString("C");
            lblMensagem.Text = "O avião decolou! Saque antes que ele exploda.";

            _voo.Reiniciar();
            _fase = Fase.Voando;
            AtualizarControles();

            _relogio.Restart();
            _timer.Start();
        }

        private void Sacar()
        {
            double t = _relogio.ElapsedMilliseconds / 1000.0;
            double m = ParametrosAviator.MultiplicadorEm(t);

            if (m >= _ponto)
                Finalizar(false, _ponto);
            else
                Finalizar(true, m);
        }

        private void Timer_Tick(object sender, EventArgs e)
        {
            if (_fase == Fase.Explodindo)
            {
                _voo.Invalidate();

                if (_voo.ExplosaoTerminou)
                {
                    _timer.Stop();
                    _fase = Fase.Parado;
                    AtualizarControles();
                    AvisarSemDinheiro();
                }
                return;
            }

            double t = _relogio.ElapsedMilliseconds / 1000.0;
            double m = ParametrosAviator.MultiplicadorEm(t);

            if (m >= _ponto)
            {
                Finalizar(false, _ponto);
                return;
            }

            _voo.Atualizar(t, m);
            lblSaque.Text = "Saque: " + Math.Round(_aposta * (decimal)m, 2).ToString("C");
        }

        private void Finalizar(bool sacou, double multiplicador)
        {
            _timer.Stop();

            decimal premio = sacou ? Math.Round(_aposta * (decimal)multiplicador, 2) : 0m;

            try
            {
                Sessao.Saldo = PartidaRepository.Registrar(Sessao.Id, _jogoId, _aposta, premio - _aposta);
            }
            catch (SqlException ex)
            {
                MessageBox.Show(Conexao.MensagemDeErro(ex), "Erro",
                                MessageBoxButtons.OK, MessageBoxIcon.Error);
                _fase = Fase.Parado;
                _voo.Reiniciar();
                AtualizarSaldo();
                AtualizarControles();
                return;
            }

            AtualizarSaldo();
            lblSaque.Text = "Saque: " + premio.ToString("C");

            if (sacou)
            {
                _fase = Fase.Parado;
                _voo.Sacar(multiplicador);
                lblMensagem.Text = "Você sacou em " + multiplicador.ToString("0.00") + "x e ganhou "
                                 + premio.ToString("C") + ". O avião explodiria em "
                                 + _ponto.ToString("0.00") + "x.";
                AtualizarControles();
                AvisarSemDinheiro();
                return;
            }

            _fase = Fase.Explodindo;
            _voo.Explodir(multiplicador);
            lblMensagem.Text = "O avião explodiu em " + multiplicador.ToString("0.00")
                             + "x! Você perdeu " + _aposta.ToString("C") + ".";
            AtualizarControles();
            _timer.Start();
        }

        protected override void Dispose(bool disposing)
        {
            if (disposing) _timer.Dispose();
            base.Dispose(disposing);
        }
    }

    internal enum EstadoVoo { Parado, Voando, Sacou, Explodiu }

    internal static class ParametrosAviator
    {
        public const double Crescimento = 0.2;

        public static double MultiplicadorEm(double tempo)
        {
            return Math.Floor(Math.Exp(Crescimento * tempo) * 100.0) / 100.0;
        }
    }

    internal sealed class AreaVoo : Control
    {
        private const double K = ParametrosAviator.Crescimento;
        private const int DuracaoExplosaoMs = 1100;
        private const int Passos = 120;

        private static readonly Color VerdeEscuro = Color.FromArgb(20, 83, 45);
        private static readonly Color VerdeCurva = Color.FromArgb(2, 123, 91);
        private static readonly Color Vermelho = Color.FromArgb(200, 30, 40);

        private readonly Stopwatch _relogio = Stopwatch.StartNew();

        private double _tempo;
        private double _multiplicador = 1.0;
        private long _inicioExplosao;

        public EstadoVoo Estado { get; private set; }

        public Image Aviao { get; set; }

        public bool ExplosaoTerminou
        {
            get { return _relogio.ElapsedMilliseconds - _inicioExplosao >= DuracaoExplosaoMs; }
        }

        public AreaVoo()
        {
            DoubleBuffered = true;
            SetStyle(ControlStyles.ResizeRedraw, true);
            BackColor = Color.White;
        }

        public void Reiniciar()
        {
            Estado = EstadoVoo.Parado;
            _tempo = 0.0;
            _multiplicador = 1.0;
            Invalidate();
        }

        public void Atualizar(double tempo, double multiplicador)
        {
            Estado = EstadoVoo.Voando;
            _tempo = tempo;
            _multiplicador = multiplicador;
            Invalidate();
        }

        public void Sacar(double multiplicador)
        {
            Estado = EstadoVoo.Sacou;
            _multiplicador = multiplicador;
            _tempo = Math.Log(Math.Max(1.0, multiplicador)) / K;
            Invalidate();
        }

        public void Explodir(double multiplicador)
        {
            Estado = EstadoVoo.Explodiu;
            _multiplicador = multiplicador;
            _tempo = Math.Log(Math.Max(1.0, multiplicador)) / K;
            _inicioExplosao = _relogio.ElapsedMilliseconds;
            Invalidate();
        }

        protected override void OnPaint(PaintEventArgs e)
        {
            Graphics g = e.Graphics;
            g.SmoothingMode = SmoothingMode.AntiAlias;
            g.Clear(Color.White);

            var area = new RectangleF(48f, 18f, Width - 66f, Height - 58f);
            if (area.Width < 100f || area.Height < 100f) return;

            double tempoVisao = Math.Max(8.0, _tempo * 1.15);
            double multContinuo = Math.Exp(K * _tempo);
            double multVisao = Math.Max(2.0, multContinuo * 1.25);

            DesenharGrade(g, area, tempoVisao, multVisao);

            var pontos = new PointF[Passos + 1];
            for (int i = 0; i <= Passos; i++)
            {
                double s = _tempo * i / Passos;
                double mm = Math.Exp(K * s);

                pontos[i] = new PointF(
                    area.Left + (float)(s / tempoVisao * area.Width),
                    area.Bottom - (float)((mm - 1.0) / (multVisao - 1.0) * area.Height));
            }

            if (_tempo > 0.01)
            {
                var preenchimento = new PointF[Passos + 3];
                Array.Copy(pontos, preenchimento, Passos + 1);
                preenchimento[Passos + 1] = new PointF(pontos[Passos].X, area.Bottom);
                preenchimento[Passos + 2] = new PointF(pontos[0].X, area.Bottom);

                using (var pincel = new SolidBrush(Color.FromArgb(45, 2, 123, 91)))
                    g.FillPolygon(pincel, preenchimento);

                using (var caneta = new Pen(VerdeCurva, 3f))
                    g.DrawLines(caneta, pontos);
            }

            PointF posicao = pontos[Passos];
            float tamanho = Math.Max(10f, Math.Min(Width, Height) * 0.035f);

            if (Estado == EstadoVoo.Explodiu)
            {
                DesenharExplosao(g, posicao, tamanho);
            }
            else
            {
                double dx = area.Width / tempoVisao;
                double dy = -(K * multContinuo / (multVisao - 1.0)) * area.Height;
                float angulo = (float)(Math.Atan2(dy, dx) * 180.0 / Math.PI);
                angulo = Math.Max(-70f, Math.Min(-5f, angulo));

                DesenharAviao(g, posicao, angulo, tamanho);
            }

            DesenharTextos(g, area);
        }

        private static void DesenharGrade(Graphics g, RectangleF area, double tempoVisao, double multVisao)
        {
            using (var fina = new Pen(Color.FromArgb(225, 232, 228), 1f))
            using (var eixo = new Pen(VerdeEscuro, 2f))
            using (var fonte = new Font("Segoe UI", 8f, FontStyle.Regular, GraphicsUnit.Point))
            using (var texto = new SolidBrush(Color.FromArgb(90, 90, 90)))
            {
                for (int i = 0; i <= 4; i++)
                {
                    float y = area.Bottom - area.Height * i / 4f;
                    g.DrawLine(fina, area.Left, y, area.Right, y);

                    double valor = 1.0 + (multVisao - 1.0) * i / 4.0;
                    g.DrawString(valor.ToString("0.0") + "x", fonte, texto, 2f, y - 8f);
                }

                for (int i = 0; i <= 4; i++)
                {
                    float x = area.Left + area.Width * i / 4f;
                    g.DrawLine(fina, x, area.Top, x, area.Bottom);

                    double segundos = tempoVisao * i / 4.0;
                    g.DrawString(segundos.ToString("0") + "s", fonte, texto, x - 8f, area.Bottom + 4f);
                }

                g.DrawLine(eixo, area.Left, area.Top, area.Left, area.Bottom);
                g.DrawLine(eixo, area.Left, area.Bottom, area.Right, area.Bottom);
            }
        }

        private void DesenharAviao(Graphics g, PointF posicao, float angulo, float tamanho)
        {
            GraphicsState estado = g.Save();
            g.TranslateTransform(posicao.X, posicao.Y);
            g.RotateTransform(angulo);

            if (Aviao != null)
            {
                float h = tamanho * 2.4f;
                float w = h * Aviao.Width / Aviao.Height;
                g.DrawImage(Aviao, -w / 2f, -h / 2f, w, h);
            }
            else
            {
                using (var corpo = new SolidBrush(Vermelho))
                using (var escuro = new SolidBrush(Color.FromArgb(140, 20, 30)))
                using (var janela = new SolidBrush(Color.White))
                {
                    float t = tamanho;
                    g.FillPolygon(escuro, new[]
                    {
                        new PointF(-t * 0.1f, 0f),
                        new PointF(-t * 0.7f, t * 0.95f),
                        new PointF(-t * 0.35f, t * 0.95f),
                        new PointF(t * 0.35f, 0f)
                    });
                    g.FillPolygon(corpo, new[]
                    {
                        new PointF(-t * 1.0f, 0f),
                        new PointF(-t * 1.35f, -t * 0.7f),
                        new PointF(-t * 0.95f, -t * 0.7f),
                        new PointF(-t * 0.5f, 0f)
                    });
                    g.FillEllipse(corpo, -t * 1.1f, -t * 0.28f, t * 2.4f, t * 0.56f);
                    g.FillEllipse(janela, t * 0.55f, -t * 0.18f, t * 0.45f, t * 0.28f);
                }
            }

            g.Restore(estado);
        }

        private void DesenharExplosao(Graphics g, PointF centro, float tamanho)
        {
            double te = Math.Min(1.0, (_relogio.ElapsedMilliseconds - _inicioExplosao) / (double)DuracaoExplosaoMs);
            float raio = (float)(te * tamanho * 5.0);
            int alfa = (int)(255.0 * (1.0 - te));

            using (var laranja = new SolidBrush(Color.FromArgb(alfa, 255, 140, 0)))
                g.FillEllipse(laranja, centro.X - raio, centro.Y - raio, raio * 2f, raio * 2f);

            float interno = raio * 0.6f;
            using (var amarelo = new SolidBrush(Color.FromArgb(alfa, 255, 220, 60)))
                g.FillEllipse(amarelo, centro.X - interno, centro.Y - interno, interno * 2f, interno * 2f);

            using (var caneta = new Pen(Color.FromArgb(alfa, Vermelho), 3f))
            {
                for (int i = 0; i < 12; i++)
                {
                    double a = i * Math.PI / 6.0;
                    float r1 = raio * 0.9f;
                    float r2 = raio * 1.5f;

                    g.DrawLine(caneta,
                               centro.X + (float)Math.Cos(a) * r1, centro.Y + (float)Math.Sin(a) * r1,
                               centro.X + (float)Math.Cos(a) * r2, centro.Y + (float)Math.Sin(a) * r2);
                }
            }
        }

        private void DesenharTextos(Graphics g, RectangleF area)
        {
            Color cor = Estado == EstadoVoo.Explodiu
                ? Vermelho
                : (Estado == EstadoVoo.Sacou ? VerdeEscuro : Color.Black);

            float tamanho = Math.Min(Width, Height) * 0.17f;

            using (var fonte = new Font("Segoe UI", tamanho, FontStyle.Bold, GraphicsUnit.Pixel))
            using (var pincel = new SolidBrush(cor))
            using (var centro = new StringFormat { Alignment = StringAlignment.Center, LineAlignment = StringAlignment.Center })
            {
                g.DrawString(_multiplicador.ToString("0.00") + "x", fonte, pincel,
                             new RectangleF(area.Left, area.Top + area.Height * 0.12f, area.Width, area.Height * 0.3f),
                             centro);

                if (Estado == EstadoVoo.Explodiu)
                {
                    using (var pequena = new Font("Segoe UI", tamanho * 0.5f, FontStyle.Bold, GraphicsUnit.Pixel))
                        g.DrawString("POW!", pequena, pincel,
                                     new RectangleF(area.Left, area.Top + area.Height * 0.38f, area.Width, area.Height * 0.2f),
                                     centro);
                }
            }
        }

        protected override void Dispose(bool disposing)
        {
            base.Dispose(disposing);
        }
    }
}