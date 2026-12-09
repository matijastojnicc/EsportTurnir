namespace UI
{
    partial class Form1
    {
        private System.ComponentModel.IContainer components = null;

        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        private void InitializeComponent()
        {
            tabControl1 = new System.Windows.Forms.TabControl();
            tabTimovi = new System.Windows.Forms.TabPage();
            dgvIgraci = new System.Windows.Forms.DataGridView();
            btnDodajIgraca = new System.Windows.Forms.Button();
            txtKda = new System.Windows.Forms.TextBox();
            lblKda = new System.Windows.Forms.Label();
            txtUloga = new System.Windows.Forms.TextBox();
            lblUloga = new System.Windows.Forms.Label();
            txtNadimak = new System.Windows.Forms.TextBox();
            lblNadimak = new System.Windows.Forms.Label();
            txtIme = new System.Windows.Forms.TextBox();
            lblIme = new System.Windows.Forms.Label();
            cmbTimovi = new System.Windows.Forms.ComboBox();
            lblTim = new System.Windows.Forms.Label();
            txtPretraga = new System.Windows.Forms.TextBox();
            lblPretraga = new System.Windows.Forms.Label();
            btnDodajTim = new System.Windows.Forms.Button();
            txtNoviTim = new System.Windows.Forms.TextBox();
            lblNoviTim = new System.Windows.Forms.Label();
            tabMecevi = new System.Windows.Forms.TabPage();
            dgvMecevi = new System.Windows.Forms.DataGridView();
            btnSacuvajRez = new System.Windows.Forms.Button();
            numRezB = new System.Windows.Forms.NumericUpDown();
            lblRezB = new System.Windows.Forms.Label();
            numRezA = new System.Windows.Forms.NumericUpDown();
            lblRezA = new System.Windows.Forms.Label();
            btnGenPlejof = new System.Windows.Forms.Button();
            btnGenGrupe = new System.Windows.Forms.Button();
            tabTabela = new System.Windows.Forms.TabPage();
            dgvTabela = new System.Windows.Forms.DataGridView();
            lblMvp = new System.Windows.Forms.Label();

            tabControl1.SuspendLayout();
            tabTimovi.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)dgvIgraci).BeginInit();
            tabMecevi.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)dgvMecevi).BeginInit();
            ((System.ComponentModel.ISupportInitialize)numRezB).BeginInit();
            ((System.ComponentModel.ISupportInitialize)numRezA).BeginInit();
            tabTabela.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)dgvTabela).BeginInit();
            SuspendLayout();

            tabControl1.Controls.Add(tabTimovi);
            tabControl1.Controls.Add(tabMecevi);
            tabControl1.Controls.Add(tabTabela);
            tabControl1.Dock = System.Windows.Forms.DockStyle.Fill;
            tabControl1.Location = new System.Drawing.Point(0, 0);
            tabControl1.Name = "tabControl1";
            tabControl1.SelectedIndex = 0;
            tabControl1.Size = new System.Drawing.Size(904, 581);
            tabControl1.TabIndex = 0;

            tabTimovi.Controls.Add(dgvIgraci);
            tabTimovi.Controls.Add(btnDodajIgraca);
            tabTimovi.Controls.Add(txtKda);
            tabTimovi.Controls.Add(lblKda);
            tabTimovi.Controls.Add(txtUloga);
            tabTimovi.Controls.Add(lblUloga);
            tabTimovi.Controls.Add(txtNadimak);
            tabTimovi.Controls.Add(lblNadimak);
            tabTimovi.Controls.Add(txtIme);
            tabTimovi.Controls.Add(lblIme);
            tabTimovi.Controls.Add(cmbTimovi);
            tabTimovi.Controls.Add(lblTim);
            tabTimovi.Controls.Add(txtPretraga);
            tabTimovi.Controls.Add(lblPretraga);
            tabTimovi.Controls.Add(btnDodajTim);
            tabTimovi.Controls.Add(txtNoviTim);
            tabTimovi.Controls.Add(lblNoviTim);
            tabTimovi.Location = new System.Drawing.Point(4, 24);
            tabTimovi.Name = "tabTimovi";
            tabTimovi.Size = new System.Drawing.Size(896, 553);
            tabTimovi.Text = "Timovi i Igrači";
            tabTimovi.UseVisualStyleBackColor = true;

            lblNoviTim.AutoSize = true;
            lblNoviTim.Location = new System.Drawing.Point(15, 18);
            lblNoviTim.Name = "lblNoviTim";
            lblNoviTim.Text = "Novi tim:";

            txtNoviTim.Location = new System.Drawing.Point(80, 15);
            txtNoviTim.Name = "txtNoviTim";
            txtNoviTim.PlaceholderText = "Naziv novog tima";
            txtNoviTim.Size = new System.Drawing.Size(170, 23);

            btnDodajTim.Location = new System.Drawing.Point(260, 13);
            btnDodajTim.Name = "btnDodajTim";
            btnDodajTim.Size = new System.Drawing.Size(110, 27);
            btnDodajTim.Text = "Dodaj tim";
            btnDodajTim.UseVisualStyleBackColor = true;
            btnDodajTim.Click += btnDodajTim_Click;

            lblPretraga.AutoSize = true;
            lblPretraga.Location = new System.Drawing.Point(510, 18);
            lblPretraga.Name = "lblPretraga";
            lblPretraga.Text = "Pretraga nadimka:";

            txtPretraga.Anchor = System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left | System.Windows.Forms.AnchorStyles.Right;
            txtPretraga.Location = new System.Drawing.Point(625, 15);
            txtPretraga.Name = "txtPretraga";
            txtPretraga.PlaceholderText = "Pretraži igrača po nadimku...";
            txtPretraga.Size = new System.Drawing.Size(250, 23);
            txtPretraga.TextChanged += txtPretraga_TextChanged;

            lblTim.AutoSize = true;
            lblTim.Location = new System.Drawing.Point(15, 55);
            lblTim.Name = "lblTim";
            lblTim.Text = "Tim:";

            cmbTimovi.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            cmbTimovi.Location = new System.Drawing.Point(15, 75);
            cmbTimovi.Name = "cmbTimovi";
            cmbTimovi.Size = new System.Drawing.Size(140, 23);

            lblIme.AutoSize = true;
            lblIme.Location = new System.Drawing.Point(165, 55);
            lblIme.Name = "lblIme";
            lblIme.Text = "Ime:";

            txtIme.Location = new System.Drawing.Point(165, 75);
            txtIme.Name = "txtIme";
            txtIme.Size = new System.Drawing.Size(120, 23);

            lblNadimak.AutoSize = true;
            lblNadimak.Location = new System.Drawing.Point(295, 55);
            lblNadimak.Name = "lblNadimak";
            lblNadimak.Text = "Nadimak:";

            txtNadimak.Location = new System.Drawing.Point(295, 75);
            txtNadimak.Name = "txtNadimak";
            txtNadimak.Size = new System.Drawing.Size(120, 23);

            lblUloga.AutoSize = true;
            lblUloga.Location = new System.Drawing.Point(425, 55);
            lblUloga.Name = "lblUloga";
            lblUloga.Text = "Uloga:";

            txtUloga.Location = new System.Drawing.Point(425, 75);
            txtUloga.Name = "txtUloga";
            txtUloga.Size = new System.Drawing.Size(110, 23);

            lblKda.AutoSize = true;
            lblKda.Location = new System.Drawing.Point(545, 55);
            lblKda.Name = "lblKda";
            lblKda.Text = "KDA:";

            txtKda.Location = new System.Drawing.Point(545, 75);
            txtKda.Name = "txtKda";
            txtKda.PlaceholderText = "npr. 1.25";
            txtKda.Size = new System.Drawing.Size(90, 23);

            btnDodajIgraca.Location = new System.Drawing.Point(650, 73);
            btnDodajIgraca.Name = "btnDodajIgraca";
            btnDodajIgraca.Size = new System.Drawing.Size(125, 27);
            btnDodajIgraca.Text = "Dodaj igrača";
            btnDodajIgraca.UseVisualStyleBackColor = true;
            btnDodajIgraca.Click += btnDodajIgraca_Click;

            dgvIgraci.AllowUserToAddRows = false;
            dgvIgraci.Anchor = System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left | System.Windows.Forms.AnchorStyles.Right;
            dgvIgraci.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.Fill;
            dgvIgraci.Location = new System.Drawing.Point(15, 118);
            dgvIgraci.Name = "dgvIgraci";
            dgvIgraci.ReadOnly = true;
            dgvIgraci.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
            dgvIgraci.Size = new System.Drawing.Size(860, 420);

            tabMecevi.Controls.Add(dgvMecevi);
            tabMecevi.Controls.Add(btnSacuvajRez);
            tabMecevi.Controls.Add(numRezB);
            tabMecevi.Controls.Add(lblRezB);
            tabMecevi.Controls.Add(numRezA);
            tabMecevi.Controls.Add(lblRezA);
            tabMecevi.Controls.Add(btnGenPlejof);
            tabMecevi.Controls.Add(btnGenGrupe);
            tabMecevi.Location = new System.Drawing.Point(4, 24);
            tabMecevi.Name = "tabMecevi";
            tabMecevi.Size = new System.Drawing.Size(896, 553);
            tabMecevi.Text = "Mečevi i Plej-of";
            tabMecevi.UseVisualStyleBackColor = true;

            btnGenGrupe.Location = new System.Drawing.Point(15, 15);
            btnGenGrupe.Name = "btnGenGrupe";
            btnGenGrupe.Size = new System.Drawing.Size(165, 30);
            btnGenGrupe.Text = "Generiši grupnu fazu";
            btnGenGrupe.UseVisualStyleBackColor = true;
            btnGenGrupe.Click += btnGenGrupe_Click;

            btnGenPlejof.Location = new System.Drawing.Point(190, 15);
            btnGenPlejof.Name = "btnGenPlejof";
            btnGenPlejof.Size = new System.Drawing.Size(175, 30);
            btnGenPlejof.Text = "Generiši Plej-of (Top 4)";
            btnGenPlejof.UseVisualStyleBackColor = true;
            btnGenPlejof.Click += btnGenPlejof_Click;

            lblRezA.AutoSize = true;
            lblRezA.Location = new System.Drawing.Point(400, 22);
            lblRezA.Name = "lblRezA";
            lblRezA.Text = "Rez A:";

            numRezA.Location = new System.Drawing.Point(448, 19);
            numRezA.Name = "numRezA";
            numRezA.Size = new System.Drawing.Size(60, 23);

            lblRezB.AutoSize = true;
            lblRezB.Location = new System.Drawing.Point(520, 22);
            lblRezB.Name = "lblRezB";
            lblRezB.Text = "Rez B:";

            numRezB.Location = new System.Drawing.Point(568, 19);
            numRezB.Name = "numRezB";
            numRezB.Size = new System.Drawing.Size(60, 23);

            btnSacuvajRez.Location = new System.Drawing.Point(645, 15);
            btnSacuvajRez.Name = "btnSacuvajRez";
            btnSacuvajRez.Size = new System.Drawing.Size(185, 30);
            btnSacuvajRez.Text = "Sačuvaj rezultat meča";
            btnSacuvajRez.UseVisualStyleBackColor = true;
            btnSacuvajRez.Click += btnSacuvajRez_Click;

            dgvMecevi.AllowUserToAddRows = false;
            dgvMecevi.Anchor = System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left | System.Windows.Forms.AnchorStyles.Right;
            dgvMecevi.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.Fill;
            dgvMecevi.Location = new System.Drawing.Point(15, 60);
            dgvMecevi.Name = "dgvMecevi";
            dgvMecevi.ReadOnly = true;
            dgvMecevi.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
            dgvMecevi.Size = new System.Drawing.Size(860, 478);

            tabTabela.Controls.Add(dgvTabela);
            tabTabela.Controls.Add(lblMvp);
            tabTabela.Location = new System.Drawing.Point(4, 24);
            tabTabela.Name = "tabTabela";
            tabTabela.Size = new System.Drawing.Size(896, 553);
            tabTabela.Text = "Tabela i MVP";
            tabTabela.UseVisualStyleBackColor = true;

            lblMvp.AutoSize = true;
            lblMvp.Font = new System.Drawing.Font("Segoe UI", 12F, System.Drawing.FontStyle.Bold);
            lblMvp.Location = new System.Drawing.Point(15, 15);
            lblMvp.Name = "lblMvp";
            lblMvp.Text = "Trenutni MVP turnira: -";

            dgvTabela.AllowUserToAddRows = false;
            dgvTabela.Anchor = System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left | System.Windows.Forms.AnchorStyles.Right;
            dgvTabela.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.Fill;
            dgvTabela.Location = new System.Drawing.Point(15, 55);
            dgvTabela.Name = "dgvTabela";
            dgvTabela.ReadOnly = true;
            dgvTabela.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
            dgvTabela.Size = new System.Drawing.Size(860, 483);

            AutoScaleDimensions = new System.Drawing.SizeF(7F, 15F);
            AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            ClientSize = new System.Drawing.Size(904, 581);
            Controls.Add(tabControl1);
            Name = "Form1";
            StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            Text = "E-Sport Turnir Menadžer";
            Load += Form1_Load;

            tabControl1.ResumeLayout(false);
            tabTimovi.ResumeLayout(false);
            tabTimovi.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)dgvIgraci).EndInit();
            tabMecevi.ResumeLayout(false);
            tabMecevi.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)dgvMecevi).EndInit();
            ((System.ComponentModel.ISupportInitialize)numRezB).EndInit();
            ((System.ComponentModel.ISupportInitialize)numRezA).EndInit();
            tabTabela.ResumeLayout(false);
            tabTabela.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)dgvTabela).EndInit();
            ResumeLayout(false);
        }

        #endregion

        private System.Windows.Forms.TabControl tabControl1;
        private System.Windows.Forms.TabPage tabTimovi;
        private System.Windows.Forms.TabPage tabMecevi;
        private System.Windows.Forms.TabPage tabTabela;
        private System.Windows.Forms.Label lblNoviTim;
        private System.Windows.Forms.TextBox txtNoviTim;
        private System.Windows.Forms.Button btnDodajTim;
        private System.Windows.Forms.Label lblPretraga;
        private System.Windows.Forms.TextBox txtPretraga;
        private System.Windows.Forms.Label lblTim;
        private System.Windows.Forms.ComboBox cmbTimovi;
        private System.Windows.Forms.Label lblIme;
        private System.Windows.Forms.TextBox txtIme;
        private System.Windows.Forms.Label lblNadimak;
        private System.Windows.Forms.TextBox txtNadimak;
        private System.Windows.Forms.Label lblUloga;
        private System.Windows.Forms.TextBox txtUloga;
        private System.Windows.Forms.Label lblKda;
        private System.Windows.Forms.TextBox txtKda;
        private System.Windows.Forms.Button btnDodajIgraca;
        private System.Windows.Forms.DataGridView dgvIgraci;
        private System.Windows.Forms.Button btnGenGrupe;
        private System.Windows.Forms.Button btnGenPlejof;
        private System.Windows.Forms.Label lblRezA;
        private System.Windows.Forms.NumericUpDown numRezA;
        private System.Windows.Forms.Label lblRezB;
        private System.Windows.Forms.NumericUpDown numRezB;
        private System.Windows.Forms.Button btnSacuvajRez;
        private System.Windows.Forms.DataGridView dgvMecevi;
        private System.Windows.Forms.Label lblMvp;
        private System.Windows.Forms.DataGridView dgvTabela;
    }
}
