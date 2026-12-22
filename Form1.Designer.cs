namespace evcilhayvantakipotomasyonu
{
    partial class Form1
    {
        private System.ComponentModel.IContainer components = null;

        private System.Windows.Forms.Panel pnlBaslik;
        private System.Windows.Forms.Label lblBaslik;
        private System.Windows.Forms.Panel pnlKayit;
        private System.Windows.Forms.Label lblKayitBaslik;
        private System.Windows.Forms.Label lblSahip;
        private System.Windows.Forms.ComboBox cmbSahip;
        private System.Windows.Forms.Label lblHayvanAdi;
        private System.Windows.Forms.TextBox txtHayvanAdi;
        private System.Windows.Forms.Label lblDurum;
        private System.Windows.Forms.ComboBox cmbDurum;
        private System.Windows.Forms.Label lblTur;
        private System.Windows.Forms.ComboBox cmbTur;
        private System.Windows.Forms.Label lblKilo;
        private System.Windows.Forms.NumericUpDown nudKilo;
        private System.Windows.Forms.Button btnEkle;
        private System.Windows.Forms.Button btnGuncelle;
        private System.Windows.Forms.Button btnSil;
        private System.Windows.Forms.Button btnListele;
        private System.Windows.Forms.Panel pnlHayvanlar;
        private System.Windows.Forms.Label lblHayvanlar;
        private System.Windows.Forms.DataGridView dgvHayvanlar;
        private System.Windows.Forms.Panel pnlSahipler;
        private System.Windows.Forms.Label lblSahipler;
        private System.Windows.Forms.DataGridView dgvSahipler;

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
            this.pnlBaslik = new System.Windows.Forms.Panel();
            this.lblBaslik = new System.Windows.Forms.Label();
            this.pnlKayit = new System.Windows.Forms.Panel();
            this.lblKayitBaslik = new System.Windows.Forms.Label();
            this.lblSahip = new System.Windows.Forms.Label();
            this.cmbSahip = new System.Windows.Forms.ComboBox();
            this.lblHayvanAdi = new System.Windows.Forms.Label();
            this.txtHayvanAdi = new System.Windows.Forms.TextBox();
            this.lblDurum = new System.Windows.Forms.Label();
            this.cmbDurum = new System.Windows.Forms.ComboBox();
            this.lblTur = new System.Windows.Forms.Label();
            this.cmbTur = new System.Windows.Forms.ComboBox();
            this.lblKilo = new System.Windows.Forms.Label();
            this.nudKilo = new System.Windows.Forms.NumericUpDown();
            this.btnEkle = new System.Windows.Forms.Button();
            this.btnGuncelle = new System.Windows.Forms.Button();
            this.btnSil = new System.Windows.Forms.Button();
            this.btnListele = new System.Windows.Forms.Button();
            this.pnlHayvanlar = new System.Windows.Forms.Panel();
            this.lblHayvanlar = new System.Windows.Forms.Label();
            this.dgvHayvanlar = new System.Windows.Forms.DataGridView();
            this.pnlSahipler = new System.Windows.Forms.Panel();
            this.lblSahipler = new System.Windows.Forms.Label();
            this.dgvSahipler = new System.Windows.Forms.DataGridView();

            this.pnlBaslik.SuspendLayout();
            this.pnlKayit.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.nudKilo)).BeginInit();
            this.pnlHayvanlar.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgvHayvanlar)).BeginInit();
            this.pnlSahipler.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgvSahipler)).BeginInit();
            this.SuspendLayout();

            // pnlBaslik
            this.pnlBaslik.BackColor = System.Drawing.Color.FromArgb(15, 118, 110);
            this.pnlBaslik.Controls.Add(this.lblBaslik);
            this.pnlBaslik.Dock = System.Windows.Forms.DockStyle.Top;
            this.pnlBaslik.Location = new System.Drawing.Point(0, 0);
            this.pnlBaslik.Size = new System.Drawing.Size(1020, 48);

            // lblBaslik
            this.lblBaslik.AutoSize = true;
            this.lblBaslik.Font = new System.Drawing.Font("Segoe UI", 14F, System.Drawing.FontStyle.Bold);
            this.lblBaslik.ForeColor = System.Drawing.Color.White;
            this.lblBaslik.Location = new System.Drawing.Point(20, 11);
            this.lblBaslik.Text = "Evcil Hayvan Takip Otomasyonu";

            // pnlKayit
            this.pnlKayit.BackColor = System.Drawing.Color.FromArgb(241, 245, 249);
            this.pnlKayit.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.pnlKayit.Controls.Add(this.lblKayitBaslik);
            this.pnlKayit.Controls.Add(this.lblSahip);
            this.pnlKayit.Controls.Add(this.cmbSahip);
            this.pnlKayit.Controls.Add(this.lblHayvanAdi);
            this.pnlKayit.Controls.Add(this.txtHayvanAdi);
            this.pnlKayit.Controls.Add(this.lblDurum);
            this.pnlKayit.Controls.Add(this.cmbDurum);
            this.pnlKayit.Controls.Add(this.lblTur);
            this.pnlKayit.Controls.Add(this.cmbTur);
            this.pnlKayit.Controls.Add(this.lblKilo);
            this.pnlKayit.Controls.Add(this.nudKilo);
            this.pnlKayit.Controls.Add(this.btnEkle);
            this.pnlKayit.Controls.Add(this.btnGuncelle);
            this.pnlKayit.Controls.Add(this.btnSil);
            this.pnlKayit.Controls.Add(this.btnListele);
            this.pnlKayit.Location = new System.Drawing.Point(24, 64);
            this.pnlKayit.Size = new System.Drawing.Size(970, 165);

            // lblKayitBaslik
            this.lblKayitBaslik.AutoSize = true;
            this.lblKayitBaslik.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Bold);
            this.lblKayitBaslik.ForeColor = System.Drawing.Color.FromArgb(15, 23, 42);
            this.lblKayitBaslik.Location = new System.Drawing.Point(14, 10);
            this.lblKayitBaslik.Text = "Kayıt Bilgileri";

            // Sahip
            this.lblSahip.AutoSize = true;
            this.lblSahip.Font = new System.Drawing.Font("Segoe UI", 9.5F, System.Drawing.FontStyle.Bold);
            this.lblSahip.Location = new System.Drawing.Point(18, 44);
            this.lblSahip.Text = "Sahip";
            this.cmbSahip.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cmbSahip.Location = new System.Drawing.Point(125, 40);
            this.cmbSahip.Size = new System.Drawing.Size(215, 25);

            // Hayvan Adı
            this.lblHayvanAdi.AutoSize = true;
            this.lblHayvanAdi.Font = new System.Drawing.Font("Segoe UI", 9.5F, System.Drawing.FontStyle.Bold);
            this.lblHayvanAdi.Location = new System.Drawing.Point(18, 82);
            this.lblHayvanAdi.Text = "Hayvan Adı";
            this.txtHayvanAdi.Location = new System.Drawing.Point(125, 78);
            this.txtHayvanAdi.Size = new System.Drawing.Size(215, 25);

            // Durum
            this.lblDurum.AutoSize = true;
            this.lblDurum.Font = new System.Drawing.Font("Segoe UI", 9.5F, System.Drawing.FontStyle.Bold);
            this.lblDurum.Location = new System.Drawing.Point(18, 120);
            this.lblDurum.Text = "Durum";
            this.cmbDurum.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cmbDurum.Items.AddRange(new object[] { "Sağlıklı", "Aktif", "Randevulu", "Tedavide" });
            this.cmbDurum.Location = new System.Drawing.Point(125, 116);
            this.cmbDurum.Size = new System.Drawing.Size(215, 25);

            // Tür
            this.lblTur.AutoSize = true;
            this.lblTur.Font = new System.Drawing.Font("Segoe UI", 9.5F, System.Drawing.FontStyle.Bold);
            this.lblTur.Location = new System.Drawing.Point(375, 44);
            this.lblTur.Text = "Tür";
            this.cmbTur.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cmbTur.Items.AddRange(new object[] { "Kedi", "Köpek", "Kuş", "Tavşan" });
            this.cmbTur.Location = new System.Drawing.Point(460, 40);
            this.cmbTur.Size = new System.Drawing.Size(200, 25);

            // Kilo (kg)
            this.lblKilo.AutoSize = true;
            this.lblKilo.Font = new System.Drawing.Font("Segoe UI", 9.5F, System.Drawing.FontStyle.Bold);
            this.lblKilo.Location = new System.Drawing.Point(375, 82);
            this.lblKilo.Text = "Kilo (kg)";
            this.nudKilo.DecimalPlaces = 2;
            this.nudKilo.Increment = new decimal(new int[] { 1, 0, 0, 65536 });
            this.nudKilo.Location = new System.Drawing.Point(460, 78);
            this.nudKilo.Maximum = new decimal(new int[] { 500, 0, 0, 0 });
            this.nudKilo.Size = new System.Drawing.Size(200, 25);

            // Butonlar
            this.btnEkle.BackColor = System.Drawing.Color.FromArgb(22, 101, 52);
            this.btnEkle.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnEkle.ForeColor = System.Drawing.Color.White;
            this.btnEkle.Location = new System.Drawing.Point(710, 22);
            this.btnEkle.Size = new System.Drawing.Size(220, 28);
            this.btnEkle.Text = "Ekle";
            this.btnEkle.UseVisualStyleBackColor = false;
            this.btnEkle.Click += new System.EventHandler(this.btnEkle_Click);

            this.btnGuncelle.BackColor = System.Drawing.Color.FromArgb(29, 78, 216);
            this.btnGuncelle.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnGuncelle.ForeColor = System.Drawing.Color.White;
            this.btnGuncelle.Location = new System.Drawing.Point(710, 56);
            this.btnGuncelle.Size = new System.Drawing.Size(220, 28);
            this.btnGuncelle.Text = "Güncelle";
            this.btnGuncelle.UseVisualStyleBackColor = false;
            this.btnGuncelle.Click += new System.EventHandler(this.btnGuncelle_Click);

            this.btnSil.BackColor = System.Drawing.Color.FromArgb(185, 28, 28);
            this.btnSil.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnSil.ForeColor = System.Drawing.Color.White;
            this.btnSil.Location = new System.Drawing.Point(710, 90);
            this.btnSil.Size = new System.Drawing.Size(220, 28);
            this.btnSil.Text = "Sil";
            this.btnSil.UseVisualStyleBackColor = false;
            this.btnSil.Click += new System.EventHandler(this.btnSil_Click);

            this.btnListele.BackColor = System.Drawing.Color.FromArgb(30, 58, 138);
            this.btnListele.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnListele.ForeColor = System.Drawing.Color.White;
            this.btnListele.Location = new System.Drawing.Point(710, 124);
            this.btnListele.Size = new System.Drawing.Size(220, 28);
            this.btnListele.Text = "Listele";
            this.btnListele.UseVisualStyleBackColor = false;
            this.btnListele.Click += new System.EventHandler(this.btnListele_Click);

            // pnlHayvanlar
            this.pnlHayvanlar.BackColor = System.Drawing.Color.FromArgb(241, 245, 249);
            this.pnlHayvanlar.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.pnlHayvanlar.Controls.Add(this.lblHayvanlar);
            this.pnlHayvanlar.Controls.Add(this.dgvHayvanlar);
            this.pnlHayvanlar.Location = new System.Drawing.Point(24, 242);
            this.pnlHayvanlar.Size = new System.Drawing.Size(970, 235);

            this.lblHayvanlar.AutoSize = true;
            this.lblHayvanlar.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Bold);
            this.lblHayvanlar.Location = new System.Drawing.Point(12, 8);
            this.lblHayvanlar.Text = "Hayvanlar";

            this.dgvHayvanlar.AllowUserToAddRows = false;
            this.dgvHayvanlar.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.Fill;
            this.dgvHayvanlar.Location = new System.Drawing.Point(12, 34);
            this.dgvHayvanlar.ReadOnly = true;
            this.dgvHayvanlar.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
            this.dgvHayvanlar.Size = new System.Drawing.Size(944, 188);
            this.dgvHayvanlar.CellClick += new System.Windows.Forms.DataGridViewCellEventHandler(this.dgvHayvanlar_CellClick);

            // pnlSahipler
            this.pnlSahipler.BackColor = System.Drawing.Color.FromArgb(241, 245, 249);
            this.pnlSahipler.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.pnlSahipler.Controls.Add(this.lblSahipler);
            this.pnlSahipler.Controls.Add(this.dgvSahipler);
            this.pnlSahipler.Location = new System.Drawing.Point(24, 492);
            this.pnlSahipler.Size = new System.Drawing.Size(970, 175);

            this.lblSahipler.AutoSize = true;
            this.lblSahipler.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Bold);
            this.lblSahipler.Location = new System.Drawing.Point(12, 8);
            this.lblSahipler.Text = "Sahipler (Table_Owners)";

            this.dgvSahipler.AllowUserToAddRows = false;
            this.dgvSahipler.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.Fill;
            this.dgvSahipler.Location = new System.Drawing.Point(12, 34);
            this.dgvSahipler.ReadOnly = true;
            this.dgvSahipler.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
            this.dgvSahipler.Size = new System.Drawing.Size(944, 128);

            // Form1
            this.ClientSize = new System.Drawing.Size(1020, 690);
            this.Controls.Add(this.pnlSahipler);
            this.Controls.Add(this.pnlHayvanlar);
            this.Controls.Add(this.pnlKayit);
            this.Controls.Add(this.pnlBaslik);
            this.Name = "Form1";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "Evcil Hayvan Takip Otomasyonu";
            this.Load += new System.EventHandler(this.Form1_Load);

            this.pnlBaslik.ResumeLayout(false);
            this.pnlBaslik.PerformLayout();
            this.pnlKayit.ResumeLayout(false);
            this.pnlKayit.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.nudKilo)).EndInit();
            this.pnlHayvanlar.ResumeLayout(false);
            this.pnlHayvanlar.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgvHayvanlar)).EndInit();
            this.pnlSahipler.ResumeLayout(false);
            this.pnlSahipler.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgvSahipler)).EndInit();
            this.ResumeLayout(false);
        }
    }
}