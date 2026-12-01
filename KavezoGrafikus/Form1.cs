using System;
using System.Collections.Generic;
using System.Drawing;
using System.Linq;
using System.Windows.Forms;

namespace KAVEZO
{
    public class Form1 : Form
    {
        List<Kavek> kavek;
        bool toltes = false;

        Color hatter = Color.FromArgb(250, 222, 236);
        Color gombSzin = Color.FromArgb(244, 190, 218);
        Color krem = Color.FromArgb(255, 250, 236);
        Color szoveg = Color.FromArgb(110, 40, 80);
        Color sotet = Color.FromArgb(60, 30, 50);

        TextBox keresesBox;
        ComboBox tipusBox;
        ListBox lista;
        TextBox reszletekBox;
        NumericUpDown arBox;

        internal Form1(List<Kavek> kavek)
        {
            this.kavek = kavek;

            Text = "♥ - Kávézó nyilvántartás";
            ClientSize = new Size(1000, 540);
            FormBorderStyle = FormBorderStyle.FixedSingle;
            MaximizeBox = false;
            StartPosition = FormStartPosition.CenterScreen;
            BackColor = hatter;
            Font = new Font("Courier New", 10, FontStyle.Bold);
            ForeColor = szoveg;

            Cimke("Keresés:", 15, 18);
            keresesBox = new TextBox();
            keresesBox.Location = new Point(100, 14);
            keresesBox.Width = 250;
            keresesBox.BackColor = krem;
            keresesBox.ForeColor = szoveg;
            Controls.Add(keresesBox);

            Cimke("Típus:", 375, 18);
            tipusBox = new ComboBox();
            tipusBox.Location = new Point(445, 14);
            tipusBox.Width = 200;
            tipusBox.DropDownStyle = ComboBoxStyle.DropDownList;
            tipusBox.BackColor = krem;
            tipusBox.ForeColor = szoveg;
            Controls.Add(tipusBox);

            Button alapGomb = Gomb("Alaphelyzet", 665, 11, 130, 28);

            lista = new ListBox();
            lista.Location = new Point(15, 55);
            lista.Size = new Size(640, 465);
            lista.BackColor = krem;
            lista.ForeColor = szoveg;
            lista.Font = new Font("Courier New", 11, FontStyle.Regular);
            Controls.Add(lista);

            reszletekBox = new TextBox();
            reszletekBox.Location = new Point(670, 55);
            reszletekBox.Size = new Size(315, 290);
            reszletekBox.Multiline = true;
            reszletekBox.ReadOnly = true;
            reszletekBox.ScrollBars = ScrollBars.Vertical;
            reszletekBox.BackColor = krem;
            reszletekBox.ForeColor = szoveg;
            reszletekBox.Font = new Font("Courier New", 10, FontStyle.Regular);
            Controls.Add(reszletekBox);

            Cimke("Új ár (Ft):", 670, 362);
            arBox = new NumericUpDown();
            arBox.Location = new Point(790, 358);
            arBox.Width = 90;
            arBox.Minimum = 1;
            arBox.Maximum = 100000;
            arBox.Increment = 50;
            arBox.Value = 1000;
            arBox.BackColor = krem;
            arBox.ForeColor = szoveg;
            Controls.Add(arBox);
            Button arGomb = Gomb("Módosít", 890, 354, 95, 30);

            Button ujGomb = Gomb("Új kávé", 670, 400, 315, 34);
            Button torlesGomb = Gomb("Törlés", 670, 442, 315, 34);
            Button statGomb = Gomb("Statisztika", 670, 484, 315, 34);

            TipusokFrissit();
            ListaFrissit(null);

            keresesBox.TextChanged += (s, e) => { if (!toltes) ListaFrissit(lista.SelectedItem as Kavek); };
            tipusBox.SelectedIndexChanged += (s, e) => { if (!toltes) ListaFrissit(lista.SelectedItem as Kavek); };
            lista.SelectedIndexChanged += (s, e) => { if (!toltes) Reszletek(); };
            alapGomb.Click += (s, e) =>
            {
                keresesBox.Text = "";
                tipusBox.SelectedIndex = 0;
            };
            arGomb.Click += (s, e) => ArModositas();
            ujGomb.Click += (s, e) => UjKave();
            torlesGomb.Click += (s, e) => Torles();
            statGomb.Click += (s, e) => Statisztika();
        }

