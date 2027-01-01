using System;
using System.Collections.Generic;
using System.IO;
using System.Windows.Forms;

namespace Egitestek_muse
{
    public partial class Form1 : Form
    {
        private List<Egitest> egitestek = new List<Egitest>();

        public Form1()
        {
            InitializeComponent();
        }

        private void Form1_Load(object sender, EventArgs e)
        {
            using (StreamReader sr = new StreamReader("egitestek.txt"))
            {
                sr.ReadLine(); // fejléc átugrása

                while (!sr.EndOfStream)
                {
                    string sor = sr.ReadLine()!;
                    egitestek.Add(new Egitest(sor));
                }
            }
            //Ez mind a 10 égitest nevét beteszi a ListBoxba, Merkúrtól Titánig.
            foreach (Egitest egitest in egitestek)
            {
                listBox1.Items.Add(egitest.Nev);
            }
        }

        private void listBox1_SelectedIndexChanged(object sender, EventArgs e)
        {
            int index = listBox1.SelectedIndex;
            if (index < 0) return;
            Egitest kivalasztott = egitestek[index];
            textBox1.Text = kivalasztott.Tipus;
            textBox2.Text = kivalasztott.Atmero.ToString();
            textBox3.Text = kivalasztott.HoldakSzama.ToString();
            if (kivalasztott.FelfedezesEve == 0) textBox4.Text = "0 (őkor óta ismert)";
            else textBox4.Text = kivalasztott.FelfedezesEve.ToString();
            // pictureBox1.Load(kivalasztott.KepUrl); //Awikipedia nem fogadja a kérést
        }

        private void KategoriSzamolasa()
        {
            int darab = 0;

            foreach (Egitest egitest in egitestek)
            {
                if (radioButton1.Checked && (egitest.Tipus == "Kőzetbolygó" || egitest.Tipus == "Hold")) darab++;
                if (radioButton2.Checked && (egitest.Tipus == "Gázóriás" || egitest.Tipus == "Jégóriás")) darab++;
            }
            textBox5.Text = darab.ToString();
        }

        public class Egitest
        {
            public string Nev { get; set; }
            public string Tipus { get; set; }
            public int Atmero { get; set; }
            public int HoldakSzama { get; set; }
            public int FelfedezesEve { get; set; }
            public string KepUrl { get; set; }

            public Egitest(string sor)
            {
                string[] adatok = sor.Split(':', 6);

                Nev = adatok[0];
                Tipus = adatok[1];
                Atmero = int.Parse(adatok[2]);
                HoldakSzama = int.Parse(adatok[3]);
                FelfedezesEve = int.Parse(adatok[4]);
                KepUrl = adatok[5];
            }
        }

        private void radioButton1_CheckedChanged(object sender, EventArgs e)
        {
            KategoriSzamolasa();
        }

        private void radioButton2_CheckedChanged(object sender, EventArgs e)
        {
            KategoriSzamolasa();
        }
    }
}