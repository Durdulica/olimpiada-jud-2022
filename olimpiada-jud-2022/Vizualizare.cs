using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace olimpiada_jud_2022
{
    public partial class Vizualizare : Form
    {
        Utilizator utilizator;
        List<Harti> harti;
        List<Masurare> masurari;

        public Vizualizare(Utilizator utilizator, List<Harti> harti, List<Masurare> masurari)
        {
            InitializeComponent();
            this.utilizator = utilizator;
            this.harti = harti;
            this.masurari = masurari;
        }

        private void Vizualizare_Load(object sender, EventArgs e)
        {
        }

        protected override bool ProcessCmdKey(ref Message msg, Keys keyData)
        {
            if(keyData == Keys.Escape)
            {
                Close();
                return true;
            }

            return base.ProcessCmdKey(ref msg, keyData);
        }

        private void Vizualizare_FormClosed(object sender, FormClosedEventArgs e)
        {
            if (e.CloseReason == CloseReason.UserClosing) 
            {
                Application.Exit();
            }
        }
    }
}
