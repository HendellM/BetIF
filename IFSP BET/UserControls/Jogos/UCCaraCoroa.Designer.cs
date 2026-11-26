namespace IFSP_BET.UserControls.Jogos
{
    partial class UCCaraCoroa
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
            this.components = new System.ComponentModel.Container();
            this.pnlTopo = new System.Windows.Forms.Panel();
            this.lblSaldo = new System.Windows.Forms.Label();
            this.picLogo = new System.Windows.Forms.PictureBox();
            this.pnlRodape = new System.Windows.Forms.Panel();
            this.btnJogar = new System.Windows.Forms.Button();
            this.btnVoltar = new System.Windows.Forms.Button();
            this.lblRetorno = new System.Windows.Forms.Label();
            this.nudAposta = new System.Windows.Forms.NumericUpDown();
            this.lblValor = new System.Windows.Forms.Label();
            this.pnlJogo = new System.Windows.Forms.Panel();
            this.rdbCara = new System.Windows.Forms.RadioButton();
            this.rdbCoroa = new System.Windows.Forms.RadioButton();
            this.lblResultado = new System.Windows.Forms.Label();
            this.picMoeda = new System.Windows.Forms.PictureBox();
            this.tmrMoeda = new System.Windows.Forms.Timer(this.components);
            this.pnlTopo.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.picLogo)).BeginInit();
            this.pnlRodape.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.nudAposta)).BeginInit();
            this.pnlJogo.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.picMoeda)).BeginInit();
            this.SuspendLayout();
            // 
            // pnlTopo
            // 
            this.pnlTopo.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(120)))), ((int)(((byte)(203)))), ((int)(((byte)(209)))));
            this.pnlTopo.Controls.Add(this.lblSaldo);
            this.pnlTopo.Controls.Add(this.picLogo);
            this.pnlTopo.Dock = System.Windows.Forms.DockStyle.Top;
            this.pnlTopo.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(192)))), ((int)(((byte)(0)))), ((int)(((byte)(0)))));
            this.pnlTopo.Location = new System.Drawing.Point(0, 0);
            this.pnlTopo.Name = "pnlTopo";
            this.pnlTopo.Size = new System.Drawing.Size(500, 100);
            this.pnlTopo.TabIndex = 0;
            // 
            // lblSaldo
            // 
            this.lblSaldo.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.lblSaldo.Font = new System.Drawing.Font("Segoe UI", 11.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblSaldo.ForeColor = System.Drawing.Color.Black;
            this.lblSaldo.Location = new System.Drawing.Point(250, 0);
            this.lblSaldo.Name = "lblSaldo";
            this.lblSaldo.Size = new System.Drawing.Size(208, 100);
            this.lblSaldo.TabIndex = 1;
            this.lblSaldo.Text = "label1";
            this.lblSaldo.TextAlign = System.Drawing.ContentAlignment.MiddleRight;
            this.lblSaldo.Click += new System.EventHandler(this.lblSaldo_Click);
            // 
            // picLogo
            // 
            this.picLogo.Image = global::IFSP_BET.Properties.Resources.cara_ou_coroa_logo1;
            this.picLogo.Location = new System.Drawing.Point(13, 18);
            this.picLogo.Name = "picLogo";
            this.picLogo.Size = new System.Drawing.Size(222, 67);
            this.picLogo.SizeMode = System.Windows.Forms.PictureBoxSizeMode.Zoom;
            this.picLogo.TabIndex = 0;
            this.picLogo.TabStop = false;
            // 
            // pnlRodape
            // 
            this.pnlRodape.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(120)))), ((int)(((byte)(203)))), ((int)(((byte)(209)))));
            this.pnlRodape.Controls.Add(this.btnJogar);
            this.pnlRodape.Controls.Add(this.btnVoltar);
            this.pnlRodape.Controls.Add(this.lblRetorno);
            this.pnlRodape.Controls.Add(this.nudAposta);
            this.pnlRodape.Controls.Add(this.lblValor);
            this.pnlRodape.Dock = System.Windows.Forms.DockStyle.Bottom;
            this.pnlRodape.Location = new System.Drawing.Point(0, 500);
            this.pnlRodape.Name = "pnlRodape";
            this.pnlRodape.Size = new System.Drawing.Size(500, 100);
            this.pnlRodape.TabIndex = 3;
            // 
            // btnJogar
            // 
            this.btnJogar.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.btnJogar.BackColor = System.Drawing.Color.White;
            this.btnJogar.FlatAppearance.BorderColor = System.Drawing.Color.White;
            this.btnJogar.FlatAppearance.BorderSize = 2;
            this.btnJogar.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnJogar.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnJogar.ForeColor = System.Drawing.Color.Black;
            this.btnJogar.Location = new System.Drawing.Point(119, 46);
            this.btnJogar.Name = "btnJogar";
            this.btnJogar.Size = new System.Drawing.Size(260, 40);
            this.btnJogar.TabIndex = 4;
            this.btnJogar.Text = "Jogar";
            this.btnJogar.UseVisualStyleBackColor = false;
            this.btnJogar.Click += new System.EventHandler(this.btnJogar_Click);
            // 
            // btnVoltar
            // 
            this.btnVoltar.BackColor = System.Drawing.Color.White;
            this.btnVoltar.FlatAppearance.BorderColor = System.Drawing.Color.White;
            this.btnVoltar.FlatAppearance.BorderSize = 2;
            this.btnVoltar.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnVoltar.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnVoltar.ForeColor = System.Drawing.Color.Black;
            this.btnVoltar.Location = new System.Drawing.Point(13, 59);
            this.btnVoltar.Name = "btnVoltar";
            this.btnVoltar.Size = new System.Drawing.Size(50, 25);
            this.btnVoltar.TabIndex = 3;
            this.btnVoltar.Text = "Voltar";
            this.btnVoltar.UseVisualStyleBackColor = false;
            this.btnVoltar.Click += new System.EventHandler(this.btnVoltar_Click);
            // 
            // lblRetorno
            // 
            this.lblRetorno.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.lblRetorno.Font = new System.Drawing.Font("Segoe UI", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblRetorno.ForeColor = System.Drawing.Color.Black;
            this.lblRetorno.Location = new System.Drawing.Point(321, 5);
            this.lblRetorno.Name = "lblRetorno";
            this.lblRetorno.Size = new System.Drawing.Size(168, 21);
            this.lblRetorno.TabIndex = 2;
            this.lblRetorno.Text = "Retorno:";
            // 
            // nudAposta
            // 
            this.nudAposta.Font = new System.Drawing.Font("Microsoft Sans Serif", 11.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.nudAposta.Location = new System.Drawing.Point(105, 9);
            this.nudAposta.Maximum = new decimal(new int[] {
            1000,
            0,
            0,
            0});
            this.nudAposta.Minimum = new decimal(new int[] {
            1,
            0,
            0,
            0});
            this.nudAposta.Name = "nudAposta";
            this.nudAposta.Size = new System.Drawing.Size(96, 24);
            this.nudAposta.TabIndex = 1;
            this.nudAposta.TextAlign = System.Windows.Forms.HorizontalAlignment.Center;
            this.nudAposta.Value = new decimal(new int[] {
            1,
            0,
            0,
            0});
            this.nudAposta.ValueChanged += new System.EventHandler(this.nudAposta_ValueChanged);
            // 
            // lblValor
            // 
            this.lblValor.AutoSize = true;
            this.lblValor.Font = new System.Drawing.Font("Segoe UI", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblValor.ForeColor = System.Drawing.Color.Black;
            this.lblValor.Location = new System.Drawing.Point(10, 9);
            this.lblValor.Name = "lblValor";
            this.lblValor.Size = new System.Drawing.Size(89, 21);
            this.lblValor.TabIndex = 0;
            this.lblValor.Text = "Valor (R$):";
            // 
            // pnlJogo
            // 
            this.pnlJogo.BackColor = System.Drawing.Color.Teal;
            this.pnlJogo.Controls.Add(this.rdbCara);
            this.pnlJogo.Controls.Add(this.rdbCoroa);
            this.pnlJogo.Controls.Add(this.lblResultado);
            this.pnlJogo.Controls.Add(this.picMoeda);
            this.pnlJogo.Dock = System.Windows.Forms.DockStyle.Fill;
            this.pnlJogo.Location = new System.Drawing.Point(0, 100);
            this.pnlJogo.Name = "pnlJogo";
            this.pnlJogo.Size = new System.Drawing.Size(500, 400);
            this.pnlJogo.TabIndex = 4;
            // 
            // rdbCara
            // 
            this.rdbCara.AutoSize = true;
            this.rdbCara.Checked = true;
            this.rdbCara.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.rdbCara.Font = new System.Drawing.Font("Segoe UI", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.rdbCara.Location = new System.Drawing.Point(174, 278);
            this.rdbCara.Name = "rdbCara";
            this.rdbCara.Size = new System.Drawing.Size(61, 25);
            this.rdbCara.TabIndex = 8;
            this.rdbCara.TabStop = true;
            this.rdbCara.Text = "Cara";
            this.rdbCara.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            this.rdbCara.UseVisualStyleBackColor = true;
            // 
            // rdbCoroa
            // 
            this.rdbCoroa.AutoSize = true;
            this.rdbCoroa.Checked = true;
            this.rdbCoroa.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.rdbCoroa.Font = new System.Drawing.Font("Segoe UI", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.rdbCoroa.Location = new System.Drawing.Point(261, 278);
            this.rdbCoroa.Name = "rdbCoroa";
            this.rdbCoroa.Size = new System.Drawing.Size(72, 25);
            this.rdbCoroa.TabIndex = 7;
            this.rdbCoroa.TabStop = true;
            this.rdbCoroa.Text = "Coroa";
            this.rdbCoroa.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            this.rdbCoroa.UseVisualStyleBackColor = true;
            this.rdbCoroa.CheckedChanged += new System.EventHandler(this.rdbCoroa_CheckedChanged);
            // 
            // lblResultado
            // 
            this.lblResultado.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.lblResultado.Font = new System.Drawing.Font("Segoe UI", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblResultado.ForeColor = System.Drawing.Color.Black;
            this.lblResultado.Location = new System.Drawing.Point(42, 243);
            this.lblResultado.Name = "lblResultado";
            this.lblResultado.Size = new System.Drawing.Size(416, 21);
            this.lblResultado.TabIndex = 5;
            this.lblResultado.Text = "Resultado";
            this.lblResultado.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // picMoeda
            // 
            this.picMoeda.Location = new System.Drawing.Point(174, 72);
            this.picMoeda.Name = "picMoeda";
            this.picMoeda.Size = new System.Drawing.Size(154, 155);
            this.picMoeda.SizeMode = System.Windows.Forms.PictureBoxSizeMode.Zoom;
            this.picMoeda.TabIndex = 2;
            this.picMoeda.TabStop = false;
            // 
            // tmrMoeda
            // 
            this.tmrMoeda.Interval = 30;
            this.tmrMoeda.Tick += new System.EventHandler(this.tmrMoeda_Tick);
            // 
            // UCCaraCoroa
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.Controls.Add(this.pnlJogo);
            this.Controls.Add(this.pnlRodape);
            this.Controls.Add(this.pnlTopo);
            this.Name = "UCCaraCoroa";
            this.Size = new System.Drawing.Size(500, 600);
            this.Load += new System.EventHandler(this.UCCaraCoroa_Load);
            this.Resize += new System.EventHandler(this.UCCaraCoroa_Resize);
            this.pnlTopo.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.picLogo)).EndInit();
            this.pnlRodape.ResumeLayout(false);
            this.pnlRodape.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.nudAposta)).EndInit();
            this.pnlJogo.ResumeLayout(false);
            this.pnlJogo.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.picMoeda)).EndInit();
            this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.Panel pnlTopo;
        private System.Windows.Forms.Label lblSaldo;
        private System.Windows.Forms.PictureBox picLogo;
        private System.Windows.Forms.Panel pnlRodape;
        private System.Windows.Forms.Panel pnlJogo;
        private System.Windows.Forms.Label lblValor;
        private System.Windows.Forms.Button btnVoltar;
        private System.Windows.Forms.Label lblRetorno;
        private System.Windows.Forms.NumericUpDown nudAposta;
        private System.Windows.Forms.Button btnJogar;
        private System.Windows.Forms.PictureBox picMoeda;
        private System.Windows.Forms.Label lblResultado;
        private System.Windows.Forms.RadioButton rdbCara;
        private System.Windows.Forms.RadioButton rdbCoroa;
        private System.Windows.Forms.Timer tmrMoeda;
    }
}
