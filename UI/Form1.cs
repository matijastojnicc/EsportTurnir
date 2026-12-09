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
            OsveziSve();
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
            OsveziSve();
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
            OsveziSve();
        }

        private void txtPretraga_TextChanged(object? sender, EventArgs e)
        {
            OsveziIgrace();
        }

        private void btnGenGrupe_Click(object? sender, EventArgs e)
        {
            var res = _servis.GenerisiGrupnuFazu();
            MessageBox.Show(res == "OK" ? "Grupna faza je uspešno generisana!" : res);
            OsveziSve();
        }

        private void btnGenPlejof_Click(object? sender, EventArgs e)
        {
            var res = _servis.GenerisiPlejof();
            MessageBox.Show(res == "OK" ? "Plej-of polufinala su uspešno generisana!" : res);
            OsveziSve();
        }

        private void btnSacuvajRez_Click(object? sender, EventArgs e)
        {
            if (dgvMecevi.CurrentRow?.Cells["Id"].Value is not int id) return;

            var res = _servis.UnesiRezultat(id, (int)numRezA.Value, (int)numRezB.Value);
            if (res != "OK")
            {
                MessageBox.Show(res);
                return;
            }

            OsveziSve();
        }

        private void OsveziIgrace()
        {
            dgvIgraci.DataSource = _servis.PretraziIgrace(txtPretraga.Text)
                .Select(i => new { i.Nadimak, i.Ime, i.Uloga, i.KDA, Tim = i.NazivTima })
                .ToList();
        }

        private void OsveziSve()
        {
            var timovi = _servis.VratiSortiranuTabelu();
            cmbTimovi.DataSource = null;
            cmbTimovi.DataSource = timovi.Select(t => t.Naziv).ToList();

            OsveziIgrace();

            dgvTabela.DataSource = timovi
                .Select(t => new { t.Naziv, t.Pobede, t.Porazi, t.RazlikaRundi, t.Bodovi })
                .ToList();

            dgvMecevi.DataSource = _servis.VratiMeceve()
                .Select(m => new { m.Id, m.TipMeca, m.TimA, m.RezultatA, m.RezultatB, m.TimB, m.Pobednik })
                .ToList();

            var mvp = _servis.VratiMVP();
            lblMvp.Text = mvp != null
                ? $"Trenutni MVP turnira: {mvp.Nadimak} ({mvp.NazivTima}) - KDA: {mvp.KDA:F2}"
                : "Trenutni MVP turnira: Nema igrača.";
        }
    }
}
