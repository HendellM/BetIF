using IFSP_BET.Services;
using IFSP_BET.UserControls;
using IFSP_BET.UserControls.Autenticação;
using IFSP_BET.UserControls.Principal;
using IFSP_BET.UserControls.Jogos;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace IFSP_BET
{
    public partial class FormPrincipal : Form
    {
        public FormPrincipal()
        {
            InitializeComponent();
        }
        private void FormPrincipal_Shown(object sender, EventArgs e)
        {
            MostrarTela(new UCCarregamento());
            Refresh();
            Thread.Sleep(2000);

            IrParaHome();
        }

        private void IrParaHome()
        {
            var home = new UCHome();
            home.LoginSolicitado += (s, e) => IrParaLogin();
            home.CadastroSolicitado += (s, e) => IrParaCadastro();
            home.AnuncioSolicitado += (s, e) => IrParaAnuncio();
            home.SairSolicitado += (s, e) => { Sessao.Encerrar(); IrParaHome(); };
            home.JogoSolicitado += (s, jogo) => IrParaJogo(jogo);
            MostrarTela(home);
        }
        private void IrParaJogo(string jogo)
        {
            switch (jogo)
            {
                case "tigrinho":
                    IrParaTigrinho();
                    break;
                case "ApostaEsportiva":
                    IrParaApostaEsportiva();
                    break;
                case "CaraCoroa":
                    IrParaCaraCoroa();
                    break;
                case "VinteUm":
                    IrParaVinteUm();
                    break;
                case "Aviator":
                    IrParaAviator();
                    break;
                default:
                    MessageBox.Show("Este jogo ainda não está disponível.");
                    break;
            }
        }

        private void IrParaTigrinho()
        {
            var tigrinho = new UCTigrinho();
            tigrinho.Voltar += (s, e) => IrParaHome();
            MostrarTela(tigrinho);
        }
        private void IrParaApostaEsportiva()
        {
            var jogo = new UCApostaEsportiva();
            jogo.Voltar += (s, e) => IrParaHome();
            MostrarTela(jogo);
        }
        private void IrParaCaraCoroa()
        {
            var jogo = new UCCaraCoroa();
            jogo.Voltar += (s, e) => IrParaHome();
            MostrarTela(jogo);
        }
        private void IrParaVinteUm()
        {
            var jogo = new UCVinteUm();
            jogo.Voltar += (s, e) => IrParaHome();
            MostrarTela(jogo);
        }
        private void IrParaAviator()
        {
            var jogo = new UCAviator();
            jogo.Voltar += (s, e) => IrParaHome();
            MostrarTela(jogo);
        }
        private void IrParaLogin()
        {
            var login = new UCLogin();
            login.LoginRealizado += (s, e) => IrParaHome();
            login.Voltar += (s, e) => IrParaHome();
            login.CriarContaSolicitado += (s, e) => IrParaCadastro();
            MostrarTela(login);
        }

        private void IrParaCadastro()
        {
            var cadastro = new UCCadastro();
            cadastro.CadastroConcluido += (s, e) => IrParaLogin();
            cadastro.Voltar += (s, e) => IrParaHome();
            MostrarTela(cadastro);
        }
        private void IrParaAnuncio()
        {
            var anuncio = new UCAnuncio();
            anuncio.AnuncioConcluido += (s, e) => IrParaHome();
            anuncio.Voltar += (s, e) => IrParaHome();
            MostrarTela(anuncio);
        }
        public void MostrarTela(UserControl novaTela)
        {
            while (panelPrincipal.Controls.Count > 0)
                panelPrincipal.Controls[0].Dispose();

            novaTela.Dock = DockStyle.Fill;
            panelPrincipal.Controls.Add(novaTela);
        }

        private void panelPrincipal_Paint(object sender, PaintEventArgs e)
        {

        }

        private void FormPrincipal_Load(object sender, EventArgs e)
        {

        }
    }
}

