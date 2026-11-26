namespace IFSP_BET.UserControls.Jogos
{
    partial class UCVinteUm
    {
        /// <summary> 
        /// Variável de designer necessária.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary> 
        /// Limpar os recursos que estão sendo usados.
        /// </summary>
        /// <param name="disposing">true se for necessário descartar os recursos gerenciados; caso contrário, false.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Código gerado pelo Designer de Componentes

        /// <summary> 
        /// Método necessário para suporte ao Designer - não modifique 
        /// o conteúdo deste método com o editor de código.
        /// </summary>
        private void InitializeComponent()
        {
            this.panelRodape = new System.Windows.Forms.Panel();
            this.lblSaldo = new System.Windows.Forms.Label();
            this.btnPedir = new System.Windows.Forms.Button();
            this.btnParar = new System.Windows.Forms.Button();
            this.btnIniciar = new System.Windows.Forms.Button();
            this.btnVoltar = new System.Windows.Forms.Button();
            this.nudAposta = new System.Windows.Forms.NumericUpDown();
            this.lblValor = new System.Windows.Forms.Label();
            this.lblMensagem = new System.Windows.Forms.Label();
            this.picDealer = new System.Windows.Forms.PictureBox();
            this.pnlMesa = new System.Windows.Forms.Panel();
            this.panelRodape.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.nudAposta)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.picDealer)).BeginInit();
            this.SuspendLayout();
            // 
            // panelRodape
            // 
            this.panelRodape.BackColor = System.Drawing.Color.Maroon;
            this.panelRodape.Controls.Add(this.lblSaldo);
            this.panelRodape.Controls.Add(this.btnPedir);
            this.panelRodape.Controls.Add(this.btnParar);
            this.panelRodape.Controls.Add(this.btnIniciar);
            this.panelRodape.Controls.Add(this.btnVoltar);
            this.panelRodape.Controls.Add(this.nudAposta);
            this.panelRodape.Controls.Add(this.lblValor);
            this.panelRodape.Dock = System.Windows.Forms.DockStyle.Bottom;
            this.panelRodape.Location = new System.Drawing.Point(0, 484);
            this.panelRodape.Name = "panelRodape";
            this.panelRodape.Size = new System.Drawing.Size(500, 116);
            this.panelRodape.TabIndex = 2;
            // 
            // lblSaldo
            // 
            this.lblSaldo.Font = new System.Drawing.Font("Segoe UI", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblSaldo.ForeColor = System.Drawing.Color.White;
            this.lblSaldo.Location = new System.Drawing.Point(270, 12);
            this.lblSaldo.Name = "lblSaldo";
            this.lblSaldo.Size = new System.Drawing.Size(227, 23);
            this.lblSaldo.TabIndex = 1;
            this.lblSaldo.Text = "Saldo";
            this.lblSaldo.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // btnPedir
            // 
            this.btnPedir.BackColor = System.Drawing.Color.Maroon;
            this.btnPedir.FlatAppearance.BorderColor = System.Drawing.Color.White;
            this.btnPedir.FlatAppearance.BorderSize = 3;
            this.btnPedir.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnPedir.Font = new System.Drawing.Font("Segoe UI", 11.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnPedir.ForeColor = System.Drawing.Color.White;
            this.btnPedir.Location = new System.Drawing.Point(137, 82);
            this.btnPedir.Name = "btnPedir";
            this.btnPedir.Size = new System.Drawing.Size(106, 31);
            this.btnPedir.TabIndex = 7;
            this.btnPedir.Text = "Pedir";
            this.btnPedir.UseVisualStyleBackColor = false;
            this.btnPedir.Click += new System.EventHandler(this.btnPedir_Click);
            // 
            // btnParar
            // 
            this.btnParar.BackColor = System.Drawing.Color.Maroon;
            this.btnParar.FlatAppearance.BorderColor = System.Drawing.Color.White;
            this.btnParar.FlatAppearance.BorderSize = 3;
            this.btnParar.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnParar.Font = new System.Drawing.Font("Segoe UI", 11.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnParar.ForeColor = System.Drawing.Color.White;
            this.btnParar.Location = new System.Drawing.Point(264, 82);
            this.btnParar.Name = "btnParar";
            this.btnParar.Size = new System.Drawing.Size(106, 31);
            this.btnParar.TabIndex = 6;
            this.btnParar.Text = "Parar";
            this.btnParar.UseVisualStyleBackColor = false;
            this.btnParar.Click += new System.EventHandler(this.btnParar_Click);
            // 
            // btnIniciar
            // 
            this.btnIniciar.BackColor = System.Drawing.Color.Transparent;
            this.btnIniciar.FlatAppearance.BorderColor = System.Drawing.Color.White;
            this.btnIniciar.FlatAppearance.BorderSize = 3;
            this.btnIniciar.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnIniciar.Font = new System.Drawing.Font("Segoe UI", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnIniciar.ForeColor = System.Drawing.Color.White;
            this.btnIniciar.ImageAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.btnIniciar.Location = new System.Drawing.Point(137, 41);
            this.btnIniciar.Name = "btnIniciar";
            this.btnIniciar.Size = new System.Drawing.Size(233, 35);
            this.btnIniciar.TabIndex = 5;
            this.btnIniciar.Text = "Jogar";
            this.btnIniciar.UseVisualStyleBackColor = false;
            this.btnIniciar.Click += new System.EventHandler(this.btnIniciar_Click);
            // 
            // btnVoltar
            // 
            this.btnVoltar.BackColor = System.Drawing.Color.White;
            this.btnVoltar.FlatAppearance.BorderColor = System.Drawing.Color.White;
            this.btnVoltar.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnVoltar.Location = new System.Drawing.Point(7, 87);
            this.btnVoltar.Name = "btnVoltar";
            this.btnVoltar.Size = new System.Drawing.Size(62, 23);
            this.btnVoltar.TabIndex = 3;
            this.btnVoltar.Text = "Voltar";
            this.btnVoltar.UseVisualStyleBackColor = false;
            this.btnVoltar.Click += new System.EventHandler(this.btnVoltar_Click);
            // 
            // nudAposta
            // 
            this.nudAposta.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.nudAposta.Location = new System.Drawing.Point(95, 9);
            this.nudAposta.Maximum = new decimal(new int[] {
            1000,
            0,
            0,
            0});
            this.nudAposta.Name = "nudAposta";
            this.nudAposta.Size = new System.Drawing.Size(80, 26);
            this.nudAposta.TabIndex = 4;
            this.nudAposta.TextAlign = System.Windows.Forms.HorizontalAlignment.Center;
            this.nudAposta.Value = new decimal(new int[] {
            5,
            0,
            0,
            0});
            // 
            // lblValor
            // 
            this.lblValor.Font = new System.Drawing.Font("Segoe UI", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblValor.ForeColor = System.Drawing.Color.White;
            this.lblValor.Location = new System.Drawing.Point(3, 9);
            this.lblValor.Name = "lblValor";
            this.lblValor.Size = new System.Drawing.Size(100, 23);
            this.lblValor.TabIndex = 3;
            this.lblValor.Text = "Valor(R$):";
            this.lblValor.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // lblMensagem
            // 
            this.lblMensagem.BackColor = System.Drawing.Color.Transparent;
            this.lblMensagem.Font = new System.Drawing.Font("Segoe UI", 14.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblMensagem.ForeColor = System.Drawing.Color.Gold;
            this.lblMensagem.Location = new System.Drawing.Point(2, 119);
            this.lblMensagem.Name = "lblMensagem";
            this.lblMensagem.Size = new System.Drawing.Size(500, 31);
            this.lblMensagem.TabIndex = 8;
            this.lblMensagem.Text = "Mensagem";
            this.lblMensagem.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            this.lblMensagem.Click += new System.EventHandler(this.lblMensagem_Click);
            // 
            // picDealer
            // 
            this.picDealer.BackColor = System.Drawing.Color.Transparent;
            this.picDealer.Location = new System.Drawing.Point(147, 117);
            this.picDealer.Name = "picDealer";
            this.picDealer.Size = new System.Drawing.Size(212, 207);
            this.picDealer.SizeMode = System.Windows.Forms.PictureBoxSizeMode.Zoom;
            this.picDealer.TabIndex = 0;
            this.picDealer.TabStop = false;
            this.picDealer.Click += new System.EventHandler(this.picDealer_Click);
            // 
            // pnlMesa
            // 
            this.pnlMesa.BackColor = System.Drawing.Color.Transparent;
            this.pnlMesa.Location = new System.Drawing.Point(0, 308);
            this.pnlMesa.Name = "pnlMesa";
            this.pnlMesa.Size = new System.Drawing.Size(500, 179);
            this.pnlMesa.TabIndex = 4;
            this.pnlMesa.Paint += new System.Windows.Forms.PaintEventHandler(this.pnlMesa_Paint);
            // 
            // UCVinteUm
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackgroundImage = global::IFSP_BET.Properties.Resources.boteco_escuro;
            this.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Stretch;
            this.Controls.Add(this.lblMensagem);
            this.Controls.Add(this.picDealer);
            this.Controls.Add(this.pnlMesa);
            this.Controls.Add(this.panelRodape);
            this.DoubleBuffered = true;
            this.Name = "UCVinteUm";
            this.Size = new System.Drawing.Size(500, 600);
            this.Load += new System.EventHandler(this.UCVinteUm_Load);
            this.panelRodape.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.nudAposta)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.picDealer)).EndInit();
            this.ResumeLayout(false);

        }

        #endregion
        private System.Windows.Forms.Panel panelRodape;
        private System.Windows.Forms.NumericUpDown nudAposta;
        private System.Windows.Forms.Label lblValor;
        private System.Windows.Forms.Button btnPedir;
        private System.Windows.Forms.Button btnParar;
        private System.Windows.Forms.Button btnIniciar;
        private System.Windows.Forms.Button btnVoltar;
        private System.Windows.Forms.Panel pnlMesa;
        private System.Windows.Forms.PictureBox picDealer;
        private System.Windows.Forms.Label lblMensagem;
        private System.Windows.Forms.Label lblSaldo;
    }
}
