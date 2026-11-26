using IFSP_BET.Data;
using IFSP_BET.Properties;
using IFSP_BET.Services;
using Microsoft.Data.SqlClient;
using System;
using System.Collections.Generic;
using System.Drawing;
using System.Linq;
using System.Windows.Forms;

namespace IFSP_BET.UserControls.Jogos
{
    public class UCApostaEsportiva : UserControl
    {
        private const string NomeDoJogo = "ApostaEsportiva";
        private const double Margem = 0.08;
        private const double GolsBase = 1.3;
        private const int MaximoDePartidas = 6;
        private const int LadoEscudo = 40;
        private const int AlturaCartao = 98;
        private const int AlturaLogo = 52;

        private enum Mercado { Casa, Empate, Fora, Mais25, Menos25 }

        private enum EstiloBotao { Principal, SobreBarra, SobreBarraDiscreto }

        private sealed class Equipe
        {
            public string Nome;
            public string Imagem;
            public double Ataque;
            public double Defesa;
            public Image Escudo;
        }

        private sealed class Gol
        {
            public int Minuto;
            public bool DaCasa;
        }

        private sealed class Confronto
        {
            public Equipe Casa;
            public Equipe Fora;
            public double GolsEsperadosCasa;
            public double GolsEsperadosFora;
            public readonly decimal[] Odds = new decimal[5];
        }

        private sealed class Escolha
        {
            public Confronto Confronto;
            public Mercado Mercado;
            public decimal Odd;
        }

        private static readonly Equipe[] Equipes =
        {
            new Equipe { Nome = "Atacadão FC",                  Imagem = "atacadao_logo", Ataque = 1.15, Defesa = 0.90 },
            new Equipe { Nome = "Corinthians Cabeçuda",         Imagem = "cabecuda_logo", Ataque = 1.25, Defesa = 1.05 },
            new Equipe { Nome = "Charlie Brown Jr. Sport Club", Imagem = "cbj_logo",      Ataque = 1.00, Defesa = 1.00 },
            new Equipe { Nome = "FC Chavinho",                  Imagem = "chaves_logo",   Ataque = 1.30, Defesa = 0.85 },
            new Equipe { Nome = "Los Cocos",                    Imagem = "loscocos_logo", Ataque = 0.90, Defesa = 1.10 },
            new Equipe { Nome = "Pecinhas",                     Imagem = "pecinhas_logo", Ataque = 1.05, Defesa = 0.95 },
            new Equipe { Nome = "Santos FC",                    Imagem = "Santos_Logo",   Ataque = 0.85, Defesa = 1.15 },
            new Equipe { Nome = "Clube de Regatas PHP",         Imagem = "php_logo",      Ataque = 0.95, Defesa = 1.00 }
        };

        private static readonly string[] NomesCurtos = { "Casa", "Empate", "Fora", "+2,5 gols", "-2,5 gols" };
        private static readonly string[] NomesLongos = { "Casa vence", "Empate", "Fora vence", "Mais de 2,5 gols", "Menos de 2,5 gols" };

        private static readonly Random Rnd = new Random();

        private static readonly Color VerdeBarra = Color.FromArgb(2, 123, 91);
        private static readonly Color VerdeEscuro = Color.FromArgb(20, 83, 45);
        private static readonly Color VerdeMedio = Color.FromArgb(34, 112, 64);
        private static readonly Color VerdeClaro = Color.FromArgb(220, 238, 227);
        private static readonly Color VerdeSelecao = Color.FromArgb(178, 224, 195);
        private static readonly Color CinzaCartao = Color.FromArgb(246, 249, 247);

        public event EventHandler Voltar;

        private readonly Timer _timer = new Timer { Interval = 55 };

        private readonly Panel pnlTopo = new Panel();
        private readonly Panel pnlLogo = new Panel();
        private readonly PictureBox picLogo = new PictureBox();
        private readonly Label lblTitulo = CriarRotulo(20f, ContentAlignment.MiddleLeft, Color.White);
        private readonly Label lblSaldo = CriarRotulo(11f, ContentAlignment.MiddleRight, Color.White);

        private readonly FlowLayoutPanel pnlLista = new FlowLayoutPanel();

