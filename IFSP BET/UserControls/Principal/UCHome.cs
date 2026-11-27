using IFSP_BET.Data;
using IFSP_BET.Services;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using Microsoft.Data.SqlClient;

namespace IFSP_BET.UserControls.Principal
{
    public partial class UCHome : UserControl
    {
        public event EventHandler LoginSolicitado;
        public event EventHandler CadastroSolicitado;
        public UCHome()
        {
            InitializeComponent();
            AtualizarCabecalho();

            btnEntrar.FlatStyle = FlatStyle.Flat;
            btnEntrar.FlatAppearance.BorderSize = 0;

            btnEntrar.BackColor = Color.White;
            btnEntrar.ForeColor = Color.FromArgb(36, 122, 72);

            btnEntrar.Font = new Font("Segoe UI", 11, FontStyle.Bold);
            btnEntrar.Cursor = Cursors.Hand;

            pbFoto.SizeMode = PictureBoxSizeMode.StretchImage;

            ConfigurarRanking(lvRanking);

            _timerRanking.Tick += (s, e) => AtualizarRanking();
            _timerRanking.Start();
            Disposed += (s, e) => _timerRanking.Dispose();

            AtualizarRanking();
        }
        private void btnEntrar_Click(object sender, EventArgs e)
        {
            LoginSolicitado?.Invoke(this, EventArgs.Empty);
        }

        private void btnCadastrar_Click(object sender, EventArgs e)
        {
            CadastroSolicitado?.Invoke(this, EventArgs.Empty);
        }
        public void AtualizarCabecalho()
        {
            pnlVisitante.Visible = !Sessao.Logado;
            pnlUsuario.Visible = Sessao.Logado;
            btnAnuncio.Visible = Sessao.SemDinheiro;

            if (Sessao.Logado)
            {
                lbNome.Text = Sessao.Nome;
                lbSaldo.Text = Sessao.Saldo.ToString("C"); 
                pbFoto.Image = Sessao.Foto;
                btnSair.Visible = Sessao.Logado;
            }
        }
        private void Jogo_Click(object sender, EventArgs e)
        {
            if (!Sessao.Logado)
            {
                MessageBox.Show("Para acessar o jogo, você precisa fazer login.",
                                "Login necessário",
                                MessageBoxButtons.OK,
                                MessageBoxIcon.Information);
                return;
            }

            JogoSolicitado?.Invoke(this, Convert.ToString(((Button)sender).Tag));
        }
        private void button2_Click(object sender, EventArgs e)
        {

        }

        private void tableLayoutPanel1_Paint(object sender, PaintEventArgs e)
        {

        }

        private void tableLayoutPanel1_Paint_1(object sender, PaintEventArgs e)
        {

        }

        private void UCHome_Load(object sender, EventArgs e)
        {

        }

        private void panel2_Paint(object sender, PaintEventArgs e)
        {

        }

        private void button1_Click(object sender, EventArgs e)
        {

        }

        private void panel1_Paint(object sender, PaintEventArgs e)
        {

        }

        private void btn6_Click(object sender, EventArgs e)
        {

        }

        private void lbSaldo_Click(object sender, EventArgs e)
        {

        }
        public event EventHandler AnuncioSolicitado;

        private void btnAnuncio_Click(object sender, EventArgs e)
        {
            AnuncioSolicitado?.Invoke(this, EventArgs.Empty);
        }

        public event EventHandler SairSolicitado;
        public event EventHandler<string> JogoSolicitado;
        private void btnSair_Click(object sender, EventArgs e)
        {
            SairSolicitado?.Invoke(this, EventArgs.Empty);
        }
        private readonly Timer _timerRanking = new Timer { Interval = 5000 };

        private static void ConfigurarRanking(ListView lista)
        {
            lista.View = View.Details;
            lista.FullRowSelect = true;
            lista.HeaderStyle = ColumnHeaderStyle.Nonclickable;
            lista.Columns.Clear();
            lista.Columns.Add("#", 36);
            lista.Columns.Add("Jogador", 150);
            lista.Columns.Add("Saldo", 110, HorizontalAlignment.Right);
            lista.Columns.Add("Jogos", 60, HorizontalAlignment.Right);
        }

        private void AtualizarRanking()
        {
            try
            {
                DataTable tabela = UsuarioRepository.RankingSaldo();

                lvRanking.BeginUpdate();
                lvRanking.Items.Clear();

                int posicao = 1;
                foreach (DataRow linha in tabela.Rows)
                {
                    string nome = Convert.ToString(linha["Jogador"]);

                    var item = new ListViewItem(posicao.ToString());
                    item.SubItems.Add(nome);
                    item.SubItems.Add(Convert.ToDecimal(linha["Saldo"]).ToString("C"));
                    item.SubItems.Add(Convert.ToString(linha["Partidas"]));

                    if (Sessao.Logado && nome == Sessao.Nome)
                    {
                        item.Font = new Font(lvRanking.Font, FontStyle.Bold);
                        item.BackColor = Color.FromArgb(220, 238, 227);
                    }

                    lvRanking.Items.Add(item);
                    posicao++;
                }

                lvRanking.EndUpdate();
            }
            catch (SqlException)
            {
            }
        }

        private void pnlRanking_Paint(object sender, PaintEventArgs e)
        {

        }

        private void lvRanking_SelectedIndexChanged(object sender, EventArgs e)
        {

        }
    }
}
