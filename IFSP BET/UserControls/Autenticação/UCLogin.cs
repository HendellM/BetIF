using IFSP_BET.Data;
using IFSP_BET.Models;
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

namespace IFSP_BET.UserControls.Autenticação
{
    public partial class UCLogin : UserControl
    {
        public event EventHandler LoginRealizado;
        public event EventHandler Voltar;
        public event EventHandler CriarContaSolicitado;
        public UCLogin()
        {
            InitializeComponent();
        }

        private void UCLogin_Load(object sender, EventArgs e)
        {

        }

        private void txtNome_TextChanged(object sender, EventArgs e)
        {

        }

        private void btnVoltar_Click(object sender, EventArgs e)
        {
            Voltar?.Invoke(this, EventArgs.Empty);
        }

        private void btnEntrar_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(txtNome.Text) || string.IsNullOrWhiteSpace(txtSenha.Text))
            {
                MessageBox.Show("Preencha nome e senha.", "Atenção",
                                MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            try
            {
                Usuario usuario = UsuarioRepository.Login(txtNome.Text.Trim(), txtSenha.Text);
                Sessao.Iniciar(usuario);
                LoginRealizado?.Invoke(this, EventArgs.Empty);
            }
            catch (SqlException ex)
            {
                MessageBox.Show(Conexao.MensagemDeErro(ex), "Erro",
                                MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void lnkCadastro_LinkClicked(object sender, LinkLabelLinkClickedEventArgs e)
        {
            CriarContaSolicitado?.Invoke(this, EventArgs.Empty);
        }

        private void lnkEsqueceu_LinkClicked(object sender, LinkLabelLinkClickedEventArgs e)
        {
            MessageBox.Show("Se ferrou! Vai ter que criar outra", "Já era",
                                MessageBoxButtons.OK, MessageBoxIcon.Error);
        }
    }
}
