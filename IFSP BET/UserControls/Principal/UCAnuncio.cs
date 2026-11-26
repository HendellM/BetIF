using IFSP_BET.Data;
using IFSP_BET.Services;
using Microsoft.Data.SqlClient;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace IFSP_BET.UserControls.Principal
{
    public partial class UCAnuncio : UserControl
    {
        private const decimal Recompensa = 20m;

        public event EventHandler AnuncioConcluido;
        public event EventHandler Voltar;

        private bool _creditado;

        public UCAnuncio()
        {
            InitializeComponent();
        }

        private void UCAnuncio_Load(object sender, EventArgs e)
        {

            string pasta = Path.Combine(Application.StartupPath, "Resources", "Videos");
            string[] videos = Directory.Exists(pasta)
                ? Directory.GetFiles(pasta, "*.mp4")
                : new string[0];

            if (videos.Length == 0)
            {
                MessageBox.Show("Nenhum vídeo encontrado em:\n" + pasta, "Erro",
                                MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;  
            }

            string escolhido = videos[new Random().Next(videos.Length)];

            player.uiMode = "none";              
            player.enableContextMenu = false;    
            player.URL = escolhido;              
        }

        private void player_PlayStateChange(object sender,
            AxWMPLib._WMPOCXEvents_PlayStateChangeEvent e)
        {
            if (e.newState != 8 || _creditado) return;   
            _creditado = true;


            BeginInvoke(new Action(Creditar));
        }

        private void Creditar()
        {
            try
            {
                Sessao.Saldo = AnuncioRepository.Creditar(Sessao.Id, Recompensa);

                MessageBox.Show("Você ganhou " + Recompensa.ToString("C") + "!\n" +
                                "Saldo: " + Sessao.Saldo.ToString("C"),
                                "Anúncio concluído",
                                MessageBoxButtons.OK, MessageBoxIcon.Information);

                AnuncioConcluido?.Invoke(this, EventArgs.Empty);
            }
            catch (SqlException ex)
            {
                MessageBox.Show(Conexao.MensagemDeErro(ex), "Erro",
                                MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btnVoltar_Click(object sender, EventArgs e)
        {
            player.Ctlcontrols.stop();
            Voltar?.Invoke(this, EventArgs.Empty);
        }

        private void axWindowsMediaPlayer1_Enter(object sender, EventArgs e)
        {

        }

    }
}
