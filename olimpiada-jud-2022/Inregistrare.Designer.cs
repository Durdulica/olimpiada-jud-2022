namespace olimpiada_jud_2022
{
    partial class Inregistrare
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
            this.lblNume = new System.Windows.Forms.Label();
            this.lblEmail = new System.Windows.Forms.Label();
            this.lblParola2 = new System.Windows.Forms.Label();
            this.lblParola = new System.Windows.Forms.Label();
            this.txtNume = new System.Windows.Forms.TextBox();
            this.txtParola = new System.Windows.Forms.TextBox();
            this.txtParola2 = new System.Windows.Forms.TextBox();
            this.txtEmail = new System.Windows.Forms.TextBox();
            this.btnSalvare = new System.Windows.Forms.Button();
            this.btnRenunta = new System.Windows.Forms.Button();
            this.SuspendLayout();
            // 
            // lblNume
            // 
            this.lblNume.AutoSize = true;
            this.lblNume.BackColor = System.Drawing.Color.Transparent;
            this.lblNume.Location = new System.Drawing.Point(101, 64);
            this.lblNume.Name = "lblNume";
            this.lblNume.Size = new System.Drawing.Size(128, 19);
            this.lblNume.TabIndex = 0;
            this.lblNume.Text = "Nume de utilizator";
            // 
            // lblEmail
            // 
            this.lblEmail.AutoSize = true;
            this.lblEmail.BackColor = System.Drawing.Color.Transparent;
            this.lblEmail.Location = new System.Drawing.Point(101, 327);
            this.lblEmail.Name = "lblEmail";
            this.lblEmail.Size = new System.Drawing.Size(45, 19);
            this.lblEmail.TabIndex = 2;
            this.lblEmail.Text = "Email";
            // 
            // lblParola2
            // 
            this.lblParola2.AutoSize = true;
            this.lblParola2.BackColor = System.Drawing.Color.Transparent;
            this.lblParola2.Location = new System.Drawing.Point(101, 238);
            this.lblParola2.Name = "lblParola2";
            this.lblParola2.Size = new System.Drawing.Size(125, 19);
            this.lblParola2.TabIndex = 3;
            this.lblParola2.Text = "Confirmare parola";
            // 
            // lblParola
            // 
            this.lblParola.AutoSize = true;
            this.lblParola.BackColor = System.Drawing.Color.Transparent;
            this.lblParola.Location = new System.Drawing.Point(101, 151);
            this.lblParola.Name = "lblParola";
            this.lblParola.Size = new System.Drawing.Size(50, 19);
            this.lblParola.TabIndex = 4;
            this.lblParola.Text = "Parola";
            // 
            // txtNume
            // 
            this.txtNume.Location = new System.Drawing.Point(125, 97);
            this.txtNume.Name = "txtNume";
            this.txtNume.Size = new System.Drawing.Size(315, 27);
            this.txtNume.TabIndex = 5;
            // 
            // txtParola
            // 
            this.txtParola.Location = new System.Drawing.Point(125, 184);
            this.txtParola.Name = "txtParola";
            this.txtParola.PasswordChar = '*';
            this.txtParola.Size = new System.Drawing.Size(315, 27);
            this.txtParola.TabIndex = 6;
            // 
            // txtParola2
            // 
            this.txtParola2.Location = new System.Drawing.Point(125, 271);
            this.txtParola2.Name = "txtParola2";
            this.txtParola2.PasswordChar = '*';
            this.txtParola2.Size = new System.Drawing.Size(315, 27);
            this.txtParola2.TabIndex = 7;
            // 
            // txtEmail
            // 
            this.txtEmail.Location = new System.Drawing.Point(125, 361);
            this.txtEmail.Name = "txtEmail";
            this.txtEmail.Size = new System.Drawing.Size(315, 27);
            this.txtEmail.TabIndex = 8;
            // 
            // btnSalvare
            // 
            this.btnSalvare.Location = new System.Drawing.Point(105, 448);
            this.btnSalvare.Name = "btnSalvare";
            this.btnSalvare.Size = new System.Drawing.Size(139, 48);
            this.btnSalvare.TabIndex = 9;
            this.btnSalvare.Text = "Salvare";
            this.btnSalvare.UseVisualStyleBackColor = true;
            this.btnSalvare.Click += new System.EventHandler(this.btnSalvare_Click);
            // 
            // btnRenunta
            // 
            this.btnRenunta.Location = new System.Drawing.Point(301, 448);
            this.btnRenunta.Name = "btnRenunta";
            this.btnRenunta.Size = new System.Drawing.Size(139, 48);
            this.btnRenunta.TabIndex = 10;
            this.btnRenunta.Text = "Renunta";
            this.btnRenunta.UseVisualStyleBackColor = true;
            this.btnRenunta.Click += new System.EventHandler(this.btnRenunta_Click);
            // 
            // Inregistrare
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 19F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackgroundImage = global::olimpiada_jud_2022.Properties.Resources.back6;
            this.ClientSize = new System.Drawing.Size(613, 537);
            this.Controls.Add(this.btnRenunta);
            this.Controls.Add(this.btnSalvare);
            this.Controls.Add(this.txtEmail);
            this.Controls.Add(this.txtParola2);
            this.Controls.Add(this.txtParola);
            this.Controls.Add(this.txtNume);
            this.Controls.Add(this.lblParola);
            this.Controls.Add(this.lblParola2);
            this.Controls.Add(this.lblEmail);
            this.Controls.Add(this.lblNume);
            this.Font = new System.Drawing.Font("Calibri", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedDialog;
            this.Margin = new System.Windows.Forms.Padding(4);
            this.MaximizeBox = false;
            this.Name = "Inregistrare";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "Inregistrare";
            this.FormClosed += new System.Windows.Forms.FormClosedEventHandler(this.Inregistrare_FormClosed);
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.Label lblNume;
        private System.Windows.Forms.Label lblEmail;
        private System.Windows.Forms.Label lblParola2;
        private System.Windows.Forms.Label lblParola;
        private System.Windows.Forms.TextBox txtNume;
        private System.Windows.Forms.TextBox txtParola;
        private System.Windows.Forms.TextBox txtParola2;
        private System.Windows.Forms.TextBox txtEmail;
        private System.Windows.Forms.Button btnSalvare;
        private System.Windows.Forms.Button btnRenunta;
    }
}