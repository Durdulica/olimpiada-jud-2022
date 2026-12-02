using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace olimpiada_jud_2022
{
    public partial class Autentificare : Form
    {
        List<Utilizator> utilizatori;
        List<Harti> harti;
        List<Masurare> masurari;
        string cale = Path.Combine(Application.StartupPath, "..", "..", "Fisiere");

        public Autentificare()
        {
            InitializeComponent();
        }

        private void Autentificare_Load(object sender, EventArgs e)
        {
            List<string> erori = new List<string>();
            utilizatori = Date.CitireUtilizatori(cale, erori);
            harti = Date.CitireHarti(cale, erori);
            masurari = Date.CitireMasurari(cale, harti, erori);

            foreach (string s in erori)
            {
                MessageBox.Show(s, "Eroare", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btnLogare_Click(object sender, EventArgs e)
        {
            Utilizator utilizator = utilizatori.FirstOrDefault(u => u.NumeUtilizator == txtNume.Text);

            if (utilizator == null || utilizator.Parola != txtParola.Text)
            {
                MessageBox.Show("Nume de utilizator si/sau parola invalida!", "Avertizare", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                txtNume.Focus();
                txtNume.Text = "";
                txtParola.Text = "";
                return;
            }

            utilizator.UltimaUtilizare = DateTime.Now;
            Vizualizare vizualizare = new Vizualizare(utilizator, harti, masurari);
            Hide();
            vizualizare.ShowDialog();
        }

        protected override bool ProcessCmdKey(ref Message msg, Keys keyData)
        {
            if (keyData == Keys.Escape)
            {
                Close();
                return true;
            }

            return base.ProcessCmdKey(ref msg, keyData);
        }

        private void Autentificare_FormClosed(object sender, FormClosedEventArgs e)
        {
            if(e.CloseReason == CloseReason.UserClosing)
            {
                Application.Exit();
            }
        }

        private void btnInregistrare_Click(object sender, EventArgs e)
        {
            Inregistrare inregistrare = new Inregistrare(utilizatori, harti, masurari);
            Hide();
            inregistrare.ShowDialog();
        }
    }
}
