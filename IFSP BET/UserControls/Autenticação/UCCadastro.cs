using IFSP_BET.Data;
using IFSP_BET.Models;
using Microsoft.Data.SqlClient;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Text.RegularExpressions;
using System.Threading.Tasks;
using System.Windows.Forms;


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
        private static string ValidarNome(string nome)
        {
            if (nome.Length < 3 || nome.Length > 20)
                return "O nome deve ter de 3 a 20 caracteres.";

            if (!Regex.IsMatch(nome, "^[A-Za-z0-9_]+$"))
                return "O nome só pode ter letras, números e _ (sem espaços ou acentos).";

            if (!char.IsLetter(nome[0]))
                return "O nome deve começar com uma letra.";

            return null;
        }

        private static string ValidarSenha(string senha, string nome)
        {
            if (senha.Length < 8 || senha.Length > 30)
                return "A senha deve ter de 8 a 30 caracteres.";

            if (!Regex.IsMatch(senha, "^[!-~]+$"))
                return "A senha só pode ter caracteres visíveis, sem espaços ou acentos.";

            if (!Regex.IsMatch(senha, "[a-z]"))
                return "A senha precisa de uma letra minúscula.";

            if (!Regex.IsMatch(senha, "[A-Z]"))
                return "A senha precisa de uma letra maiúscula.";

            if (!Regex.IsMatch(senha, "[0-9]"))
                return "A senha precisa de um número.";

            if (!Regex.IsMatch(senha, "[^A-Za-z0-9]"))
                return "A senha precisa de um caractere especial, como @ # $ ! ou %.";

            if (nome.Length > 0 && senha.IndexOf(nome, StringComparison.OrdinalIgnoreCase) >= 0)
                return "A senha não pode conter o nome de usuário.";

            return null;
        }

        private static string Marca(bool ok)
        {
            return ok ? "[x] " : "[ ] ";
        }

        private void CamposAlterados(object sender, EventArgs e)
        {
            string senha = txtSenha.Text;
            string nome = txtNome.Text.Trim();

            bool tamanho = senha.Length >= 8 && senha.Length <= 30;
            bool visiveis = senha.Length == 0 || Regex.IsMatch(senha, "^[!-~]+$");
            bool semNome = nome.Length == 0 || senha.IndexOf(nome, StringComparison.OrdinalIgnoreCase) < 0;

            lblRegras.Text =
                Marca(tamanho && visiveis) + "8 a 30 caracteres, sem espaços  " + Environment.NewLine
                + Marca(semNome) + "sem o nome" + Environment.NewLine
                + Marca(Regex.IsMatch(senha, "[a-z]")) + "minúscula  " + Environment.NewLine
                + Marca(Regex.IsMatch(senha, "[A-Z]")) + "maiúscula" + Environment.NewLine
                + Marca(Regex.IsMatch(senha, "[0-9]")) + "número  " + Environment.NewLine
                + Marca(Regex.IsMatch(senha, "[^A-Za-z0-9]")) + "caractere especial";
        }

        private void btnCadastrar_Click(object sender, EventArgs e)
        {
            string nome = txtNome.Text.Trim();
            string senha = txtSenha.Text;

            string erro = ValidarNome(nome) ?? ValidarSenha(senha, nome);
            if (erro != null)
            {
                MessageBox.Show(erro, "Atenção", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            if (senha != txtConfirmarSenha.Text)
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
                UsuarioRepository.Cadastrar(nome, senha, foto);

                MessageBox.Show("Cadastro realizado! Agora faça login.");
                CadastroConcluido?.Invoke(this, EventArgs.Empty);
            }
            catch (SqlException ex)
            {
                MessageBox.Show(Conexao.MensagemDeErro(ex), "Erro",
                                MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void lblRegras_Click(object sender, EventArgs e)
        {

        }
    }
}