        void Cimke(string felirat, int x, int y)
        {
            Label cimke = new Label();
            cimke.Text = felirat;
            cimke.Location = new Point(x, y);
            cimke.AutoSize = true;
            Controls.Add(cimke);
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

        void TipusokFrissit()
        {
            string regi = "Összes";
            if (tipusBox.SelectedItem != null)
            {
                regi = tipusBox.SelectedItem.ToString();
            }

            toltes = true;
            tipusBox.Items.Clear();
            tipusBox.Items.Add("Összes");
            foreach (var tipus in kavek.Select(k => k.tipus).Distinct().OrderBy(t => t))
            {
                tipusBox.Items.Add(tipus);
            }
            int hely = tipusBox.Items.IndexOf(regi);
            if (hely < 0)
            {
                hely = 0;
            }
            tipusBox.SelectedIndex = hely;
            toltes = false;
        }

        void ListaFrissit(Kavek megtart)
        {
            toltes = true;
            lista.Items.Clear();

            string keres = keresesBox.Text.Trim().ToUpper();
            string bekertTipus = tipusBox.SelectedItem.ToString();

            foreach (var kave in kavek)
            {
                if (bekertTipus != "Összes" && kave.tipus != bekertTipus)
                {
                    continue;
                }
                if (keres != "" && !(kave.nev.ToUpper().Contains(keres) ||
                                     kave.eredet.ToUpper().Contains(keres) ||
                                     kave.izjegyek.Any(i => i.ToUpper().Contains(keres))))
                {
                    continue;
                }
                lista.Items.Add(kave);
            }

            if (lista.Items.Count > 0)
            {
                if (megtart != null && lista.Items.Contains(megtart))
                {
                    lista.SelectedItem = megtart;
                }
                else
                {
                    lista.SelectedIndex = 0;
                }
            }

            toltes = false;
            Reszletek();
        }

        string Skala(int ertek)
        {
            return new string('#', ertek) + new string('.', 5 - ertek) + $" ({ertek}/5)";
        }

        void Reszletek()
        {
            Kavek kave = lista.SelectedItem as Kavek;
            if (kave == null)
            {
                reszletekBox.Text = "Nincs megjeleníthető kávé.";
                return;
            }

            string sorvege = Environment.NewLine;
            reszletekBox.Text = kave.nev + sorvege + sorvege +
                                $"Típus: {kave.tipus}" + sorvege +
                                $"Eredet: {kave.eredet}" + sorvege +
                                $"Pörkölés: {kave.porkoles}" + sorvege + sorvege +
                                $"Intenzitás: {Skala(kave.intenzitas)}" + sorvege +
                                $"Savasság:   {Skala(kave.savassag)}" + sorvege +
                                $"Édesség:    {Skala(kave.edesseg)}" + sorvege +
                                $"Keserűség:  {Skala(kave.keseruseg)}" + sorvege + sorvege +
                                $"Ízjegyek: {string.Join(", ", kave.izjegyek)}" + sorvege +
                                $"Ár: {kave.ar} Ft" + sorvege +
                                (kave.tejes == 1 ? "tejes" : "tej nélkül") + ", " +
                                (kave.koffeinmentes == 1 ? "koffeinmentes" : "koffeines") + ", " +
                                (kave.elerheto == 1 ? "elérhető" : "nem elérhető");

            arBox.Value = Math.Min(Math.Max(kave.ar, 1), 100000);
        }

        void ArModositas()
        {
            Kavek kave = lista.SelectedItem as Kavek;
            if (kave == null)
            {
                MessageBox.Show("Előbb válassz ki egy kávét!", "Figyelem");
                return;
            }

            kave.ArModositas((int)arBox.Value);
            ListaFrissit(kave);
        }

        void UjKave()
        {
            UjKaveForm ablak = new UjKaveForm(kavek.Select(k => k.tipus).Distinct().OrderBy(t => t).ToArray());
            if (ablak.ShowDialog() == DialogResult.OK)
            {
                Kavek uj = new Kavek(ablak.sor);
                kavek.Add(uj);
                TipusokFrissit();
                ListaFrissit(uj);
            }
        }

        void Torles()
        {
            Kavek kave = lista.SelectedItem as Kavek;
            if (kave == null)
            {
                MessageBox.Show("Előbb válassz ki egy kávét!", "Figyelem");
                return;
            }

            if (MessageBox.Show($"Biztosan törlöd: {kave.nev}?", "Törlés", MessageBoxButtons.YesNo) == DialogResult.Yes)
            {
                kavek.Remove(kave);
                TipusokFrissit();
                ListaFrissit(null);
            }
        }

        void Statisztika()
        {
            if (kavek.Count == 0)
            {
                MessageBox.Show("Nincs adat.", "Statisztika");
                return;
            }

            string sorvege = Environment.NewLine;
            var legdragabb = kavek.OrderByDescending(k => k.ar).First();
            var legolcsobb = kavek.OrderBy(k => k.ar).First();

            string kiir = $"Kávék száma: {kavek.Count}" + sorvege +
                          $"Elérhető kávék: {kavek.Count(k => k.elerheto == 1)}" + sorvege +
                          $"Koffeinmentes kávék: {kavek.Count(k => k.koffeinmentes == 1)}" + sorvege +
                          $"Tejes kávék: {kavek.Count(k => k.tejes == 1)}" + sorvege +
                          $"Átlagár: {kavek.Average(k => k.ar):F0} Ft" + sorvege +
                          $"Átlagos intenzitás: {kavek.Average(k => k.intenzitas):F1}" + sorvege +
                          $"Legdrágább: {legdragabb.nev} ({legdragabb.ar} Ft)" + sorvege +
                          $"Legolcsóbb: {legolcsobb.nev} ({legolcsobb.ar} Ft)" + sorvege + sorvege +
                          "Típusonként:" + sorvege;

            foreach (var tipus in kavek.Select(k => k.tipus).Distinct())
            {
                var csoport = kavek.Where(k => k.tipus == tipus).ToList();
                kiir += $"{tipus}: {csoport.Count} db, átlagár: {csoport.Average(k => k.ar):F0} Ft" + sorvege;
            }

            Dictionary<string, int> izDarab = new Dictionary<string, int>();
            foreach (var kave in kavek)
            {
                foreach (var izjegy in kave.izjegyek)
                {
                    string kulcs = izjegy.ToLower();
                    if (!izDarab.ContainsKey(kulcs))
                    {
                        izDarab[kulcs] = 0;
                    }
                    izDarab[kulcs]++;
                }
            }

            kiir += sorvege + "Leggyakoribb ízjegyek:" + sorvege;
            foreach (var par in izDarab.OrderByDescending(x => x.Value).ThenBy(x => x.Key).Take(5))
            {
                kiir += $"{par.Key}: {par.Value}x" + sorvege;
            }

            MessageBox.Show(kiir, "Statisztika");
        }
    }
}