        private readonly Panel pnlPartida = new Panel();
        private readonly TableLayoutPanel tblConfronto = new TableLayoutPanel();
        private readonly PictureBox picCasaJogo = CriarImagemGrande();
        private readonly PictureBox picForaJogo = CriarImagemGrande();
        private readonly Label lblNomeCasaJogo = CriarRotulo(11f, ContentAlignment.MiddleCenter, Color.Black);
        private readonly Label lblNomeForaJogo = CriarRotulo(11f, ContentAlignment.MiddleCenter, Color.Black);
        private readonly Label lblVersus = CriarRotulo(20f, ContentAlignment.MiddleCenter, VerdeEscuro);
        private readonly Label lblPlacar = CriarRotulo(48f, ContentAlignment.MiddleCenter, Color.Black);
        private readonly Label lblRelogio = CriarRotulo(18f, ContentAlignment.MiddleCenter, VerdeEscuro);
        private readonly Label lblNarracao = CriarRotulo(11f, ContentAlignment.MiddleCenter, Color.Black);
        private readonly Label lblDesfecho = CriarRotulo(20f, ContentAlignment.MiddleCenter, Color.Black);
        private readonly Panel pnlContinuar = new Panel();
        private readonly Button btnContinuar = CriarBotao("CONTINUAR", EstiloBotao.Principal);

        private readonly Panel pnlRodape = new Panel();
        private readonly Label lblSelecao = CriarRotulo(9.5f, ContentAlignment.MiddleCenter, Color.White);
        private readonly Label lblValor = CriarRotulo(10f, ContentAlignment.MiddleCenter, Color.White);
        private readonly Label lblRetorno = CriarRotulo(10.5f, ContentAlignment.MiddleCenter, Color.White);
        private readonly NumericUpDown nudValor = new NumericUpDown();
        private readonly Button btnVoltar = CriarBotao("Voltar", EstiloBotao.SobreBarraDiscreto);
        private readonly Button btnApostar = CriarBotao("APOSTAR", EstiloBotao.SobreBarra);

        private List<Confronto> _rodada;
        private Escolha _escolha;
        private Button _botaoEscolhido;
        private int _jogoId;

        private Confronto _emJogo;
        private List<Gol> _gols;
        private int _minuto;
        private int _placarCasa;
        private int _placarFora;
        private bool _ganhou;
        private decimal _retorno;

