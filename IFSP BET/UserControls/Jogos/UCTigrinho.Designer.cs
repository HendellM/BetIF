namespace IFSP_BET.UserControls.Jogos
{
    partial class UCTigrinho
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
            this.pnlTopo = new System.Windows.Forms.Panel();
            this.pictureBox1 = new System.Windows.Forms.PictureBox();
            this.pnlRodape = new System.Windows.Forms.Panel();
            this.nudAposta = new System.Windows.Forms.NumericUpDown();
            this.btnGirar = new IFSP_BET.UserControls.Jogos.BotaoGirar();
            this.lblResultado = new IFSP_BET.UserControls.Jogos.RotuloDourado();
            this.lblSaldo = new IFSP_BET.UserControls.Jogos.RotuloDourado();
            this.btnVoltar = new IFSP_BET.UserControls.Jogos.BotaoDourado();
            this.chkTurbo = new System.Windows.Forms.CheckBox();
            this.pnlTopo.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.pictureBox1)).BeginInit();
            this.pnlRodape.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.nudAposta)).BeginInit();
            this.SuspendLayout();
            // 
            // pnlTopo
            // 
            this.pnlTopo.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(192)))), ((int)(((byte)(0)))), ((int)(((byte)(0)))));
            this.pnlTopo.Controls.Add(this.pictureBox1);
            this.pnlTopo.Dock = System.Windows.Forms.DockStyle.Top;
            this.pnlTopo.Location = new System.Drawing.Point(0, 0);
            this.pnlTopo.Name = "pnlTopo";
            this.pnlTopo.Size = new System.Drawing.Size(500, 83);
            this.pnlTopo.TabIndex = 1;
            // 
            // pictureBox1
            // 
            this.pictureBox1.Image = global::IFSP_BET.Properties.Resources.xibunguinho;
            this.pictureBox1.Location = new System.Drawing.Point(3, -51);
            this.pictureBox1.Name = "pictureBox1";
            this.pictureBox1.Size = new System.Drawing.Size(499, 197);
            this.pictureBox1.SizeMode = System.Windows.Forms.PictureBoxSizeMode.Zoom;
            this.pictureBox1.TabIndex = 0;
            this.pictureBox1.TabStop = false;
            // 
            // pnlRodape
            // 
            this.pnlRodape.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(192)))), ((int)(((byte)(0)))), ((int)(((byte)(0)))));
            this.pnlRodape.Controls.Add(this.chkTurbo);
            this.pnlRodape.Controls.Add(this.nudAposta);
            this.pnlRodape.Controls.Add(this.btnGirar);
            this.pnlRodape.Controls.Add(this.lblResultado);
            this.pnlRodape.Controls.Add(this.lblSaldo);
            this.pnlRodape.Controls.Add(this.btnVoltar);
            this.pnlRodape.Dock = System.Windows.Forms.DockStyle.Bottom;
            this.pnlRodape.Location = new System.Drawing.Point(0, 517);
            this.pnlRodape.Name = "pnlRodape";
            this.pnlRodape.Size = new System.Drawing.Size(500, 83);
            this.pnlRodape.TabIndex = 4;
            // 
            // nudAposta
            // 
            this.nudAposta.Location = new System.Drawing.Point(389, 25);
            this.nudAposta.Minimum = new decimal(new int[] {
            1,
            0,
            0,
            0});
            this.nudAposta.Name = "nudAposta";
            this.nudAposta.Size = new System.Drawing.Size(66, 20);
            this.nudAposta.TabIndex = 6;
            this.nudAposta.Value = new decimal(new int[] {
            1,
            0,
            0,
            0});
            // 
            // btnGirar
            // 
            this.btnGirar.BackColor = System.Drawing.Color.Transparent;
            this.btnGirar.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnGirar.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnGirar.Location = new System.Drawing.Point(230, 25);
            this.btnGirar.Name = "btnGirar";
            this.btnGirar.Size = new System.Drawing.Size(50, 50);
            this.btnGirar.TabIndex = 5;
            this.btnGirar.Text = "girar";
            this.btnGirar.UseVisualStyleBackColor = true;
            this.btnGirar.Click += new System.EventHandler(this.btnGirar_Click);
            // 
            // lblResultado
            // 
            this.lblResultado.AutoSize = true;
            this.lblResultado.BackColor = System.Drawing.Color.Transparent;
            this.lblResultado.Font = new System.Drawing.Font("Microsoft Sans Serif", 14.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblResultado.Location = new System.Drawing.Point(296, 0);
            this.lblResultado.Name = "lblResultado";
            this.lblResultado.Size = new System.Drawing.Size(87, 24);
            this.lblResultado.TabIndex = 4;
            this.lblResultado.Text = "resultado";
            // 
            // lblSaldo
            // 
            this.lblSaldo.AutoSize = true;
            this.lblSaldo.BackColor = System.Drawing.Color.Transparent;
            this.lblSaldo.Font = new System.Drawing.Font("Microsoft Sans Serif", 14.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblSaldo.Location = new System.Drawing.Point(90, 0);
            this.lblSaldo.Name = "lblSaldo";
            this.lblSaldo.Size = new System.Drawing.Size(55, 24);
            this.lblSaldo.TabIndex = 3;
            this.lblSaldo.Text = "saldo";
            // 
            // btnVoltar
            // 
            this.btnVoltar.BackColor = System.Drawing.Color.Transparent;
            this.btnVoltar.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnVoltar.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnVoltar.Location = new System.Drawing.Point(22, 43);
            this.btnVoltar.Name = "btnVoltar";
            this.btnVoltar.Size = new System.Drawing.Size(75, 23);
            this.btnVoltar.TabIndex = 0;
            this.btnVoltar.Text = "Voltar";
            this.btnVoltar.UseVisualStyleBackColor = true;
            this.btnVoltar.Click += new System.EventHandler(this.btnVoltar_Click);
            // 
            // chkTurbo
            // 
            this.chkTurbo.Appearance = System.Windows.Forms.Appearance.Button;
            this.chkTurbo.AutoSize = true;
            this.chkTurbo.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.chkTurbo.Font = new System.Drawing.Font("Segoe UI", 11.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.chkTurbo.ForeColor = System.Drawing.Color.White;
            this.chkTurbo.Location = new System.Drawing.Point(309, 36);
            this.chkTurbo.Name = "chkTurbo";
            this.chkTurbo.Size = new System.Drawing.Size(60, 30);
            this.chkTurbo.TabIndex = 7;
            this.chkTurbo.Text = "Turbo";
            this.chkTurbo.UseVisualStyleBackColor = true;
            // 
            // UCTigrinho
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.Controls.Add(this.pnlRodape);
            this.Controls.Add(this.pnlTopo);
            this.Name = "UCTigrinho";
            this.Size = new System.Drawing.Size(500, 600);
            this.Load += new System.EventHandler(this.UCTigrinho_Load);
            this.pnlTopo.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.pictureBox1)).EndInit();
            this.pnlRodape.ResumeLayout(false);
            this.pnlRodape.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.nudAposta)).EndInit();
            this.ResumeLayout(false);

        }

        #endregion

        BotaoDourado btnVoltar;
        private System.Windows.Forms.Panel pnlTopo;
        RotuloDourado lblSaldo;
        private System.Windows.Forms.Panel pnlRodape;
        private System.Windows.Forms.NumericUpDown nudAposta;
        BotaoGirar btnGirar;
        RotuloDourado lblResultado;
        private System.Windows.Forms.PictureBox pictureBox1;
        private System.Windows.Forms.CheckBox chkTurbo;
    }
}
