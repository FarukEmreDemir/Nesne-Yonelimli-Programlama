using System;
using System.Windows.Forms;

namespace TeknikServisTakip.Forms
{
    public partial class FrmAna : Form
    {
        public FrmAna()
        {
            InitializeComponent();
        }

        private void btnMusteri_Click(object sender, EventArgs e)
        {
            using (var form = new FrmMusteri()) form.ShowDialog(this);
        }

        private void btnPersonel_Click(object sender, EventArgs e)
        {
            using (var form = new FrmPersonel()) form.ShowDialog(this);
        }

        private void btnIsEmri_Click(object sender, EventArgs e)
        {
            using (var form = new FrmIsEmri()) form.ShowDialog(this);
        }

        private void btnTakip_Click(object sender, EventArgs e)
        {
            using (var form = new FrmTakip()) form.ShowDialog(this);
        }
    }
}
