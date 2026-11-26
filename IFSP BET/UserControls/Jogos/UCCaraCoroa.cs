using IFSP_BET.Data;
using IFSP_BET.Properties;
using IFSP_BET.Services;
using Microsoft.Data.SqlClient;
using System;
using System.Diagnostics;
using System.Drawing;
using System.Windows.Forms;

namespace IFSP_BET.UserControls.Jogos
{
    public partial class UCCaraCoroa : UserControl
    {
        private const string NomeDoJogo = "CaraCoroa";
        private const double ChanceEmPe = 0.02;
        private const decimal Multiplicador = 1.9m;
        private const int DuracaoMs = 1600;
        private const int AlturaArremesso = 70;
        private const int TrocaDeFaceMs = 110;

        private enum Lado { Cara, Coroa, EmPe }

        public event EventHandler Voltar;

        private static readonly Random Rnd = new Random();

        private readonly Stopwatch _relogio = new Stopwatch();
        private readonly Image _imagemCara;
        private readonly Image _imagemCoroa;
        private readonly Image _imagemRoubada;

        private int _jogoId;
        private int _topBase;
        private Lado _resultado;
        private bool _ganhou;
        private decimal _premio;

        public UCCaraCoroa()
        {
            InitializeComponent();

            _imagemCara = Resources.cara;
            _imagemCoroa = Resources.coroa;
            _imagemRoubada = Resources.roubada;
        }

        private void UCCaraCoroa_Load(object sender, EventArgs e)
        {
            nudAposta.DecimalPlaces = 0;
            nudAposta.Minimum = Sessao.ApostaMinima;

            picMoeda.Image = _imagemCara;
            lblResultado.Text = "";

            try
            {
                _jogoId = PartidaRepository.IdDoJogo(NomeDoJogo);
            }
            catch (SqlException ex)
            {
                MessageBox.Show(Conexao.MensagemDeErro(ex), "Erro",
                                MessageBoxButtons.OK, MessageBoxIcon.Error);
            }

            CentralizarJogo();
            AtualizarSaldo();
        }

        private void UCCaraCoroa_Resize(object sender, EventArgs e)
        {
            CentralizarJogo();
        }

        private void CentralizarJogo()
        {
            pnlJogo.Left = (ClientSize.Width - pnlJogo.Width) / 2;
        }

        private void nudAposta_ValueChanged(object sender, EventArgs e)
        {
            AtualizarRetorno();
        }

        private void AtualizarRetorno()
        {
            lblRetorno.Text = "Retorno: " + Math.Round(nudAposta.Value * Multiplicador, 2).ToString("C");
        }

        private void AtualizarSaldo()
        {
            lblSaldo.Text = "Saldo: " + Sessao.Saldo.ToString("C");

            nudAposta.Maximum = Math.Max(nudAposta.Minimum, Math.Min(1000m, Math.Floor(Sessao.Saldo)));
            if (nudAposta.Value > nudAposta.Maximum)
                nudAposta.Value = nudAposta.Maximum;

            bool semDinheiro = Sessao.SemDinheiro;
            btnJogar.Enabled = !semDinheiro;
            nudAposta.Enabled = !semDinheiro;
            rdbCara.Enabled = !semDinheiro;
            rdbCoroa.Enabled = !semDinheiro;

            if (semDinheiro)
                lblResultado.Text = "Sem dinheiro! Volte ao menu e assista um anúncio.";

            AtualizarRetorno();
        }

        private void TravarControles(bool travar)
        {
            btnJogar.Enabled = !travar;
            btnVoltar.Enabled = !travar;
            nudAposta.Enabled = !travar;
            rdbCara.Enabled = !travar;
            rdbCoroa.Enabled = !travar;
        }

        private static Lado Sortear()
        {
            double sorteio = Rnd.NextDouble();

            if (sorteio < ChanceEmPe)
                return Lado.EmPe;

            return sorteio < ChanceEmPe + (1.0 - ChanceEmPe) / 2.0 ? Lado.Cara : Lado.Coroa;
        }

        private Image ImagemDe(Lado lado)
        {
            switch (lado)
            {
                case Lado.Cara: return _imagemCara;
                case Lado.Coroa: return _imagemCoroa;
                default: return _imagemRoubada;
            }
        }

        private static string NomeDe(Lado lado)
        {
            switch (lado)
            {
                case Lado.Cara: return "CARA";
                case Lado.Coroa: return "COROA";
                default: return "ROUBADA";
            }
        }

        private void btnJogar_Click(object sender, EventArgs e)
        {
            if (tmrMoeda.Enabled) return;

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

            Lado escolhido = rdbCara.Checked ? Lado.Cara : Lado.Coroa;

            _resultado = Sortear();
            _ganhou = _resultado == escolhido;
            _premio = _ganhou ? Math.Round(aposta * Multiplicador, 2) : 0m;

            decimal novoSaldo;
            try
            {
                novoSaldo = PartidaRepository.Registrar(Sessao.Id, _jogoId, aposta, _premio - aposta);
            }
            catch (SqlException ex)
            {
                MessageBox.Show(Conexao.MensagemDeErro(ex), "Erro",
                                MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            decimal saldoAntes = Sessao.Saldo;
            Sessao.Saldo = novoSaldo;
            lblSaldo.Text = "Saldo: " + (saldoAntes - aposta).ToString("C");

            TravarControles(true);
            lblResultado.Text = "";
            _topBase = picMoeda.Top;
            _relogio.Restart();
            tmrMoeda.Start();
        }

        private void tmrMoeda_Tick(object sender, EventArgs e)
        {
            long ms = _relogio.ElapsedMilliseconds;
            double t = ms / (double)DuracaoMs;

            if (t >= 1.0)
            {
                tmrMoeda.Stop();
                picMoeda.Top = _topBase;
                picMoeda.Image = ImagemDe(_resultado);
                MostrarResultado();
                return;
            }

            int altura = Math.Min(AlturaArremesso, _topBase);
            picMoeda.Top = _topBase - (int)(4 * altura * t * (1 - t));
            picMoeda.Image = (ms / TrocaDeFaceMs) % 2 == 0 ? _imagemCara : _imagemCoroa;
        }

        private void MostrarResultado()
        {
            TravarControles(false);
            AtualizarSaldo();

            if (_resultado == Lado.EmPe)
                lblResultado.Text = "Ops, roubaram sua moeda.";
            else if (_ganhou)
                lblResultado.Text = "Deu " + NomeDe(_resultado) + "! Você ganhou " + _premio.ToString("C");
            else
                lblResultado.Text = "Deu " + NomeDe(_resultado) + ". Você perdeu.";

            if (Sessao.SemDinheiro)
            {
                BeginInvoke(new Action(() =>
                    MessageBox.Show("Acabou o seu dinheiro! Volte ao menu e assista um anúncio para ganhar mais.",
                                    "Sem dinheiro", MessageBoxButtons.OK, MessageBoxIcon.Information)));
            }
        }

        private void btnVoltar_Click(object sender, EventArgs e)
        {
            Voltar?.Invoke(this, EventArgs.Empty);
        }

        private void rdbCoroa_CheckedChanged(object sender, EventArgs e)
        {

        }

        private void lblSaldo_Click(object sender, EventArgs e)
        {

        }
    }
}