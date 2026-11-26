using IFSP_BET.Data;
using IFSP_BET.Jogos;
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
    public partial class UCTigrinho : UserControl
    {
        private const int JogoId = 1;
        private const int AtrasoGanhoMaximo = 1200;

        public event EventHandler Voltar;

        private readonly Dictionary<Simbolo, Image> _imagens = new Dictionary<Simbolo, Image>();
        private readonly GradeTigrinho gradeTigrinho;
        private readonly AnimacaoGanhoMaximo _animacaoMaximo;
        private readonly Timer _timerMaximo = new Timer { Interval = AtrasoGanhoMaximo };
        private decimal _premioMaximo;

        public UCTigrinho()
        {
            InitializeComponent();

            BackColor = Color.FromArgb(40, 10, 60);
            pnlTopo.BackColor = Color.FromArgb(30, 6, 48);
            pnlRodape.BackColor = Color.FromArgb(30, 6, 48);

            nudAposta.BackColor = Color.FromArgb(55, 15, 80);
            nudAposta.ForeColor = Color.Gold;
            nudAposta.BorderStyle = BorderStyle.FixedSingle;
            nudAposta.TextAlign = HorizontalAlignment.Center;
            nudAposta.Font = new Font(EstiloTigrinho.Familia, 16f, FontStyle.Regular, GraphicsUnit.Point);

            _imagens[Simbolo.Xibungo] = Resources.xibungo;
            _imagens[Simbolo.Aguia] = Resources.aguia;
            _imagens[Simbolo.Ioio] = Resources.ioio;
            _imagens[Simbolo.Stalin] = Resources.stalin;
            _imagens[Simbolo.Loxodontus] = Resources.loxodontus;
            _imagens[Simbolo.Trick] = Resources.trick;

            gradeTigrinho = new GradeTigrinho
            {
                Dock = DockStyle.Fill,
                Imagens = _imagens
            };
            Controls.Add(gradeTigrinho);
            gradeTigrinho.BringToFront();

            _animacaoMaximo = new AnimacaoGanhoMaximo
            {
                Imagem = Resources.xibungo,
                Visible = false
            };
            _animacaoMaximo.Concluida += AnimacaoMaximo_Concluida;
            Controls.Add(_animacaoMaximo);

            _timerMaximo.Tick += TimerMaximo_Tick;
            Resize += (s, e) => _animacaoMaximo.Bounds = ClientRectangle;
        }

        private void UCTigrinho_Load(object sender, EventArgs e)
        {
            nudAposta.DecimalPlaces = 0;
            nudAposta.Minimum = Sessao.ApostaMinima;

            gradeTigrinho.Mostrar(MotorTigrinho.Girar(1m).Grade);

            lblSaldo.Text = "Saldo: " + Sessao.Saldo.ToString("C");
            lblResultado.Text = Sessao.SemDinheiro
                ? "Sem dinheiro! Volte ao menu e assista um anúncio."
                : "";

            AjustarAposta();
        }

        private void btnGirar_Click(object sender, EventArgs e)
        {
            if (gradeTigrinho.Girando) return;

            decimal aposta = nudAposta.Value;

            if (aposta > Sessao.Saldo)
            {
                MessageBox.Show("Saldo insuficiente para essa aposta.", "Atenção",
                                MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            ResultadoGiro r = MotorTigrinho.Girar(aposta);

            decimal novoSaldo;
            try
            {
                novoSaldo = PartidaRepository.Registrar(Sessao.Id, JogoId, aposta, r.PremioTotal - aposta);
            }
            catch (SqlException ex)
            {
                MessageBox.Show(Conexao.MensagemDeErro(ex), "Erro",
                                MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            decimal saldoAntes = Sessao.Saldo;
            Sessao.Saldo = novoSaldo;

            TravarControles();
            lblResultado.Text = "";
            lblSaldo.Text = "Saldo: " + (saldoAntes - aposta).ToString("C");

            gradeTigrinho.Girar(r.Grade, () => AoTerminarGiro(r));
        }

        private void AoTerminarGiro(ResultadoGiro r)
        {
            lblSaldo.Text = "Saldo: " + Sessao.Saldo.ToString("C");

            if (r.Premiadas.Count == 0)
            {
                lblResultado.Text = "Não foi dessa vez...";
                LiberarControles();
                return;
            }

            gradeTigrinho.Destacar(r.Premiadas.SelectMany(p => MotorTigrinho.Linhas[p.Linha]), r.Jackpot);
            lblResultado.Text = "Prêmio: " + r.PremioTotal.ToString("C");

            if (r.Jackpot)
            {
                _premioMaximo = r.PremioTotal;
                _timerMaximo.Start();
                return;
            }

            LiberarControles();
        }

        private void TimerMaximo_Tick(object sender, EventArgs e)
        {
            _timerMaximo.Stop();
            _animacaoMaximo.Bounds = ClientRectangle;
            _animacaoMaximo.Visible = true;
            _animacaoMaximo.BringToFront();
            _animacaoMaximo.Iniciar(_premioMaximo);
        }

        private void AnimacaoMaximo_Concluida(object sender, EventArgs e)
        {
            LiberarControles();
        }

        private void TravarControles()
        {
            btnGirar.Enabled = false;
            nudAposta.Enabled = false;
            btnVoltar.Enabled = false;
        }

        private void LiberarControles()
        {
            btnVoltar.Enabled = true;
            AjustarAposta();

            if (Sessao.SemDinheiro)
            {
                BeginInvoke(new Action(() =>
                    MessageBox.Show("Acabou o seu dinheiro! Volte ao menu e assista um anúncio para ganhar mais.",
                                    "Sem dinheiro", MessageBoxButtons.OK, MessageBoxIcon.Information)));
            }
        }

        private void AjustarAposta()
        {
            bool semDinheiro = Sessao.SemDinheiro;

            nudAposta.Maximum = Math.Max(nudAposta.Minimum, Math.Min(100, Math.Floor(Sessao.Saldo)));
            if (nudAposta.Value > nudAposta.Maximum)
                nudAposta.Value = nudAposta.Maximum;

            btnGirar.Enabled = !semDinheiro;
            nudAposta.Enabled = !semDinheiro;
        }

        

        private void btnVoltar_Click(object sender, EventArgs e)
        {
            Voltar?.Invoke(this, EventArgs.Empty);
        }

        private void nudAposta_ValueChanged(object sender, EventArgs e)
        {

        }
    }
}