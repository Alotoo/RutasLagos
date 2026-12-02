namespace ProyectoRutasTransporte
{
    partial class FrmMenuPrincipal
    {
        /// <summary>
        /// Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        /// Clean up any resources being used.
        /// </summary>
        /// <param name="disposing">true if managed resources should be disposed; otherwise, false.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        /// <summary>
        /// Required method for Designer support - do not modify
        /// the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            this.label2 = new System.Windows.Forms.Label();
            this.btnPerfil = new System.Windows.Forms.Button();
            this.pictureBox1 = new System.Windows.Forms.PictureBox();
            this.btnSanMiguel = new System.Windows.Forms.Button();
            this.BtnIndeco = new System.Windows.Forms.Button();
            ((System.ComponentModel.ISupportInitialize)(this.pictureBox1)).BeginInit();
            this.SuspendLayout();
            // 
            // label2
            // 
            this.label2.Font = new System.Drawing.Font("Century Gothic", 16.2F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label2.Location = new System.Drawing.Point(170, 198);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(737, 87);
            this.label2.TabIndex = 4;
            this.label2.Text = "Selecciona tu ruta para consultar horarios, llegadas, y rastreo en tiempo real";
            this.label2.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // btnPerfil
            // 
            this.btnPerfil.Image = global::ProyectoRutasTransporte.Properties.Resources.usuario__2_;
            this.btnPerfil.Location = new System.Drawing.Point(1010, 0);
            this.btnPerfil.Name = "btnPerfil";
            this.btnPerfil.Size = new System.Drawing.Size(84, 81);
            this.btnPerfil.TabIndex = 6;
            this.btnPerfil.UseVisualStyleBackColor = true;
            this.btnPerfil.Click += new System.EventHandler(this.btnPerfil_Click);
            // 
            // pictureBox1
            // 
            this.pictureBox1.Image = global::ProyectoRutasTransporte.Properties.Resources.Logotipo_moderno_de_Rutas_Lagos1;
            this.pictureBox1.Location = new System.Drawing.Point(428, 12);
            this.pictureBox1.Name = "pictureBox1";
            this.pictureBox1.Size = new System.Drawing.Size(222, 167);
            this.pictureBox1.SizeMode = System.Windows.Forms.PictureBoxSizeMode.Zoom;
            this.pictureBox1.TabIndex = 5;
            this.pictureBox1.TabStop = false;
            // 
            // btnSanMiguel
            // 
            this.btnSanMiguel.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(0)))), ((int)(((byte)(190)))), ((int)(((byte)(101)))));
            this.btnSanMiguel.Font = new System.Drawing.Font("Century Gothic", 22.2F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnSanMiguel.ForeColor = System.Drawing.Color.White;
            this.btnSanMiguel.Image = global::ProyectoRutasTransporte.Properties.Resources.autobus__1_;
            this.btnSanMiguel.Location = new System.Drawing.Point(576, 318);
            this.btnSanMiguel.Name = "btnSanMiguel";
            this.btnSanMiguel.Size = new System.Drawing.Size(406, 168);
            this.btnSanMiguel.TabIndex = 2;
            this.btnSanMiguel.Text = "Ruta San Miguel";
            this.btnSanMiguel.TextImageRelation = System.Windows.Forms.TextImageRelation.ImageBeforeText;
            this.btnSanMiguel.UseVisualStyleBackColor = false;
            this.btnSanMiguel.Click += new System.EventHandler(this.btnSanMiguel_Click);
            // 
            // BtnIndeco
            // 
            this.BtnIndeco.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(0)))), ((int)(((byte)(89)))), ((int)(((byte)(193)))));
            this.BtnIndeco.Font = new System.Drawing.Font("Century Gothic", 22.2F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.BtnIndeco.ForeColor = System.Drawing.Color.White;
            this.BtnIndeco.Image = global::ProyectoRutasTransporte.Properties.Resources.autobus__1_;
            this.BtnIndeco.Location = new System.Drawing.Point(110, 318);
            this.BtnIndeco.Name = "BtnIndeco";
            this.BtnIndeco.Size = new System.Drawing.Size(406, 168);
            this.BtnIndeco.TabIndex = 1;
            this.BtnIndeco.Text = "  Ruta Indeco";
            this.BtnIndeco.TextImageRelation = System.Windows.Forms.TextImageRelation.ImageBeforeText;
            this.BtnIndeco.UseVisualStyleBackColor = false;
            this.BtnIndeco.Click += new System.EventHandler(this.BtnIndeco_Click);
            // 
            // FrmMenuPrincipal
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(12F, 23F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.AutoSizeMode = System.Windows.Forms.AutoSizeMode.GrowAndShrink;
            this.BackColor = System.Drawing.Color.White;
            this.ClientSize = new System.Drawing.Size(1093, 585);
            this.Controls.Add(this.btnPerfil);
            this.Controls.Add(this.pictureBox1);
            this.Controls.Add(this.label2);
            this.Controls.Add(this.btnSanMiguel);
            this.Controls.Add(this.BtnIndeco);
            this.Font = new System.Drawing.Font("Century Gothic", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.Margin = new System.Windows.Forms.Padding(4);
            this.Name = "FrmMenuPrincipal";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "MenuPrincipal";
            ((System.ComponentModel.ISupportInitialize)(this.pictureBox1)).EndInit();
            this.ResumeLayout(false);

        }

        #endregion
        private System.Windows.Forms.Button BtnIndeco;
        private System.Windows.Forms.Button btnSanMiguel;
        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.PictureBox pictureBox1;
        private System.Windows.Forms.Button btnPerfil;
    }
}