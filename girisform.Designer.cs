namespace evcilhayvantakipotomasyonu
{
    partial class girisform
    {
        private System.ComponentModel.IContainer components = null;

        private System.Windows.Forms.Panel pnlKart;
        private System.Windows.Forms.Label lblBaslik;
        private System.Windows.Forms.Label lblAltBaslik;
        private System.Windows.Forms.Button btnGiris;
        private System.Windows.Forms.Label lblVersiyon;

        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        private void InitializeComponent()
        {
            this.pnlKart = new System.Windows.Forms.Panel();
            this.lblVersiyon = new System.Windows.Forms.Label();
            this.btnGiris = new System.Windows.Forms.Button();
            this.lblAltBaslik = new System.Windows.Forms.Label();
            this.lblBaslik = new System.Windows.Forms.Label();
            this.pnlKart.SuspendLayout();
            this.SuspendLayout();
            // 
            // pnlKart
            // 
            this.pnlKart.BackColor = System.Drawing.Color.White;
            this.pnlKart.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.pnlKart.Controls.Add(this.lblVersiyon);
            this.pnlKart.Controls.Add(this.btnGiris);
            this.pnlKart.Controls.Add(this.lblAltBaslik);
            this.pnlKart.Controls.Add(this.lblBaslik);
            this.pnlKart.Location = new System.Drawing.Point(240, 117);
            this.pnlKart.Name = "pnlKart";
            this.pnlKart.Size = new System.Drawing.Size(480, 208);
            this.pnlKart.TabIndex = 0;
            // 
            // lblVersiyon
            // 
            this.lblVersiyon.Dock = System.Windows.Forms.DockStyle.Bottom;
            this.lblVersiyon.Font = new System.Drawing.Font("Segoe UI", 8.5F);
            this.lblVersiyon.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(120)))), ((int)(((byte)(120)))), ((int)(((byte)(120)))));
            this.lblVersiyon.Location = new System.Drawing.Point(0, 173);
            this.lblVersiyon.Name = "lblVersiyon";
            this.lblVersiyon.Size = new System.Drawing.Size(478, 33);
            this.lblVersiyon.TabIndex = 3;
            this.lblVersiyon.Text = "v1.0 | Giriş Yapmak İçin Tıklayın";
            this.lblVersiyon.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // btnGiris
            // 
            this.btnGiris.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(15)))), ((int)(((byte)(118)))), ((int)(((byte)(110)))));
            this.btnGiris.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnGiris.FlatAppearance.BorderSize = 0;
            this.btnGiris.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnGiris.Font = new System.Drawing.Font("Segoe UI", 10.5F, System.Drawing.FontStyle.Bold);
            this.btnGiris.ForeColor = System.Drawing.Color.White;
            this.btnGiris.Location = new System.Drawing.Point(62, 111);
            this.btnGiris.Name = "btnGiris";
            this.btnGiris.Size = new System.Drawing.Size(354, 43);
            this.btnGiris.TabIndex = 2;
            this.btnGiris.Text = "Otomasyona Gir →";
            this.btnGiris.UseVisualStyleBackColor = false;
            this.btnGiris.Click += new System.EventHandler(this.btnGiris_Click);
            // 
            // lblAltBaslik
            // 
            this.lblAltBaslik.Dock = System.Windows.Forms.DockStyle.Top;
            this.lblAltBaslik.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.lblAltBaslik.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(71)))), ((int)(((byte)(85)))), ((int)(((byte)(105)))));
            this.lblAltBaslik.Location = new System.Drawing.Point(0, 66);
            this.lblAltBaslik.Name = "lblAltBaslik";
            this.lblAltBaslik.Size = new System.Drawing.Size(478, 28);
            this.lblAltBaslik.TabIndex = 1;
            this.lblAltBaslik.Text = "EvcilHayvanTakipDB Yönetim Paneli";
            this.lblAltBaslik.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // lblBaslik
            // 
            this.lblBaslik.Dock = System.Windows.Forms.DockStyle.Top;
            this.lblBaslik.Font = new System.Drawing.Font("Segoe UI", 16F, System.Drawing.FontStyle.Bold);
            this.lblBaslik.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(15)))), ((int)(((byte)(23)))), ((int)(((byte)(42)))));
            this.lblBaslik.Location = new System.Drawing.Point(0, 0);
            this.lblBaslik.Name = "lblBaslik";
            this.lblBaslik.Padding = new System.Windows.Forms.Padding(0, 26, 0, 0);
            this.lblBaslik.Size = new System.Drawing.Size(478, 66);
            this.lblBaslik.TabIndex = 0;
            this.lblBaslik.Text = "EVCİL HAYVAN TAKİP";
            this.lblBaslik.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // girisform
            // 
            this.AcceptButton = this.btnGiris;
            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 16F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(204)))), ((int)(((byte)(243)))), ((int)(((byte)(245)))));
            this.BackgroundImage = global::evcilhayvtakpotomasyonu.Properties.Resources.indir__13_1;
            this.ClientSize = new System.Drawing.Size(960, 448);
            this.Controls.Add(this.pnlKart);
            this.Name = "girisform";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "Evcil Hayvan Takip - Giriş";
            this.Load += new System.EventHandler(this.girisform_Load);
            this.Resize += new System.EventHandler(this.girisform_Resize);
            this.pnlKart.ResumeLayout(false);
            this.ResumeLayout(false);

        }
    }
}