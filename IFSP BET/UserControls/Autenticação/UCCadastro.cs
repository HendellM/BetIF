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
using IFSP_BET.Data;
using IFSP_BET.Models;

namespace IFSP_BET.UserControls.Autenticação
{
    public partial class UCCadastro : UserControl
    {
        public UCCadastro()
        {
            InitializeComponent();
        }
        public event EventHandler CadastroConcluido;
        public event EventHandler Voltar;

        private string _caminhoFoto;

        private void btnEscolherFoto_Click(object sender, EventArgs e)
        {
            using (var dlg = new OpenFileDialog())
            {
                dlg.Filter = "Imagens|*.png;*.jpg;*.jpeg";
                if (dlg.ShowDialog() != DialogResult.OK) return;

                _caminhoFoto = dlg.FileName;

                using (var original = Image.FromFile(_caminhoFoto))
                    picFoto.Image = new Bitmap(original);
            }
        }

        private void btnCadastrar_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(txtNome.Text) || string.IsNullOrWhiteSpace(txtSenha.Text))
            {
                MessageBox.Show("Preencha nome e senha.");
                return;
            }
            if (txtSenha.Text != txtConfirmarSenha.Text)
            {
                MessageBox.Show("As senhas não conferem.");
                return;
            }
            if (_caminhoFoto == null)
            {
                MessageBox.Show("Escolha uma foto de perfil.");
                return;
            }

            try
            {
                byte[] foto = ImagemUtil.ParaBytes(picFoto.Image);
                UsuarioRepository.Cadastrar(txtNome.Text.Trim(), txtSenha.Text, foto);

                MessageBox.Show("Cadastro realizado! Agora faça login.");
                CadastroConcluido?.Invoke(this, EventArgs.Empty);
            }
            catch (SqlException ex)
            {
                MessageBox.Show(Conexao.MensagemDeErro(ex), "Erro",
                                MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btnVoltar_Click(object sender, EventArgs e)
        {
            Voltar?.Invoke(this, EventArgs.Empty);
        }

        private void logo_Click(object sender, EventArgs e)
        {

        }

        private void UCCadastro_Load(object sender, EventArgs e)
        {

        }
    }
}
