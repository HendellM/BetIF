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

    }
}
