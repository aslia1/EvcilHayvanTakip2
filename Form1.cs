using System;
using System.Configuration;
using System.Data;
using System.Data.SqlClient;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Windows.Forms;

namespace evcilhayvantakipotomasyonu
{
    public partial class Form1 : Form
    {
        private readonly string _cs = ConfigurationManager.ConnectionStrings["Baglanti"].ConnectionString;
        private readonly Bitmap _patiDesen;
        private int _seciliPetId = 0;

        public Form1()
        {
            InitializeComponent();
            _patiDesen = PatiDeseniOlustur();
            this.DoubleBuffered = true;
        }

        private void Form1_Load(object sender, EventArgs e)
        {
            if (cmbDurum.Items.Count > 0) cmbDurum.SelectedIndex = 0;
            if (cmbTur.Items.Count > 0) cmbTur.SelectedIndex = 0;

            SahipleriYukle();
            HayvanlariListele();
        }

        protected override void OnPaintBackground(PaintEventArgs e)
        {
            base.OnPaintBackground(e);
            if (_patiDesen != null)
            {
                using (var brush = new TextureBrush(_patiDesen))
                {
                    e.Graphics.FillRectangle(brush, this.ClientRectangle);
                }
            }
        }

        private Bitmap PatiDeseniOlustur()
        {
            int kare = 96;
            Bitmap bmp = new Bitmap(kare, kare);
            using (Graphics g = Graphics.FromImage(bmp))
            {
                g.SmoothingMode = SmoothingMode.AntiAlias;
                g.Clear(Color.FromArgb(44, 148, 162));

                using (var b1 = new SolidBrush(Color.FromArgb(65, 255, 255, 255)))
                using (var b2 = new SolidBrush(Color.FromArgb(50, 244, 162, 182)))
                {
                    PatiCiz(g, 24, 24, 0.85f, b1);
                    PatiCiz(g, 72, 68, 0.75f, b2);
                }
            }
            return bmp;
        }

        private void PatiCiz(Graphics g, float cx, float cy, float s, Brush brush)
        {
            g.FillEllipse(brush, cx - 10 * s, cy - 2 * s, 20 * s, 16 * s);
            g.FillEllipse(brush, cx - 13 * s, cy - 12 * s, 7 * s, 9 * s);
            g.FillEllipse(brush, cx - 4 * s, cy - 16 * s, 7 * s, 9 * s);
            g.FillEllipse(brush, cx + 6 * s, cy - 12 * s, 7 * s, 9 * s);
        }

        private void SahipleriYukle()
        {
            using (var con = new SqlConnection(_cs))
            using (var da = new SqlDataAdapter("SELECT owner_id, full_name FROM Table_Owners ORDER BY owner_id", con))
            {
                DataTable dt = new DataTable();
                da.Fill(dt);

                cmbSahip.DataSource = dt;
                cmbSahip.DisplayMember = "full_name";
                cmbSahip.ValueMember = "owner_id";

                dgvSahipler.DataSource = dt.Copy();
            }
        }

        private void HayvanlariListele()
        {
            using (var con = new SqlConnection(_cs))
            using (var cmd = new SqlCommand("sp_Pets_Listele", con))
            {
                cmd.CommandType = CommandType.StoredProcedure;
                DataTable dt = new DataTable();
                new SqlDataAdapter(cmd).Fill(dt);
                dgvHayvanlar.DataSource = dt;
            }
        }

        private void btnEkle_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(txtHayvanAdi.Text)) return;

            using (var con = new SqlConnection(_cs))
            using (var cmd = new SqlCommand("sp_Pet_Ekle", con))
            {
                cmd.CommandType = CommandType.StoredProcedure;
                cmd.Parameters.AddWithValue("@owner_id", cmbSahip.SelectedValue);
                cmd.Parameters.AddWithValue("@pet_name", txtHayvanAdi.Text.Trim());
                cmd.Parameters.AddWithValue("@species", cmbTur.Text);
                cmd.Parameters.AddWithValue("@weight_kg", nudKilo.Value);
                cmd.Parameters.AddWithValue("@status", cmbDurum.Text);
                con.Open();
                cmd.ExecuteNonQuery();
            }

            HayvanlariListele();
        }

        private void btnGuncelle_Click(object sender, EventArgs e)
        {
            if (_seciliPetId == 0) return;

            using (var con = new SqlConnection(_cs))
            using (var cmd = new SqlCommand("sp_Pet_Guncelle", con))
            {
                cmd.CommandType = CommandType.StoredProcedure;
                cmd.Parameters.AddWithValue("@pet_id", _seciliPetId);
                cmd.Parameters.AddWithValue("@owner_id", cmbSahip.SelectedValue);
                cmd.Parameters.AddWithValue("@pet_name", txtHayvanAdi.Text.Trim());
                cmd.Parameters.AddWithValue("@species", cmbTur.Text);
                cmd.Parameters.AddWithValue("@weight_kg", nudKilo.Value);
                cmd.Parameters.AddWithValue("@status", cmbDurum.Text);
                con.Open();
                cmd.ExecuteNonQuery();
            }

            HayvanlariListele();
        }

        private void btnSil_Click(object sender, EventArgs e)
        {
            if (_seciliPetId == 0) return;

            using (var con = new SqlConnection(_cs))
            using (var cmd = new SqlCommand("sp_Pet_Sil", con))
            {
                cmd.CommandType = CommandType.StoredProcedure;
                cmd.Parameters.AddWithValue("@pet_id", _seciliPetId);
                con.Open();
                cmd.ExecuteNonQuery();
            }

            _seciliPetId = 0;
            HayvanlariListele();
        }

        private void btnListele_Click(object sender, EventArgs e)
        {
            SahipleriYukle();
            HayvanlariListele();
        }

        private void dgvHayvanlar_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex < 0) return;
            DataGridViewRow row = dgvHayvanlar.Rows[e.RowIndex];

            if (row.Cells["pet_id"].Value != null)
                _seciliPetId = Convert.ToInt32(row.Cells["pet_id"].Value);

            txtHayvanAdi.Text = row.Cells["pet_name"].Value?.ToString() ?? "";
            cmbTur.Text = row.Cells["species"].Value?.ToString() ?? "";
            cmbDurum.Text = row.Cells["status"].Value?.ToString() ?? "";

            if (decimal.TryParse(row.Cells["weight_kg"].Value?.ToString(), out decimal kilo))
                nudKilo.Value = Math.Min(nudKilo.Maximum, Math.Max(nudKilo.Minimum, kilo));
        }

        protected override void OnFormClosed(FormClosedEventArgs e)
        {
            if (_patiDesen != null) _patiDesen.Dispose();
            base.OnFormClosed(e);
        }
    }
}