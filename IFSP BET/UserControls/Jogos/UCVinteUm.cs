using IFSP_BET.Data;
using IFSP_BET.Properties;
using IFSP_BET.Services;
using Microsoft.Data.SqlClient;
using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Linq;
using System.Media;
using System.Windows.Forms;

namespace IFSP_BET.UserControls.Jogos
{
    public partial class UCVinteUm : UserControl
    {
        private const string NomeDoJogo = "VinteUm";
        private const int Limite = 22;
        private const int Azar = 13;
        private const int ParadaDoDealer = 17;

        private enum Desfecho { JogadorEstourou, JogadorNoAzar, DealerEstourou, DealerNoAzar, Vitoria, Empate, Derrota }

        public event EventHandler Voltar;

        private static readonly Random Rnd = new Random();

        private readonly List<Carta> _maoJogador = new List<Carta>();
        private readonly List<Carta> _maoDealer = new List<Carta>();
        private readonly MesaCartas _mesa;
        private readonly Image _imgNormal;
        private readonly Image _imgTriste;
        private readonly Image _imgRindo;
        private readonly SoundPlayer _risada;

        private List<Carta> _baralho = new List<Carta>();
        private decimal _aposta;
        private int _jogoId;
        private bool _rodadaAtiva;
        private bool _ocupado;
        private bool _somLigado = true;

        public UCVinteUm()
        {
            InitializeComponent();

            _imgNormal = Resources.dealer_normal;
            _imgTriste = Resources.dealer_triste;
            _imgRindo = Resources.dealer_rindo;
            _risada = new SoundPlayer(Resources.risada_dealer);

            _mesa = new MesaCartas { Dock = DockStyle.Fill };
            pnlMesa.Controls.Add(_mesa);
            _mesa.BringToFront();

            Disposed += (s, e) => _risada.Dispose();
        }

        private void UCVinteUm_Load(object sender, EventArgs e)
        {
            nudAposta.DecimalPlaces = 0;
            nudAposta.Minimum = Sessao.ApostaMinima;

            picDealer.Image = _imgNormal;
            lblMensagem.Text = "Defina o valor e comece a rodada.";
            _mesa.TextoJogador = "Você: 0";
            _mesa.TextoDealer = "Dealer: 0";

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
            AtualizarBotoes();
        }

        private void AtualizarSaldo()
        {
            lblSaldo.Text = "Saldo: " + Sessao.Saldo.ToString("C");

            nudAposta.Maximum = Math.Max(nudAposta.Minimum, Math.Min(1000m, Math.Floor(Sessao.Saldo)));
            if (nudAposta.Value > nudAposta.Maximum)
                nudAposta.Value = nudAposta.Maximum;

            if (Sessao.SemDinheiro && !_rodadaAtiva)
                lblMensagem.Text = "Sem dinheiro! Volte ao menu e assista um anúncio.";
        }

        private void AtualizarBotoes()
        {
            bool semDinheiro = Sessao.SemDinheiro;
            bool livre = !_ocupado;

            btnIniciar.Enabled = !_rodadaAtiva && !semDinheiro && livre;
            nudAposta.Enabled = !_rodadaAtiva && !semDinheiro;
            btnPedir.Enabled = _rodadaAtiva && livre;
            btnParar.Enabled = _rodadaAtiva && livre && _maoJogador.Count > 0;
            btnVoltar.Enabled = livre;
        }

        private static List<Carta> NovoBaralho()
        {
            string[] rotulos = { "A", "2", "3", "4", "5", "6", "7", "8", "9", "10", "J", "Q", "K" };
            int[] valores = { 11, 2, 3, 4, 5, 6, 7, 8, 9, 10, 10, 10, 10 };
            var baralho = new List<Carta>();

            for (int naipe = 0; naipe < 4; naipe++)
                for (int i = 0; i < 13; i++)
                    baralho.Add(new Carta { Rotulo = rotulos[i], Valor = valores[i], Naipe = naipe });

            return baralho.OrderBy(c => Rnd.Next()).ToList();
        }

        private Carta Comprar()
        {
            Carta carta = _baralho[_baralho.Count - 1];
            _baralho.RemoveAt(_baralho.Count - 1);
            return carta;
        }

        private static int Total(List<Carta> mao)
        {
            int total = mao.Sum(c => c.Valor);
            int ases = mao.Count(c => c.Valor == 11);

            while (total > Limite && ases > 0)
            {
                total -= 10;
                ases--;
            }

            return total;
        }

