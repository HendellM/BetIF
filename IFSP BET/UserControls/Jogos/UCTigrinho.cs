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
        private const int PausaTurbo = 350;

        public event EventHandler Voltar;

        private readonly Dictionary<Simbolo, Image> _imagens = new Dictionary<Simbolo, Image>();
        private readonly GradeTigrinho gradeTigrinho;
        private readonly AnimacaoGanhoMaximo _animacaoMaximo;
        private readonly Timer _timerMaximo = new Timer { Interval = AtrasoGanhoMaximo };
        private readonly Timer _timerAuto = new Timer { Interval = PausaTurbo };
        private decimal _premioMaximo;
        private bool _autoRodando;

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
            _timerAuto.Tick += TimerAuto_Tick;
            Resize += (s, e) => _animacaoMaximo.Bounds = ClientRectangle;

            Disposed += (s, e) =>
            {
                _timerMaximo.Dispose();
                _timerAuto.Dispose();
            };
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
            if (_autoRodando)
            {
                _autoRodando = false;
                return;
            }

            if (gradeTigrinho.Girando) return;

            _autoRodando = chkTurbo.Checked;
            IniciarGiro();
        }

        private void IniciarGiro()
        {
            decimal aposta = nudAposta.Value;

            if (aposta > Sessao.Saldo)
            {
                _autoRodando = false;
                MessageBox.Show("Saldo insuficiente para essa aposta.", "Atenção",
                                MessageBoxButtons.OK, MessageBoxIcon.Warning);
                LiberarControles();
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
                _autoRodando = false;
                MessageBox.Show(Conexao.MensagemDeErro(ex), "Erro",
                                MessageBoxButtons.OK, MessageBoxIcon.Error);
                LiberarControles();
                return;
            }

            decimal saldoAntes = Sessao.Saldo;
            Sessao.Saldo = novoSaldo;

            TravarControles();
            lblResultado.Text = "";
            lblSaldo.Text = "Saldo: " + (saldoAntes - aposta).ToString("C");

            gradeTigrinho.Turbo = chkTurbo.Checked;
            gradeTigrinho.Girar(r.Grade, () => AoTerminarGiro(r));
        }

        private void AoTerminarGiro(ResultadoGiro r)
        {
            lblSaldo.Text = "Saldo: " + Sessao.Saldo.ToString("C");

            if (r.Premiadas.Count == 0)
            {
                lblResultado.Text = "Não foi dessa vez...";
            }
            else
            {
                gradeTigrinho.Destacar(r.Premiadas.SelectMany(p => MotorTigrinho.Linhas[p.Linha]), r.Jackpot);
                lblResultado.Text = "Prêmio: " + r.PremioTotal.ToString("C");
            }

            if (r.Jackpot)
            {
                _autoRodando = false;
                _premioMaximo = r.PremioTotal;
                _timerMaximo.Start();
                return;
            }

            if (_autoRodando && !Sessao.SemDinheiro && nudAposta.Value <= Sessao.Saldo)
            {
                _timerAuto.Start();
                return;
            }

            _autoRodando = false;
            LiberarControles();
        }

        private void TimerAuto_Tick(object sender, EventArgs e)
        {
            _timerAuto.Stop();

            if (!_autoRodando)
            {
                LiberarControles();
                return;
            }

            IniciarGiro();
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
            btnGirar.Enabled = _autoRodando;
            nudAposta.Enabled = false;
            btnVoltar.Enabled = false;
            chkTurbo.Enabled = false;
        }

        private void LiberarControles()
        {
            chkTurbo.Enabled = true;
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

        protected override bool ProcessCmdKey(ref Message msg, Keys keyData)
        {
            if (keyData == (Keys.Control | Keys.J))
            {
                if (!gradeTigrinho.Girando && !_autoRodando && !_animacaoMaximo.Visible && !_timerMaximo.Enabled)
                {
                    TravarControles();
                    _premioMaximo = Math.Max(nudAposta.Value, 1m) * 150m;
                    TimerMaximo_Tick(this, EventArgs.Empty);
                }

                return true;
            }

            return base.ProcessCmdKey(ref msg, keyData);
        }

        private void btnVoltar_Click(object sender, EventArgs e)
        {
            Voltar?.Invoke(this, EventArgs.Empty);
        }
    }
}