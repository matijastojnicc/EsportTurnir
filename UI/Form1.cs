using System;
using System.Globalization;
using System.Linq;
using System.Windows.Forms;
using BusinessLogic;

namespace UI
{
    public partial class Form1 : Form
    {
        private readonly TurnirService _servis = new();

        public Form1()
        {
            InitializeComponent();
        }

        private void Form1_Load(object? sender, EventArgs e)
        {
            OsveziTimoveIIgrace();
        }

        private void btnDodajTim_Click(object? sender, EventArgs e)
        {
            var res = _servis.DodajTim(txtNoviTim.Text);
            if (res != "OK")
            {
                MessageBox.Show(res);
                return;
            }

            txtNoviTim.Clear();
            OsveziTimoveIIgrace();
        }

        private void btnDodajIgraca_Click(object? sender, EventArgs e)
        {
            string kdaTekst = txtKda.Text.Trim().Replace(',', '.');
            if (!double.TryParse(kdaTekst, NumberStyles.Any, CultureInfo.InvariantCulture, out double kda))
            {
                MessageBox.Show("Unesite validan KDA broj (npr. 1.25).");
                return;
            }

            var res = _servis.DodajIgraca(cmbTimovi.Text, txtIme.Text, "", txtNadimak.Text, txtUloga.Text, kda);
            if (res != "OK")
            {
                MessageBox.Show(res);
                return;
            }

            txtIme.Clear();
            txtNadimak.Clear();
            txtUloga.Clear();
            txtKda.Clear();
            OsveziTimoveIIgrace();
        }

        private void txtPretraga_TextChanged(object? sender, EventArgs e)
        {
            OsveziIgrace();
        }

        private void btnGenGrupe_Click(object? sender, EventArgs e) { }
        private void btnGenPlejof_Click(object? sender, EventArgs e) { }
        private void btnSacuvajRez_Click(object? sender, EventArgs e) { }

        private void OsveziIgrace()
        {
            dgvIgraci.DataSource = _servis.PretraziIgrace(txtPretraga.Text)
                .Select(i => new { i.Nadimak, i.Ime, i.Uloga, i.KDA, Tim = i.NazivTima })
                .ToList();
        }

        private void OsveziTimoveIIgrace()
        {
            var timovi = _servis.VratiTimove();
            cmbTimovi.DataSource = null;
            cmbTimovi.DataSource = timovi.Select(t => t.Naziv).ToList();
            OsveziIgrace();
        }
    }
}
