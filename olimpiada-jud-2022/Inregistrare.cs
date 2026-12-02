using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Windows.Forms;

namespace olimpiada_jud_2022
{
    public partial class Inregistrare : Form
    {
        List<Utilizator> utilizatori;
        List<Harti> harti;
        List<Masurare> masurari;
        
        public Inregistrare(List<Utilizator> utilizatori, List<Harti> harti, List<Masurare> masurari)
        {
            InitializeComponent();
            this.utilizatori = utilizatori;
            this.harti = harti;
            this.masurari = masurari;
        }

        private void btnRenunta_Click(object sender, EventArgs e)
        {
            Hide();
            Autentificare aut = new Autentificare();
            aut.Show();
       }

        private void btnSalvare_Click(object sender, EventArgs e)
        {
            if(txtNume.Text.Length < 4)
            {
                MessageBox.Show("Numele trebuie sa aiba cel putin 4 caractere!", "Avertizare",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                txtNume.Focus();
                return;
            }

            if(utilizatori.FirstOrDefault(u => u.NumeUtilizator == txtNume.Text) != null)
            {
                MessageBox.Show("Exista deja un utilizator cu acest nume!", "Avertizare",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                txtNume.Focus();
                return;
            }

            if (txtParola.Text.Length < 6) 
            {
                MessageBox.Show("Parola trebuie sa aiba cel putin 6 caractere!", "Avertizare",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                txtParola.Focus();
                return;
            }

            if (txtParola2.Text != txtParola.Text) 
            {
                MessageBox.Show("Parolele nu coincid!", "Avertizare", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                txtParola2.Focus();
                return;
            }

            if(txtEmail.Text.Contains("@") == false)
            {
                MessageBox.Show("Email invalid!", "Avertizare", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                txtEmail.Focus();
                return;
            }

            Utilizator ut = new Utilizator(utilizatori.Count, txtNume.Text, txtParola.Text, txtEmail.Text, DateTime.Now);
            utilizatori.Add(ut);

            var writer = new StreamWriter(Path.Combine(Application.StartupPath, "..", "..", "Fisiere", "utilizatori.txt"));
            foreach (Utilizator uti in utilizatori) 
            {
                writer.WriteLine(uti.ToString());
            }
            writer.Write(ut.ToString());
            writer.Close();

            MessageBox.Show("Cont creat cu succes!", "Informare", MessageBoxButtons.OK, MessageBoxIcon.Information);

            Autentificare autentificare = new Autentificare();
            Hide();
            
            autentificare.ShowDialog();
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

        private void Inregistrare_FormClosed(object sender, FormClosedEventArgs e)
        {
            if (e.CloseReason == CloseReason.UserClosing) 
            {
                Application.Exit();
            }
        }
    }
}