        public UCApostaEsportiva()
        {
            DoubleBuffered = true;
            BackColor = Color.White;

            MontarInterface();

            _timer.Tick += Timer_Tick;
            Load += UCApostaEsportiva_Load;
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

        private static Button CriarBotao(string texto, EstiloBotao estilo)
        {
            var botao = new Button
            {
                Text = texto,
                Dock = DockStyle.Fill,
                Margin = new Padding(4),
                FlatStyle = FlatStyle.Flat,
                Font = Fonte(11f),
                Cursor = Cursors.Hand,
                ForeColor = Color.White
            };

            switch (estilo)
            {
                case EstiloBotao.Principal:
                    botao.BackColor = VerdeEscuro;
                    botao.FlatAppearance.BorderColor = VerdeEscuro;
                    botao.FlatAppearance.MouseOverBackColor = VerdeMedio;
                    botao.FlatAppearance.MouseDownBackColor = VerdeEscuro;
                    break;

                case EstiloBotao.SobreBarra:
                    botao.BackColor = Color.FromArgb(4, 84, 62);
                    botao.FlatAppearance.BorderColor = Color.White;
                    botao.FlatAppearance.MouseOverBackColor = Color.FromArgb(3, 104, 77);
                    botao.FlatAppearance.MouseDownBackColor = Color.FromArgb(2, 66, 49);
                    break;

                default:
                    botao.BackColor = VerdeBarra;
                    botao.FlatAppearance.BorderColor = Color.White;
                    botao.FlatAppearance.MouseOverBackColor = Color.FromArgb(20, 148, 115);
                    botao.FlatAppearance.MouseDownBackColor = Color.FromArgb(3, 104, 77);
                    break;
            }

            botao.FlatAppearance.BorderSize = 2;
            return botao;
        }

        private static PictureBox CriarImagemGrande()
        {
            return new PictureBox
            {
                Dock = DockStyle.Fill,
                SizeMode = PictureBoxSizeMode.Zoom,
                Margin = new Padding(4),
                BackColor = Color.Transparent
            };
        }

        private static Image CarregarImagem(string nome)
        {
            if (string.IsNullOrEmpty(nome)) return null;
            return Resources.ResourceManager.GetObject(nome) as Image;
        }

        private static Image CriarEscudoPadrao(string nome)
        {
            string[] palavras = nome.Split(' ');
            string ultima = palavras[palavras.Length - 1];
            string sigla = ultima.Length >= 2 ? ultima.Substring(0, 2).ToUpper() : ultima.ToUpper();

            var imagem = new Bitmap(96, 96);
            using (Graphics g = Graphics.FromImage(imagem))
            using (var fundo = new SolidBrush(VerdeEscuro))
            using (var fonte = new Font("Segoe UI", 34f, FontStyle.Bold, GraphicsUnit.Pixel))
            using (var formato = new StringFormat { Alignment = StringAlignment.Center, LineAlignment = StringAlignment.Center })
            {
                g.FillRectangle(fundo, 0, 0, 96, 96);
                g.DrawString(sigla, fonte, Brushes.White, new RectangleF(0f, 0f, 96f, 96f), formato);
            }
            return imagem;
        }

        private static Image EscudoDe(Equipe equipe)
        {
            if (equipe.Escudo == null)
                equipe.Escudo = CarregarImagem(equipe.Imagem) ?? CriarEscudoPadrao(equipe.Nome);

            return equipe.Escudo;
        }

        private static PictureBox CriarEscudo(Equipe equipe)
        {
            return new PictureBox
            {
                Dock = DockStyle.Fill,
                SizeMode = PictureBoxSizeMode.Zoom,
                Margin = new Padding(2),
                Image = EscudoDe(equipe),
                BackColor = Color.Transparent
            };
        }

        private static Label CriarNomeNoCartao(string texto, ContentAlignment alinhamento)
        {
            return new Label
            {
                Dock = DockStyle.Fill,
                Margin = Padding.Empty,
                Padding = new Padding(4, 0, 4, 0),
                TextAlign = alinhamento,
                ForeColor = Color.Black,
                Font = Fonte(9f),
                Text = texto
            };
        }

        private void MontarInterface()
        {
            Image logo = CarregarImagem("bet348");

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
            lblSelecao.AutoEllipsis = true;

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
            nudValor.ValueChanged += (s, e) => AtualizarEscolha();

            btnVoltar.Click += (s, e) => Voltar?.Invoke(this, EventArgs.Empty);
            btnApostar.Click += btnApostar_Click;

            var tabela = new TableLayoutPanel
            {
                Dock = DockStyle.Fill,
                ColumnCount = 3,
                RowCount = 3,
                Padding = new Padding(6),
                BackColor = VerdeBarra
            };
            tabela.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 25f));
            tabela.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 25f));
            tabela.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 50f));
            tabela.RowStyles.Add(new RowStyle(SizeType.Absolute, 46f));
            tabela.RowStyles.Add(new RowStyle(SizeType.Absolute, 44f));
            tabela.RowStyles.Add(new RowStyle(SizeType.Absolute, 54f));

            lblSelecao.Dock = DockStyle.Fill;
            lblValor.Dock = DockStyle.Fill;
            lblRetorno.Dock = DockStyle.Fill;

            tabela.Controls.Add(lblSelecao, 0, 0);
            tabela.SetColumnSpan(lblSelecao, 3);
            tabela.Controls.Add(lblValor, 0, 1);
            tabela.Controls.Add(nudValor, 1, 1);
            tabela.Controls.Add(lblRetorno, 2, 1);
            tabela.Controls.Add(btnVoltar, 0, 2);
            tabela.Controls.Add(btnApostar, 1, 2);
            tabela.SetColumnSpan(btnApostar, 2);

            pnlRodape.Dock = DockStyle.Bottom;
            pnlRodape.Height = 160;
            pnlRodape.BackColor = VerdeBarra;
            pnlRodape.Controls.Add(tabela);

            pnlLista.Dock = DockStyle.Fill;
            pnlLista.FlowDirection = FlowDirection.TopDown;
            pnlLista.WrapContents = false;
            pnlLista.AutoScroll = true;
            pnlLista.BackColor = Color.White;
            pnlLista.Resize += (s, e) => AjustarLarguraCartoes();

            tblConfronto.Dock = DockStyle.Top;
            tblConfronto.Height = 140;
            tblConfronto.ColumnCount = 3;
            tblConfronto.RowCount = 2;
            tblConfronto.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 42f));
            tblConfronto.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 16f));
            tblConfronto.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 42f));
            tblConfronto.RowStyles.Add(new RowStyle(SizeType.Absolute, 96f));
            tblConfronto.RowStyles.Add(new RowStyle(SizeType.Absolute, 44f));

            lblVersus.Text = "x";
            lblVersus.Dock = DockStyle.Fill;
            lblNomeCasaJogo.Dock = DockStyle.Fill;
            lblNomeForaJogo.Dock = DockStyle.Fill;

            tblConfronto.Controls.Add(picCasaJogo, 0, 0);
            tblConfronto.Controls.Add(lblNomeCasaJogo, 0, 1);
            tblConfronto.Controls.Add(lblVersus, 1, 0);
            tblConfronto.SetRowSpan(lblVersus, 2);
            tblConfronto.Controls.Add(picForaJogo, 2, 0);
            tblConfronto.Controls.Add(lblNomeForaJogo, 2, 1);

            lblPlacar.Dock = DockStyle.Top;
            lblPlacar.Height = 100;
            lblRelogio.Dock = DockStyle.Top;
            lblRelogio.Height = 40;
            lblNarracao.Dock = DockStyle.Top;
            lblNarracao.Height = 60;
            lblDesfecho.Dock = DockStyle.Top;
            lblDesfecho.Height = 70;

            btnContinuar.Dock = DockStyle.None;
            btnContinuar.Size = new Size(220, 50);
            btnContinuar.Click += btnContinuar_Click;

            pnlContinuar.Dock = DockStyle.Bottom;
            pnlContinuar.Height = 80;
            pnlContinuar.BackColor = Color.White;
            pnlContinuar.Visible = false;
            pnlContinuar.Controls.Add(btnContinuar);
            pnlContinuar.Resize += (s, e) => CentralizarContinuar();

            pnlPartida.Dock = DockStyle.Fill;
            pnlPartida.BackColor = Color.White;
            pnlPartida.Visible = false;
            pnlPartida.Controls.Add(pnlContinuar);
            pnlPartida.Controls.Add(lblDesfecho);
            pnlPartida.Controls.Add(lblNarracao);
            pnlPartida.Controls.Add(lblRelogio);
            pnlPartida.Controls.Add(lblPlacar);
            pnlPartida.Controls.Add(tblConfronto);

            Controls.Add(pnlLista);
            Controls.Add(pnlPartida);
            Controls.Add(pnlRodape);
            Controls.Add(pnlTopo);
        }

        private void CentralizarContinuar()
        {
            btnContinuar.Location = new Point((pnlContinuar.Width - btnContinuar.Width) / 2,
                                              (pnlContinuar.Height - btnContinuar.Height) / 2);
        }

        private void AjustarLarguraCartoes()
        {
            int largura = pnlLista.ClientSize.Width - SystemInformation.VerticalScrollBarWidth - 12;
            if (largura < 100) return;

            foreach (Control cartao in pnlLista.Controls)
                cartao.Width = largura;
        }

        private void UCApostaEsportiva_Load(object sender, EventArgs e)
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

            NovaRodada();
            AtualizarSaldo();
        }

        private void NovaRodada()
        {
            _rodada = GerarRodada();
            _escolha = null;
            _botaoEscolhido = null;

            pnlLista.SuspendLayout();
            while (pnlLista.Controls.Count > 0)
                pnlLista.Controls[0].Dispose();

            foreach (Confronto confronto in _rodada)
                pnlLista.Controls.Add(CriarCartao(confronto));

            pnlLista.ResumeLayout(true);
            AjustarLarguraCartoes();

            AtualizarEscolha();
        }

        private Panel CriarCartao(Confronto confronto)
        {
            var cartao = new Panel
            {
                Height = AlturaCartao,
                Margin = new Padding(6, 3, 6, 3),
                Padding = new Padding(6, 4, 6, 4),
                BackColor = CinzaCartao
            };

            cartao.Paint += (s, e) =>
            {
                using (var caneta = new Pen(VerdeEscuro, 1f))
                    e.Graphics.DrawRectangle(caneta, 0, 0, cartao.Width - 1, cartao.Height - 1);
            };
            cartao.Resize += (s, e) => cartao.Invalidate();

            var linhaTitulo = new TableLayoutPanel
            {
                Dock = DockStyle.Top,
                Height = LadoEscudo,
                ColumnCount = 5,
                RowCount = 1
            };
            linhaTitulo.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, LadoEscudo + 4f));
            linhaTitulo.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 50f));
            linhaTitulo.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, 22f));
            linhaTitulo.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 50f));
            linhaTitulo.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, LadoEscudo + 4f));
            linhaTitulo.RowStyles.Add(new RowStyle(SizeType.Percent, 100f));

            linhaTitulo.Controls.Add(CriarEscudo(confronto.Casa), 0, 0);
            linhaTitulo.Controls.Add(CriarNomeNoCartao(confronto.Casa.Nome, ContentAlignment.MiddleLeft), 1, 0);
            linhaTitulo.Controls.Add(CriarNomeNoCartao("x", ContentAlignment.MiddleCenter), 2, 0);
            linhaTitulo.Controls.Add(CriarNomeNoCartao(confronto.Fora.Nome, ContentAlignment.MiddleRight), 3, 0);
            linhaTitulo.Controls.Add(CriarEscudo(confronto.Fora), 4, 0);

            var tabela = new TableLayoutPanel
            {
                Dock = DockStyle.Fill,
                ColumnCount = 5,
                RowCount = 1
            };
            for (int i = 0; i < 5; i++)
                tabela.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 20f));
            tabela.RowStyles.Add(new RowStyle(SizeType.Percent, 100f));

            for (int i = 0; i < 5; i++)
            {
                var botao = new Button
                {
                    Dock = DockStyle.Fill,
                    Margin = new Padding(2),
                    FlatStyle = FlatStyle.Flat,
                    Font = Fonte(9f),
                    Cursor = Cursors.Hand,
                    ForeColor = Color.Black,
                    Text = NomesCurtos[i] + Environment.NewLine + confronto.Odds[i].ToString("N2"),
                    Tag = new Escolha { Confronto = confronto, Mercado = (Mercado)i, Odd = confronto.Odds[i] }
                };
                botao.FlatAppearance.BorderColor = VerdeEscuro;
                botao.FlatAppearance.MouseOverBackColor = VerdeClaro;
                botao.FlatAppearance.MouseDownBackColor = VerdeSelecao;
                EstilizarOdd(botao, false);
                botao.Click += Odd_Click;
                tabela.Controls.Add(botao, i, 0);
            }

            cartao.Controls.Add(tabela);
            cartao.Controls.Add(linhaTitulo);
            return cartao;
        }

        private static void EstilizarOdd(Button botao, bool selecionado)
        {
            botao.BackColor = selecionado ? VerdeSelecao : Color.White;
            botao.FlatAppearance.BorderSize = selecionado ? 3 : 1;
        }

        private void Odd_Click(object sender, EventArgs e)
        {
            if (_timer.Enabled || pnlPartida.Visible) return;

            var botao = (Button)sender;

            if (_botaoEscolhido != null && !_botaoEscolhido.IsDisposed)
                EstilizarOdd(_botaoEscolhido, false);

            _botaoEscolhido = botao;
            _escolha = (Escolha)botao.Tag;
            EstilizarOdd(botao, true);
            AtualizarEscolha();
        }

        private void AtualizarEscolha()
        {
            if (_escolha == null)
            {
                lblSelecao.Text = "Escolha uma odd para apostar";
                lblRetorno.Text = "Retorno: " + 0m.ToString("C");
                return;
            }

            lblSelecao.Text = _escolha.Confronto.Casa.Nome + " x " + _escolha.Confronto.Fora.Nome
                            + Environment.NewLine
                            + NomesLongos[(int)_escolha.Mercado] + " @ " + _escolha.Odd.ToString("N2");

            lblRetorno.Text = "Retorno: " + Math.Round(nudValor.Value * _escolha.Odd, 2).ToString("C");
        }

        private void AtualizarSaldo()
        {
            lblSaldo.Text = "Saldo: " + Sessao.Saldo.ToString("C");

            nudValor.Maximum = Math.Max(nudValor.Minimum, Math.Min(1000m, Math.Floor(Sessao.Saldo)));
            if (nudValor.Value > nudValor.Maximum)
                nudValor.Value = nudValor.Maximum;

            bool semDinheiro = Sessao.SemDinheiro;
            btnApostar.Enabled = !semDinheiro;
            nudValor.Enabled = !semDinheiro;

            if (semDinheiro)
                lblSelecao.Text = "Sem dinheiro! Volte ao menu e assista um anúncio.";
            else
                AtualizarEscolha();
        }

        private void btnApostar_Click(object sender, EventArgs e)
        {
            if (_escolha == null)
            {
                MessageBox.Show("Escolha uma odd antes de apostar.", "Atenção",
                                MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }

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

            Confronto confronto = _escolha.Confronto;
            int golsCasa = AmostrarGols(confronto.GolsEsperadosCasa);
            int golsFora = AmostrarGols(confronto.GolsEsperadosFora);
            bool ganhou = Venceu(_escolha.Mercado, golsCasa, golsFora);
            decimal retorno = ganhou ? Math.Round(aposta * _escolha.Odd, 2) : 0m;

            decimal novoSaldo;
            try
            {
                novoSaldo = PartidaRepository.Registrar(Sessao.Id, _jogoId, aposta, retorno - aposta);
            }
            catch (SqlException ex)
            {
                MessageBox.Show(Conexao.MensagemDeErro(ex), "Erro",
                                MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            decimal saldoAntes = Sessao.Saldo;
            Sessao.Saldo = novoSaldo;

            IniciarPartida(confronto, golsCasa, golsFora, ganhou, retorno, saldoAntes - aposta);
        }

        private void IniciarPartida(Confronto confronto, int golsCasa, int golsFora,
                                    bool ganhou, decimal retorno, decimal saldoNaTela)
        {
            _emJogo = confronto;
            _gols = SimularGols(golsCasa, golsFora);
            _ganhou = ganhou;
            _retorno = retorno;
            _minuto = 0;
            _placarCasa = 0;
            _placarFora = 0;

            lblSaldo.Text = "Saldo: " + saldoNaTela.ToString("C");

            picCasaJogo.Image = EscudoDe(confronto.Casa);
            picForaJogo.Image = EscudoDe(confronto.Fora);
            lblNomeCasaJogo.Text = confronto.Casa.Nome;
            lblNomeForaJogo.Text = confronto.Fora.Nome;

            lblPlacar.Text = "0 x 0";
            lblRelogio.Text = "0'";
            lblNarracao.Text = "Apito inicial!";
            lblDesfecho.Text = "";
            pnlContinuar.Visible = false;

            pnlRodape.Visible = false;
            pnlLista.Visible = false;
            pnlPartida.Visible = true;
            _timer.Start();
        }

        private void Timer_Tick(object sender, EventArgs e)
        {
            _minuto++;
            lblRelogio.Text = _minuto + "'";

            foreach (Gol gol in _gols.Where(x => x.Minuto == _minuto))
            {
                if (gol.DaCasa) _placarCasa++; else _placarFora++;

                lblPlacar.Text = _placarCasa + " x " + _placarFora;
                lblNarracao.Text = _minuto + "' GOL! " + (gol.DaCasa ? _emJogo.Casa.Nome : _emJogo.Fora.Nome);
            }

            if (_minuto >= 90)
            {
                _timer.Stop();
                Encerrar();
            }
        }

        private void Encerrar()
        {
            lblSaldo.Text = "Saldo: " + Sessao.Saldo.ToString("C");
            lblNarracao.Text = "Fim de jogo: " + _placarCasa + " x " + _placarFora;
            lblDesfecho.Text = _ganhou
                ? "GANHOU " + _retorno.ToString("C") + "!"
                : "Não foi dessa vez...";

            pnlContinuar.Visible = true;
            CentralizarContinuar();
        }

        private void btnContinuar_Click(object sender, EventArgs e)
        {
            pnlPartida.Visible = false;
            pnlLista.Visible = true;
            pnlRodape.Visible = true;

            NovaRodada();
            AtualizarSaldo();

            if (Sessao.SemDinheiro)
            {
                MessageBox.Show("Acabou o seu dinheiro! Volte ao menu e assista um anúncio para ganhar mais.",
                                "Sem dinheiro", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
        }

        private static List<Confronto> GerarRodada()
        {
            List<Equipe> sorteadas = Equipes.OrderBy(x => Rnd.Next()).ToList();
            int partidas = Math.Min(MaximoDePartidas, sorteadas.Count / 2);
            var rodada = new List<Confronto>();

            for (int i = 0; i < partidas; i++)
                rodada.Add(CriarConfronto(sorteadas[i * 2], sorteadas[i * 2 + 1]));

            return rodada;
        }

        private static Confronto CriarConfronto(Equipe casa, Equipe fora)
        {
            var confronto = new Confronto
            {
                Casa = casa,
                Fora = fora,
                GolsEsperadosCasa = GolsBase * casa.Ataque * fora.Defesa * 1.12,
                GolsEsperadosFora = GolsBase * fora.Ataque * casa.Defesa * 0.92
            };

            double[] chances = CalcularChances(confronto.GolsEsperadosCasa, confronto.GolsEsperadosFora);
            for (int i = 0; i < chances.Length; i++)
            {
                double odd = Math.Max(1.05, 1.0 / (chances[i] * (1.0 + Margem)));
                confronto.Odds[i] = (decimal)Math.Round(odd, 2);
            }

            return confronto;
        }

        private static double[] Poisson(double lambda, int maximo)
        {
            var valores = new double[maximo + 1];
            valores[0] = Math.Exp(-lambda);

            for (int k = 1; k <= maximo; k++)
                valores[k] = valores[k - 1] * lambda / k;

            return valores;
        }

        private static double[] CalcularChances(double golsCasa, double golsFora)
        {
            const int Maximo = 12;
            double[] pc = Poisson(golsCasa, Maximo);
            double[] pf = Poisson(golsFora, Maximo);

            double casa = 0, empate = 0, fora = 0, menos25 = 0;

            for (int i = 0; i <= Maximo; i++)
            {
                for (int j = 0; j <= Maximo; j++)
                {
                    double p = pc[i] * pf[j];

                    if (i > j) casa += p;
                    else if (i == j) empate += p;
                    else fora += p;

                    if (i + j <= 2) menos25 += p;
                }
            }

            double total = casa + empate + fora;
            return new[] { casa / total, empate / total, fora / total, 1.0 - menos25 / total, menos25 / total };
        }

        private static int AmostrarGols(double lambda)
        {
            double limite = Math.Exp(-lambda);
            double produto = 1.0;
            int k = 0;

            do
            {
                k++;
                produto *= Rnd.NextDouble();
            }
            while (produto > limite);

            return k - 1;
        }

        private static List<Gol> SimularGols(int golsCasa, int golsFora)
        {
            var gols = new List<Gol>();

            for (int i = 0; i < golsCasa; i++)
                gols.Add(new Gol { Minuto = Rnd.Next(1, 91), DaCasa = true });

            for (int i = 0; i < golsFora; i++)
                gols.Add(new Gol { Minuto = Rnd.Next(1, 91), DaCasa = false });

            return gols.OrderBy(x => x.Minuto).ToList();
        }

        private static bool Venceu(Mercado mercado, int golsCasa, int golsFora)
        {
            switch (mercado)
            {
                case Mercado.Casa: return golsCasa > golsFora;
                case Mercado.Empate: return golsCasa == golsFora;
                case Mercado.Fora: return golsCasa < golsFora;
                case Mercado.Mais25: return golsCasa + golsFora >= 3;
                default: return golsCasa + golsFora <= 2;
            }
        }

        protected override void Dispose(bool disposing)
        {
            if (disposing) _timer.Dispose();
            base.Dispose(disposing);
        }
    }
}