        private void Esperar(int milissegundos, Action acao)
        {
            var timer = new Timer { Interval = milissegundos };
            timer.Tick += (s, e) =>
            {
                timer.Stop();
                timer.Dispose();
                if (!IsDisposed) acao();
            };
            timer.Start();
        }

        private void btnIniciar_Click(object sender, EventArgs e)
        {
            if (_ocupado || _rodadaAtiva) return;

            if (_jogoId == 0)
            {
                MessageBox.Show("O jogo " + NomeDoJogo + " não está cadastrado na tabela Jogo.", "Erro",
                                MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            decimal aposta = nudAposta.Value;
            if (aposta > Sessao.Saldo)
            {
                MessageBox.Show("Saldo insuficiente para essa aposta.", "Atenção",
                                MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            _aposta = aposta;
            _baralho = NovoBaralho();
            _maoJogador.Clear();
            _maoDealer.Clear();
            _mesa.Limpar();
            _mesa.TextoJogador = "Você: 0";
            _mesa.TextoDealer = "Dealer: 0";

            picDealer.Image = _imgNormal;
            lblSaldo.Text = "Saldo: " + (Sessao.Saldo - _aposta).ToString("C");
            lblMensagem.Text = "Peça cartas e chegue perto de 22. Cuidado com o 13!";

            _rodadaAtiva = true;
            AtualizarBotoes();
        }

        private void btnPedir_Click(object sender, EventArgs e)
        {
            if (!_rodadaAtiva || _ocupado) return;

            Carta carta = Comprar();
            _maoJogador.Add(carta);
            picDealer.Image = _imgNormal;

            _ocupado = true;
            AtualizarBotoes();

            _mesa.Dar(true, carta, () =>
            {
                _ocupado = false;
                int total = Total(_maoJogador);
                _mesa.TextoJogador = "Você: " + total;

                if (total > Limite)
                {
                    Terminar(Desfecho.JogadorEstourou);
                    return;
                }

                if (total == Azar)
                {
                    Terminar(Desfecho.JogadorNoAzar);
                    return;
                }

                if (total == Limite)
                {
                    Parar();
                    return;
                }

                AtualizarBotoes();
            });
        }

        private void btnParar_Click(object sender, EventArgs e)
        {
            if (!_rodadaAtiva || _ocupado) return;
            Parar();
        }

        private void Parar()
        {
            _ocupado = true;
            AtualizarBotoes();
            lblMensagem.Text = "Agora é a vez do dealer...";
            Esperar(500, VezDoDealer);
        }

        private void VezDoDealer()
        {
            if (_maoDealer.Count > 0)
            {
                int total = Total(_maoDealer);

                if (total > Limite)
                {
                    Terminar(Desfecho.DealerEstourou);
                    return;
                }

                if (total == Azar)
                {
                    Terminar(Desfecho.DealerNoAzar);
                    return;
                }

                if (total >= ParadaDoDealer)
                {
                    Comparar();
                    return;
                }
            }

            Carta carta = Comprar();
            _maoDealer.Add(carta);

            _mesa.Dar(false, carta, () =>
            {
                _mesa.TextoDealer = "Dealer: " + Total(_maoDealer);
                Esperar(600, VezDoDealer);
            });
        }

        private void Comparar()
        {
            int jogador = Total(_maoJogador);
            int dealer = Total(_maoDealer);

            if (jogador > dealer)
                Terminar(Desfecho.Vitoria);
            else if (jogador == dealer)
                Terminar(Desfecho.Empate);
            else
                Terminar(Desfecho.Derrota);
        }

        private void Terminar(Desfecho desfecho)
        {
            bool venceu = desfecho == Desfecho.Vitoria
                       || desfecho == Desfecho.DealerEstourou
                       || desfecho == Desfecho.DealerNoAzar;
            bool empatou = desfecho == Desfecho.Empate;

            decimal resultado = venceu ? _aposta : (empatou ? 0m : -_aposta);

            _rodadaAtiva = false;
            _ocupado = false;

            try
            {
                Sessao.Saldo = PartidaRepository.Registrar(Sessao.Id, _jogoId, _aposta, resultado);
            }
            catch (SqlException ex)
            {
                MessageBox.Show(Conexao.MensagemDeErro(ex), "Erro",
                                MessageBoxButtons.OK, MessageBoxIcon.Error);
                AtualizarSaldo();
                AtualizarBotoes();
                return;
            }

            AtualizarSaldo();
            lblMensagem.Text = TextoDo(desfecho);
            MostrarDealer(venceu, empatou);
            AtualizarBotoes();

            if (Sessao.SemDinheiro)
            {
                BeginInvoke(new Action(() =>
                    MessageBox.Show("Acabou o seu dinheiro! Volte ao menu e assista um anúncio para ganhar mais.",
                                    "Sem dinheiro", MessageBoxButtons.OK, MessageBoxIcon.Information)));
            }
        }

        private void MostrarDealer(bool venceu, bool empatou)
        {
            if (venceu)
            {
                picDealer.Image = _imgTriste;
            }
            else if (empatou)
            {
                picDealer.Image = _imgNormal;
            }
            else
            {
                picDealer.Image = _imgRindo;
                if (_somLigado) _risada.Play();
            }
        }

        private string TextoDo(Desfecho desfecho)
        {
            string placar = "Você fez " + Total(_maoJogador) + " contra " + Total(_maoDealer) + ". ";

            switch (desfecho)
            {
                case Desfecho.JogadorEstourou:
                    return "Estourou! Passou de 22. Você perdeu " + _aposta.ToString("C") + ".";
                case Desfecho.JogadorNoAzar:
                    return "Caiu no 13! Perda automática de " + _aposta.ToString("C") + ".";
                case Desfecho.DealerEstourou:
                    return "O dealer estourou! Você ganhou " + _aposta.ToString("C") + ".";
                case Desfecho.DealerNoAzar:
                    return "O dealer caiu no 13! Você ganhou " + _aposta.ToString("C") + ".";
                case Desfecho.Vitoria:
                    return placar + "Você ganhou " + _aposta.ToString("C") + ".";
                case Desfecho.Empate:
                    return placar + "Empate! A aposta foi devolvida.";
                default:
                    return placar + "Você perdeu " + _aposta.ToString("C") + ".";
            }
        }

        

        private void btnVoltar_Click(object sender, EventArgs e)
        {
            if (_rodadaAtiva)
            {
                DialogResult resposta = MessageBox.Show("Sair agora conta como derrota. Deseja sair?",
                                                        "Rodada em andamento",
                                                        MessageBoxButtons.YesNo, MessageBoxIcon.Question);
                if (resposta != DialogResult.Yes) return;

                try
                {
                    Sessao.Saldo = PartidaRepository.Registrar(Sessao.Id, _jogoId, _aposta, -_aposta);
                    _rodadaAtiva = false;
                }
                catch (SqlException ex)
                {
                    MessageBox.Show(Conexao.MensagemDeErro(ex), "Erro",
                                    MessageBoxButtons.OK, MessageBoxIcon.Error);
                    return;
                }
            }

            _risada.Stop();
            Voltar?.Invoke(this, EventArgs.Empty);
        }

        private void picDealer_Click(object sender, EventArgs e)
        {

        }

        private void pnlMesa_Paint(object sender, PaintEventArgs e)
        {

        }

        private void lblMensagem_Click(object sender, EventArgs e)
        {

        }
    }

    internal sealed class Carta
    {
        private static readonly string[] Simbolos = { "\u2660", "\u2665", "\u2666", "\u2663" };

        public string Rotulo;
        public int Valor;
        public int Naipe;

        public string Simbolo
        {
            get { return Simbolos[Naipe]; }
        }

        public bool Vermelha
        {
            get { return Naipe == 1 || Naipe == 2; }
        }
    }

    internal sealed class MesaCartas : Control
    {
        private const int DuracaoVooMs = 450;

        private sealed class CartaNaMesa
        {
            public Carta Carta;
            public bool Voando;
            public long InicioMs;
            public Action AoChegar;
        }

        private struct Medidas
        {
            public float LarguraCarta;
            public float AlturaCarta;
            public float YDealer;
            public float YJogador;
            public float XInicio;
            public float AreaLargura;
            public float XBaralho;
            public float YBaralho;
        }

        private static readonly Color VerdeEscuro = Color.FromArgb(20, 83, 45);
        private static readonly Color VerdeMedio = Color.FromArgb(34, 112, 64);

        private readonly List<CartaNaMesa> _jogador = new List<CartaNaMesa>();
        private readonly List<CartaNaMesa> _dealer = new List<CartaNaMesa>();
        private readonly Timer _timer = new Timer { Interval = 16 };
        private readonly Stopwatch _relogio = Stopwatch.StartNew();

        private string _textoJogador = "";
        private string _textoDealer = "";

        public string TextoJogador
        {
            get { return _textoJogador; }
            set
            {
                _textoJogador = value;
                Invalidate();
            }
        }

        public string TextoDealer
        {
            get { return _textoDealer; }
            set
            {
                _textoDealer = value;
                Invalidate();
            }
        }

        public MesaCartas()
        {
            DoubleBuffered = true;
            SetStyle(ControlStyles.SupportsTransparentBackColor | ControlStyles.ResizeRedraw, true);
            BackColor = Color.Transparent;
            _timer.Tick += Timer_Tick;
        }

        public void Limpar()
        {
            _jogador.Clear();
            _dealer.Clear();
            Invalidate();
        }

        public void Dar(bool paraJogador, Carta carta, Action aoChegar)
        {
            var item = new CartaNaMesa
            {
                Carta = carta,
                Voando = true,
                InicioMs = _relogio.ElapsedMilliseconds,
                AoChegar = aoChegar
            };

            (paraJogador ? _jogador : _dealer).Add(item);
            _timer.Start();
        }

        private void Timer_Tick(object sender, EventArgs e)
        {
            long agora = _relogio.ElapsedMilliseconds;
            bool algumVoando = false;
            var chegaram = new List<CartaNaMesa>();

            foreach (CartaNaMesa item in _jogador.Concat(_dealer))
            {
                if (!item.Voando) continue;

                if (agora - item.InicioMs >= DuracaoVooMs)
                {
                    item.Voando = false;
                    chegaram.Add(item);
                }
                else
                {
                    algumVoando = true;
                }
            }

            if (!algumVoando)
                _timer.Stop();

            Invalidate();

            foreach (CartaNaMesa item in chegaram)
            {
                if (item.AoChegar != null)
                    item.AoChegar();
            }
        }

        private Medidas CalcularMedidas()
        {
            const float AlturaTexto = 20f;

            float altura = Math.Min(80f, (Height - 2f * AlturaTexto - 12f) / 2f);
            float largura = altura * 0.72f;

            var m = new Medidas
            {
                AlturaCarta = altura,
                LarguraCarta = largura,
                YDealer = AlturaTexto + 2f,
                YJogador = AlturaTexto + 2f + altura + 8f + AlturaTexto,
                XInicio = 10f,
                XBaralho = Width - largura - 14f,
                YBaralho = (Height - altura) / 2f
            };
            m.AreaLargura = m.XBaralho - m.XInicio - 14f;
            return m;
        }

        private static PointF Slot(Medidas m, bool jogador, int indice, int total)
        {
            float passo = total <= 1
                ? 0f
                : Math.Min(m.LarguraCarta * 0.8f, (m.AreaLargura - m.LarguraCarta) / (total - 1));

            return new PointF(m.XInicio + indice * passo, jogador ? m.YJogador : m.YDealer);
        }

        protected override void OnPaint(PaintEventArgs e)
        {
            base.OnPaint(e);

            Graphics g = e.Graphics;
            g.SmoothingMode = SmoothingMode.AntiAlias;

            if (Width < 120 || Height < 120) return;

            Medidas m = CalcularMedidas();

            DesenharTexto(g, _textoDealer, m.XInicio, m.YDealer - 22f);
            DesenharTexto(g, _textoJogador, m.XInicio, m.YJogador - 22f);

            for (int i = 2; i >= 0; i--)
                DesenharVerso(g, new RectangleF(m.XBaralho - i * 2f, m.YBaralho - i * 2f, m.LarguraCarta, m.AlturaCarta));

            DesenharMao(g, m, _dealer, false);
            DesenharMao(g, m, _jogador, true);
        }

        private void DesenharMao(Graphics g, Medidas m, List<CartaNaMesa> mao, bool jogador)
        {
            for (int i = 0; i < mao.Count; i++)
            {
                CartaNaMesa item = mao[i];
                PointF destino = Slot(m, jogador, i, mao.Count);

                if (item.Voando)
                    DesenharVoando(g, m, item, destino);
                else
                    DesenharFrente(g, new RectangleF(destino.X, destino.Y, m.LarguraCarta, m.AlturaCarta), item.Carta);
            }
        }

        private void DesenharVoando(Graphics g, Medidas m, CartaNaMesa item, PointF destino)
        {
            double t = Math.Min(1.0, (_relogio.ElapsedMilliseconds - item.InicioMs) / (double)DuracaoVooMs);
            float suave = (float)(1.0 - Math.Pow(1.0 - t, 3.0));

            float x = m.XBaralho + (destino.X - m.XBaralho) * suave;
            float y = m.YBaralho + (destino.Y - m.YBaralho) * suave;
            float angulo = (1f - suave) * -22f;

            GraphicsState estado = g.Save();
            g.TranslateTransform(x + m.LarguraCarta / 2f, y + m.AlturaCarta / 2f);
            g.RotateTransform(angulo);
            DesenharFrente(g,
                           new RectangleF(-m.LarguraCarta / 2f, -m.AlturaCarta / 2f, m.LarguraCarta, m.AlturaCarta),
                           item.Carta);
            g.Restore(estado);
        }

        private static void DesenharTexto(Graphics g, string texto, float x, float y)
        {
            if (string.IsNullOrEmpty(texto)) return;

            using (var fonte = new Font("Segoe UI", 11f, FontStyle.Bold, GraphicsUnit.Point))
                g.DrawString(texto, fonte, Brushes.White, x, y);
        }

        private static GraphicsPath Arredondado(RectangleF r, float raio)
        {
            float d = raio * 2f;
            var caminho = new GraphicsPath();
            caminho.AddArc(r.X, r.Y, d, d, 180, 90);
            caminho.AddArc(r.Right - d, r.Y, d, d, 270, 90);
            caminho.AddArc(r.Right - d, r.Bottom - d, d, d, 0, 90);
            caminho.AddArc(r.X, r.Bottom - d, d, d, 90, 90);
            caminho.CloseFigure();
            return caminho;
        }

        private static void DesenharFrente(Graphics g, RectangleF r, Carta carta)
        {
            var sombra = new RectangleF(r.X + 2f, r.Y + 3f, r.Width, r.Height);
            using (var caminhoSombra = Arredondado(sombra, 6f))
            using (var pincelSombra = new SolidBrush(Color.FromArgb(70, 0, 0, 0)))
                g.FillPath(pincelSombra, caminhoSombra);

            using (var caminho = Arredondado(r, 6f))
            using (var fundo = new LinearGradientBrush(r, Color.White, Color.FromArgb(230, 237, 232), 90f))
            using (var borda = new Pen(VerdeEscuro, 1.5f))
            {
                g.FillPath(fundo, caminho);
                g.DrawPath(borda, caminho);
            }

            Color cor = carta.Vermelha ? Color.FromArgb(190, 20, 30) : Color.Black;

            using (var pincel = new SolidBrush(cor))
            using (var fonteCanto = new Font("Segoe UI", r.Height * 0.20f, FontStyle.Bold, GraphicsUnit.Pixel))
            using (var fonteNaipe = new Font("Segoe UI Symbol", r.Height * 0.46f, FontStyle.Regular, GraphicsUnit.Pixel))
            using (var centro = new StringFormat { Alignment = StringAlignment.Center, LineAlignment = StringAlignment.Center })
            {
                g.DrawString(carta.Rotulo, fonteCanto, pincel, r.X + 4f, r.Y + 2f);

                GraphicsState estado = g.Save();
                g.TranslateTransform(r.Right - 4f, r.Bottom - 2f);
                g.RotateTransform(180f);
                g.DrawString(carta.Rotulo, fonteCanto, pincel, 0f, 0f);
                g.Restore(estado);

                g.DrawString(carta.Simbolo, fonteNaipe, pincel,
                             new RectangleF(r.X, r.Y + r.Height * 0.10f, r.Width, r.Height * 0.80f), centro);
            }
        }

        private static void DesenharVerso(Graphics g, RectangleF r)
        {
            using (var caminho = Arredondado(r, 6f))
            using (var fundo = new LinearGradientBrush(r, VerdeMedio, VerdeEscuro, 90f))
            using (var borda = new Pen(Color.White, 2f))
            {
                g.FillPath(fundo, caminho);
                g.DrawPath(borda, caminho);
            }

            RectangleF interno = RectangleF.Inflate(r, -6f, -6f);
            using (var caminhoInterno = Arredondado(interno, 3f))
            using (var caneta = new Pen(Color.FromArgb(160, 255, 255, 255), 1f))
                g.DrawPath(caneta, caminhoInterno);

            float cx = r.X + r.Width / 2f;
            float cy = r.Y + r.Height / 2f;
            float s = r.Width * 0.22f;

            using (var pincel = new SolidBrush(Color.FromArgb(120, 255, 255, 255)))
            {
                g.FillPolygon(pincel, new[]
                {
                    new PointF(cx, cy - s),
                    new PointF(cx + s, cy),
                    new PointF(cx, cy + s),
                    new PointF(cx - s, cy)
                });
            }
        }

        protected override void Dispose(bool disposing)
        {
            if (disposing) _timer.Dispose();
            base.Dispose(disposing);
        }
    }
}