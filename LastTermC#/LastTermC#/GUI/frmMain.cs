using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Text;
using System.Windows.Forms;

namespace LastTermC_.GUI
{
    public partial class frmMain : Form
    {
        public frmMain()
        {
            InitializeComponent();
        }

        private void quảnLýHoáĐơnToolStripMenuItem_Click(object sender, EventArgs e)
        {
            MoPOS(hoaDon: true);
        }

        // Mo form POS (da mo thi dua len truoc) va chuyen toi tab Hoa don hoac Ban hang
        private void MoPOS(bool hoaDon)
        {
            MoForm<frmPOS>();
            MdiChildren.OfType<frmPOS>().First().ChonTab(hoaDon);
        }

        private void MoBaoCao()
        {
            MoForm<frmPOS>();
            MdiChildren.OfType<frmPOS>().First().ChonTabBaoCao();
        }
    }
}
