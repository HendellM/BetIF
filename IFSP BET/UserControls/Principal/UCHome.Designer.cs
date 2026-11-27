namespace IFSP_BET.UserControls.Principal
{
    partial class UCHome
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
            this.pnlNavbar = new System.Windows.Forms.Panel();
            this.pnlLogo = new System.Windows.Forms.Panel();
            this.pbLogo = new System.Windows.Forms.PictureBox();
            this.pnlUsuario = new System.Windows.Forms.Panel();
            this.btnAnuncio = new System.Windows.Forms.Button();
            this.lbSaldo = new System.Windows.Forms.Label();
            this.lbNome = new System.Windows.Forms.Label();
            this.pbFoto = new System.Windows.Forms.PictureBox();
            this.pnlVisitante = new System.Windows.Forms.Panel();
            this.btnEntrar = new System.Windows.Forms.Button();
            this.tblJogos = new System.Windows.Forms.TableLayoutPanel();
            this.button2 = new System.Windows.Forms.Button();
            this.button1 = new System.Windows.Forms.Button();
            this.btn2 = new System.Windows.Forms.Button();
            this.btn6 = new System.Windows.Forms.Button();
            this.btn5 = new System.Windows.Forms.Button();
            this.btnTigrinho = new System.Windows.Forms.Button();
            this.pnlRodape = new System.Windows.Forms.Panel();
            this.btnSair = new System.Windows.Forms.Button();
            this.pnlRanking = new System.Windows.Forms.Panel();
            this.label1 = new System.Windows.Forms.Label();
            this.lvRanking = new System.Windows.Forms.ListView();
            this.pnlNavbar.SuspendLayout();
            this.pnlLogo.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.pbLogo)).BeginInit();
            this.pnlUsuario.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.pbFoto)).BeginInit();
            this.pnlVisitante.SuspendLayout();
            this.tblJogos.SuspendLayout();
            this.pnlRodape.SuspendLayout();
            this.pnlRanking.SuspendLayout();
            this.SuspendLayout();
            // 
            // pnlNavbar
            // 
            this.pnlNavbar.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(55)))), ((int)(((byte)(153)))), ((int)(((byte)(54)))));
            this.pnlNavbar.Controls.Add(this.pnlLogo);
            this.pnlNavbar.Controls.Add(this.pnlUsuario);
            this.pnlNavbar.Controls.Add(this.pnlVisitante);
            this.pnlNavbar.Dock = System.Windows.Forms.DockStyle.Top;
            this.pnlNavbar.Location = new System.Drawing.Point(0, 0);
            this.pnlNavbar.Name = "pnlNavbar";
            this.pnlNavbar.Size = new System.Drawing.Size(500, 100);
            this.pnlNavbar.TabIndex = 0;
            // 
            // pnlLogo
            // 
            this.pnlLogo.Controls.Add(this.pbLogo);
            this.pnlLogo.Dock = System.Windows.Forms.DockStyle.Left;
            this.pnlLogo.Location = new System.Drawing.Point(0, 0);
            this.pnlLogo.Name = "pnlLogo";
            this.pnlLogo.Size = new System.Drawing.Size(133, 100);
            this.pnlLogo.TabIndex = 1;
            // 
            // pbLogo
            // 
            this.pbLogo.Dock = System.Windows.Forms.DockStyle.Left;
            this.pbLogo.Image = global::IFSP_BET.Properties.Resources.betifgrande;
            this.pbLogo.Location = new System.Drawing.Point(0, 0);
            this.pbLogo.Name = "pbLogo";
            this.pbLogo.Size = new System.Drawing.Size(133, 100);
            this.pbLogo.SizeMode = System.Windows.Forms.PictureBoxSizeMode.Zoom;
            this.pbLogo.TabIndex = 1;
            this.pbLogo.TabStop = false;
            // 
            // pnlUsuario
            // 
            this.pnlUsuario.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(55)))), ((int)(((byte)(153)))), ((int)(((byte)(54)))));
            this.pnlUsuario.Controls.Add(this.btnAnuncio);
            this.pnlUsuario.Controls.Add(this.lbSaldo);
            this.pnlUsuario.Controls.Add(this.lbNome);
            this.pnlUsuario.Controls.Add(this.pbFoto);
            this.pnlUsuario.Dock = System.Windows.Forms.DockStyle.Right;
            this.pnlUsuario.Location = new System.Drawing.Point(150, 0);
            this.pnlUsuario.Name = "pnlUsuario";
            this.pnlUsuario.Size = new System.Drawing.Size(350, 100);
            this.pnlUsuario.TabIndex = 4;
            // 
            // btnAnuncio
            // 
            this.btnAnuncio.BackColor = System.Drawing.Color.Red;
            this.btnAnuncio.FlatStyle = System.Windows.Forms.FlatStyle.Popup;
            this.btnAnuncio.Font = new System.Drawing.Font("Bahnschrift", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnAnuncio.ForeColor = System.Drawing.Color.White;
            this.btnAnuncio.Location = new System.Drawing.Point(164, 66);
            this.btnAnuncio.Name = "btnAnuncio";
            this.btnAnuncio.Size = new System.Drawing.Size(104, 25);
            this.btnAnuncio.TabIndex = 8;
            this.btnAnuncio.Text = "Sem dinheiro? Clique aqui";
            this.btnAnuncio.UseVisualStyleBackColor = false;
            this.btnAnuncio.Visible = false;
            this.btnAnuncio.Click += new System.EventHandler(this.btnAnuncio_Click);
            // 
            // lbSaldo
            // 
            this.lbSaldo.Font = new System.Drawing.Font("Bahnschrift", 14.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lbSaldo.ForeColor = System.Drawing.Color.White;
            this.lbSaldo.Location = new System.Drawing.Point(112, 43);
            this.lbSaldo.Name = "lbSaldo";
            this.lbSaldo.RightToLeft = System.Windows.Forms.RightToLeft.Yes;
            this.lbSaldo.Size = new System.Drawing.Size(156, 23);
            this.lbSaldo.TabIndex = 4;
            this.lbSaldo.Text = "R$ 0,00";
            this.lbSaldo.Click += new System.EventHandler(this.lbSaldo_Click);
            // 
            // lbNome
            // 
            this.lbNome.AutoEllipsis = true;
            this.lbNome.Font = new System.Drawing.Font("Bahnschrift", 14.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lbNome.ForeColor = System.Drawing.Color.White;
            this.lbNome.Location = new System.Drawing.Point(108, 20);
            this.lbNome.Name = "lbNome";
            this.lbNome.RightToLeft = System.Windows.Forms.RightToLeft.Yes;
            this.lbNome.Size = new System.Drawing.Size(160, 21);
            this.lbNome.TabIndex = 3;
            this.lbNome.Text = "Nome";
            // 
            // pbFoto
            // 
            this.pbFoto.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.pbFoto.Image = global::IFSP_BET.Properties.Resources.BETIF_horizontal;
            this.pbFoto.Location = new System.Drawing.Point(274, 21);
            this.pbFoto.Name = "pbFoto";
            this.pbFoto.Size = new System.Drawing.Size(50, 50);
            this.pbFoto.SizeMode = System.Windows.Forms.PictureBoxSizeMode.StretchImage;
            this.pbFoto.TabIndex = 2;
            this.pbFoto.TabStop = false;
            // 
            // pnlVisitante
            // 
            this.pnlVisitante.Controls.Add(this.btnEntrar);
            this.pnlVisitante.Dock = System.Windows.Forms.DockStyle.Fill;
            this.pnlVisitante.Location = new System.Drawing.Point(0, 0);
            this.pnlVisitante.Name = "pnlVisitante";
            this.pnlVisitante.Size = new System.Drawing.Size(500, 100);
            this.pnlVisitante.TabIndex = 1;
            // 
            // btnEntrar
            // 
            this.btnEntrar.BackColor = System.Drawing.Color.White;
            this.btnEntrar.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnEntrar.Font = new System.Drawing.Font("Bahnschrift", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnEntrar.ForeColor = System.Drawing.Color.White;
            this.btnEntrar.Location = new System.Drawing.Point(338, 28);
            this.btnEntrar.Name = "btnEntrar";
            this.btnEntrar.Size = new System.Drawing.Size(136, 40);
            this.btnEntrar.TabIndex = 0;
            this.btnEntrar.Text = "Entrar";
            this.btnEntrar.UseVisualStyleBackColor = false;
            this.btnEntrar.Click += new System.EventHandler(this.btnEntrar_Click);
            // 
            // tblJogos
            // 
            this.tblJogos.ColumnCount = 3;
            this.tblJogos.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 33.33333F));
            this.tblJogos.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 33.33334F));
            this.tblJogos.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 33.33334F));
            this.tblJogos.Controls.Add(this.button2, 0, 1);
            this.tblJogos.Controls.Add(this.button1, 2, 0);
            this.tblJogos.Controls.Add(this.btn2, 1, 0);
            this.tblJogos.Controls.Add(this.btn6, 2, 1);
            this.tblJogos.Controls.Add(this.btn5, 1, 1);
            this.tblJogos.Controls.Add(this.btnTigrinho, 0, 0);
            this.tblJogos.Dock = System.Windows.Forms.DockStyle.Top;
            this.tblJogos.Location = new System.Drawing.Point(0, 100);
            this.tblJogos.Margin = new System.Windows.Forms.Padding(6);
            this.tblJogos.Name = "tblJogos";
            this.tblJogos.RowCount = 2;
            this.tblJogos.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 50F));
            this.tblJogos.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 50F));
            this.tblJogos.Size = new System.Drawing.Size(500, 500);
            this.tblJogos.TabIndex = 1;
            this.tblJogos.Paint += new System.Windows.Forms.PaintEventHandler(this.tableLayoutPanel1_Paint_1);
            // 
            // button2
            // 
            this.button2.BackgroundImage = global::IFSP_BET.Properties.Resources.vintedois_banner;
            this.button2.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Stretch;
            this.button2.Cursor = System.Windows.Forms.Cursors.Hand;
            this.button2.Dock = System.Windows.Forms.DockStyle.Fill;
            this.button2.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.button2.Location = new System.Drawing.Point(6, 256);
            this.button2.Margin = new System.Windows.Forms.Padding(6);
            this.button2.Name = "button2";
            this.button2.Size = new System.Drawing.Size(154, 238);
            this.button2.TabIndex = 9;
            this.button2.Tag = "VinteUm";
            this.button2.UseVisualStyleBackColor = true;
            this.button2.Click += new System.EventHandler(this.Jogo_Click);
            // 
            // button1
            // 
            this.button1.BackgroundImage = global::IFSP_BET.Properties.Resources.cara_ou_coroa_banner;
            this.button1.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Stretch;
            this.button1.Cursor = System.Windows.Forms.Cursors.Hand;
            this.button1.Dock = System.Windows.Forms.DockStyle.Fill;
            this.button1.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.button1.Location = new System.Drawing.Point(338, 6);
            this.button1.Margin = new System.Windows.Forms.Padding(6);
            this.button1.Name = "button1";
            this.button1.Size = new System.Drawing.Size(156, 238);
            this.button1.TabIndex = 8;
            this.button1.Tag = "CaraCoroa";
            this.button1.UseVisualStyleBackColor = true;
            this.button1.Click += new System.EventHandler(this.Jogo_Click);
            // 
            // btn2
            // 
            this.btn2.BackgroundImage = global::IFSP_BET.Properties.Resources.apostaesportivanew;
            this.btn2.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Stretch;
            this.btn2.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btn2.Dock = System.Windows.Forms.DockStyle.Fill;
            this.btn2.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btn2.Location = new System.Drawing.Point(172, 6);
            this.btn2.Margin = new System.Windows.Forms.Padding(6);
            this.btn2.Name = "btn2";
            this.btn2.Size = new System.Drawing.Size(154, 238);
            this.btn2.TabIndex = 7;
            this.btn2.Tag = "ApostaEsportiva";
            this.btn2.UseVisualStyleBackColor = true;
            this.btn2.Click += new System.EventHandler(this.Jogo_Click);
            // 
            // btn6
            // 
            this.btn6.Dock = System.Windows.Forms.DockStyle.Fill;
            this.btn6.Location = new System.Drawing.Point(338, 256);
            this.btn6.Margin = new System.Windows.Forms.Padding(6);
            this.btn6.Name = "btn6";
            this.btn6.Size = new System.Drawing.Size(156, 238);
            this.btn6.TabIndex = 6;
            this.btn6.Text = "Tigrinho";
            this.btn6.UseVisualStyleBackColor = true;
            this.btn6.Click += new System.EventHandler(this.btn6_Click);
            // 
            // btn5
            // 
            this.btn5.Dock = System.Windows.Forms.DockStyle.Fill;
            this.btn5.Location = new System.Drawing.Point(172, 256);
            this.btn5.Margin = new System.Windows.Forms.Padding(6);
            this.btn5.Name = "btn5";
            this.btn5.Size = new System.Drawing.Size(154, 238);
            this.btn5.TabIndex = 5;
            this.btn5.Text = "Tigrinho";
            this.btn5.UseVisualStyleBackColor = true;
            // 
            // btnTigrinho
            // 
            this.btnTigrinho.BackgroundImage = global::IFSP_BET.Properties.Resources.tigrinho;
            this.btnTigrinho.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Stretch;
            this.btnTigrinho.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnTigrinho.Dock = System.Windows.Forms.DockStyle.Fill;
            this.btnTigrinho.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnTigrinho.Location = new System.Drawing.Point(6, 6);
            this.btnTigrinho.Margin = new System.Windows.Forms.Padding(6);
            this.btnTigrinho.Name = "btnTigrinho";
            this.btnTigrinho.Size = new System.Drawing.Size(154, 238);
            this.btnTigrinho.TabIndex = 1;
            this.btnTigrinho.Tag = "tigrinho";
            this.btnTigrinho.UseVisualStyleBackColor = true;
            this.btnTigrinho.Click += new System.EventHandler(this.Jogo_Click);
            // 
            // pnlRodape
            // 
            this.pnlRodape.BackColor = System.Drawing.Color.Green;
            this.pnlRodape.Controls.Add(this.btnSair);
            this.pnlRodape.Dock = System.Windows.Forms.DockStyle.Bottom;
            this.pnlRodape.Location = new System.Drawing.Point(0, 854);
            this.pnlRodape.Name = "pnlRodape";
            this.pnlRodape.Size = new System.Drawing.Size(500, 47);
            this.pnlRodape.TabIndex = 2;
            this.pnlRodape.Paint += new System.Windows.Forms.PaintEventHandler(this.panel1_Paint);
            // 
            // btnSair
            // 
            this.btnSair.BackColor = System.Drawing.Color.Red;
            this.btnSair.FlatStyle = System.Windows.Forms.FlatStyle.Popup;
            this.btnSair.Font = new System.Drawing.Font("Bahnschrift", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnSair.ForeColor = System.Drawing.Color.White;
            this.btnSair.Location = new System.Drawing.Point(417, 13);
            this.btnSair.Name = "btnSair";
            this.btnSair.Size = new System.Drawing.Size(64, 22);
            this.btnSair.TabIndex = 9;
            this.btnSair.Text = "Sair";
            this.btnSair.UseVisualStyleBackColor = false;
            this.btnSair.Visible = false;
            this.btnSair.Click += new System.EventHandler(this.btnSair_Click);
            // 
            // pnlRanking
            // 
            this.pnlRanking.Controls.Add(this.lvRanking);
            this.pnlRanking.Controls.Add(this.label1);
            this.pnlRanking.Dock = System.Windows.Forms.DockStyle.Bottom;
            this.pnlRanking.Location = new System.Drawing.Point(0, 603);
            this.pnlRanking.Name = "pnlRanking";
            this.pnlRanking.Size = new System.Drawing.Size(500, 251);
            this.pnlRanking.TabIndex = 3;
            this.pnlRanking.Paint += new System.Windows.Forms.PaintEventHandler(this.pnlRanking_Paint);
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Font = new System.Drawing.Font("Segoe UI", 15.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label1.Location = new System.Drawing.Point(130, 6);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(245, 30);
            this.label1.TabIndex = 0;
            this.label1.Text = "Quem tá com o pataco?";
            this.label1.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // lvRanking
            // 
            this.lvRanking.Font = new System.Drawing.Font("Segoe UI", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lvRanking.HideSelection = false;
            this.lvRanking.Location = new System.Drawing.Point(58, 39);
            this.lvRanking.Name = "lvRanking";
            this.lvRanking.Size = new System.Drawing.Size(388, 197);
            this.lvRanking.TabIndex = 1;
            this.lvRanking.UseCompatibleStateImageBehavior = false;
            this.lvRanking.SelectedIndexChanged += new System.EventHandler(this.lvRanking_SelectedIndexChanged);
            // 
            // UCHome
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.AutoScroll = true;
            this.BackColor = System.Drawing.Color.White;
            this.Controls.Add(this.pnlRanking);
            this.Controls.Add(this.tblJogos);
            this.Controls.Add(this.pnlRodape);
            this.Controls.Add(this.pnlNavbar);
            this.Name = "UCHome";
            this.Size = new System.Drawing.Size(500, 901);
            this.Load += new System.EventHandler(this.UCHome_Load);
            this.pnlNavbar.ResumeLayout(false);
            this.pnlLogo.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.pbLogo)).EndInit();
            this.pnlUsuario.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.pbFoto)).EndInit();
            this.pnlVisitante.ResumeLayout(false);
            this.tblJogos.ResumeLayout(false);
            this.pnlRodape.ResumeLayout(false);
            this.pnlRanking.ResumeLayout(false);
            this.pnlRanking.PerformLayout();
            this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.Panel pnlNavbar;
        private System.Windows.Forms.Panel pnlVisitante;
        private System.Windows.Forms.Panel pnlLogo;
        private System.Windows.Forms.PictureBox pbLogo;
        private System.Windows.Forms.Button btnEntrar;
        private System.Windows.Forms.TableLayoutPanel tblJogos;
        private System.Windows.Forms.Button btnTigrinho;
        private System.Windows.Forms.Button btn6;
        private System.Windows.Forms.Button btn5;
        private System.Windows.Forms.Panel pnlRodape;
        private System.Windows.Forms.Panel pnlUsuario;
        private System.Windows.Forms.Label lbSaldo;
        private System.Windows.Forms.Label lbNome;
        private System.Windows.Forms.PictureBox pbFoto;
        private System.Windows.Forms.Button btnAnuncio;
        private System.Windows.Forms.Button btnSair;
        private System.Windows.Forms.Button btn2;
        private System.Windows.Forms.Button button1;
        private System.Windows.Forms.Button button2;
        private System.Windows.Forms.Panel pnlRanking;
        private System.Windows.Forms.ListView lvRanking;
        private System.Windows.Forms.Label label1;
    }
}
