using System;
using System.Drawing;
using System.Windows.Forms;

namespace evcilhayvantakipotomasyonu
{
    public partial class girisform : Form
    {
        private bool otomasyonaGirildi = false;

        public girisform()
        {
            InitializeComponent();
        }

        private void girisform_Load(object sender, EventArgs e)
        {
            KartOrtala();
        }

        private void girisform_Resize(object sender, EventArgs e)
        {
            KartOrtala();
        }

        private void KartOrtala()
        {
            if (pnlKart == null) return;
            pnlKart.Left = Math.Max(0, (this.ClientSize.Width - pnlKart.Width) / 2);
            pnlKart.Top = Math.Max(0, (this.ClientSize.Height - pnlKart.Height) / 2);
        }

        private void btnGiris_Click(object sender, EventArgs e)
        {
            otomasyonaGirildi = true;

            Form1 anaForm = new Form1();
            anaForm.FormClosed += (s, args) => Application.ExitThread();
            this.Hide();
            anaForm.Show();
        }

        protected override void OnFormClosing(FormClosingEventArgs e)
        {
            if (!otomasyonaGirildi && e.CloseReason == CloseReason.UserClosing)
            {
                Application.ExitThread();
            }
            base.OnFormClosing(e);
        }
    }
}