using System;
using System.Drawing;
using System.Linq;
using System.Windows.Forms;

namespace KAVEZO
{
    public class UjKaveForm : Form
    {
        public string sor;

        Color hatter = Color.FromArgb(250, 222, 236);
        Color gombSzin = Color.FromArgb(244, 190, 218);
        Color krem = Color.FromArgb(255, 250, 236);
        Color szoveg = Color.FromArgb(110, 40, 80);
        Color sotet = Color.FromArgb(60, 30, 50);

        TextBox nevBox;
        ComboBox tipusBox;
        TextBox eredetBox;
        ComboBox porkolesBox;
        NumericUpDown intenzitasBox;
        NumericUpDown savassagBox;
        NumericUpDown edessegBox;
        NumericUpDown keserusegBox;
        TextBox izekBox;
        NumericUpDown arBox;
        CheckBox tejesBox;
        CheckBox koffeinmentesBox;
        CheckBox elerhetoBox;

        public UjKaveForm(string[] tipusok)
        {
            Text = "♥ - Új kávé felvétele";
            ClientSize = new Size(460, 480);
            FormBorderStyle = FormBorderStyle.FixedDialog;
            MaximizeBox = false;
            MinimizeBox = false;
            StartPosition = FormStartPosition.CenterParent;
            BackColor = hatter;
            Font = new Font("Courier New", 10, FontStyle.Bold);
            ForeColor = szoveg;

            string[] cimkek = { "Név:", "Típus:", "Eredet:", "Pörkölés:", "Intenzitás (1-5):", "Savasság (1-5):",
                                "Édesség (1-5):", "Keserűség (1-5):", "Ízjegyek (vesszővel):", "Ár (Ft):" };
            for (int i = 0; i < cimkek.Length; i++)
            {
                Label cimke = new Label();
                cimke.Text = cimkek[i];
                cimke.Location = new Point(15, 22 + i * 34);
                cimke.AutoSize = true;
                Controls.Add(cimke);
            }

            nevBox = new TextBox();
            nevBox.Location = new Point(200, 18);
            nevBox.Width = 240;

            tipusBox = new ComboBox();
            tipusBox.Location = new Point(200, 52);
            tipusBox.Width = 240;
            tipusBox.Items.AddRange(tipusok);
            if (tipusBox.Items.Count > 0)
            {
                tipusBox.SelectedIndex = 0;
            }

            eredetBox = new TextBox();
            eredetBox.Location = new Point(200, 86);
            eredetBox.Width = 240;

            porkolesBox = new ComboBox();
            porkolesBox.Location = new Point(200, 120);
            porkolesBox.Width = 240;
            porkolesBox.DropDownStyle = ComboBoxStyle.DropDownList;
            porkolesBox.Items.AddRange(new string[] { "Világos", "Közepes", "Sötét" });
            porkolesBox.SelectedIndex = 1;

            intenzitasBox = Szam(200, 154, 80, 1, 5, 3);
            savassagBox = Szam(200, 188, 80, 1, 5, 3);
            edessegBox = Szam(200, 222, 80, 1, 5, 3);
            keserusegBox = Szam(200, 256, 80, 1, 5, 3);

            izekBox = new TextBox();
            izekBox.Location = new Point(200, 290);
            izekBox.Width = 240;

            arBox = Szam(200, 324, 120, 1, 100000, 1000);
            arBox.Increment = 50;

            nevBox.BackColor = krem;
            tipusBox.BackColor = krem;
            eredetBox.BackColor = krem;
            porkolesBox.BackColor = krem;
            izekBox.BackColor = krem;

            Controls.Add(nevBox);
            Controls.Add(tipusBox);
            Controls.Add(eredetBox);
            Controls.Add(porkolesBox);
            Controls.Add(izekBox);

            tejesBox = Pipa("Tejes", 15, 368);
            koffeinmentesBox = Pipa("Koffeinmentes", 140, 368);
            elerhetoBox = Pipa("Elérhető", 330, 368);
            elerhetoBox.Checked = true;

            Button mentesGomb = Gomb("Mentés", 90, 420, 120, 36);
            Button megseGomb = Gomb("Mégse", 250, 420, 120, 36);
            megseGomb.DialogResult = DialogResult.Cancel;
            mentesGomb.Click += (s, e) => Mentes();
            AcceptButton = mentesGomb;
            CancelButton = megseGomb;
        }

        NumericUpDown Szam(int x, int y, int szeles, int min, int max, int ertek)
        {
            NumericUpDown szam = new NumericUpDown();
            szam.Location = new Point(x, y);
            szam.Width = szeles;
            szam.Minimum = min;
            szam.Maximum = max;
            szam.Value = ertek;
            szam.BackColor = krem;
            szam.ForeColor = szoveg;
            Controls.Add(szam);
            return szam;
        }

        CheckBox Pipa(string felirat, int x, int y)
        {
            CheckBox pipa = new CheckBox();
            pipa.Text = felirat;
            pipa.Location = new Point(x, y);
            pipa.AutoSize = true;
            Controls.Add(pipa);
            return pipa;
        }

        Button Gomb(string felirat, int x, int y, int szeles, int magas)
        {
            Button gomb = new Button();
            gomb.Text = felirat;
            gomb.Location = new Point(x, y);
            gomb.Size = new Size(szeles, magas);
            gomb.FlatStyle = FlatStyle.Flat;
            gomb.FlatAppearance.BorderColor = sotet;
            gomb.FlatAppearance.BorderSize = 2;
            gomb.BackColor = gombSzin;
            gomb.ForeColor = szoveg;
            Controls.Add(gomb);
            return gomb;
        }

        void Mentes()
        {
            if (nevBox.Text.Trim() == "" || tipusBox.Text.Trim() == "" || eredetBox.Text.Trim() == "")
            {
                MessageBox.Show("A név, a típus és az eredet megadása kötelező!", "Hiba");
                return;
            }

            // a ; a txt elválasztója, ezért kicserélem
            string nev = nevBox.Text.Replace(";", ",").Trim();
            string tipus = tipusBox.Text.Replace(";", ",").Trim();
            string eredet = eredetBox.Text.Replace(";", ",").Trim();
            string izek = string.Join(",", izekBox.Text.Replace(";", ",").Split(',').Select(x => x.Trim()).Where(x => x != ""));

            sor = $"{nev};{tipus};{eredet};{porkolesBox.Text};" +
                  $"{(int)intenzitasBox.Value};{(int)savassagBox.Value};{(int)edessegBox.Value};{(int)keserusegBox.Value};" +
                  $"{izek};{(int)arBox.Value};{(tejesBox.Checked ? 1 : 0)};{(koffeinmentesBox.Checked ? 1 : 0)};{(elerhetoBox.Checked ? 1 : 0)}";
            DialogResult = DialogResult.OK;
        }
    }
}
