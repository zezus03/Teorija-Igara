using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using static System.Windows.Forms.VisualStyles.VisualStyleElement;

namespace pr
{
    public partial class Kolicina : Form
    {
        private List<(int Broj, int Duzina)> sipke;
        public Kolicina(List<(int, int)> pocetneSipke)
        {
            InitializeComponent();
            sipke = pocetneSipke;
            PrikaziPodatke();
        }
        private void PrikaziPodatke()
        {
            listBox1.Items.Clear();
            foreach (var podatak in sipke)
            {
                listBox1.Items.Add($"{podatak.Broj} sipki od {podatak.Duzina}m");
            }
        }
        private void OsveziListu()
        {
            listBoxSipke.Items.Clear();
            foreach (var sipka in sipke)
            {
                listBoxSipke.Items.Add($"{sipka.Broj} sipki od {sipka.Duzina}m");
            }
        }


        private void buttonPotvrda_Click(object sender, EventArgs e)
        {

            if (int.TryParse(textBoxBrojSipki.Text, out int broj) && broj > 0 &&
                int.TryParse(textBoxDuzinaSipki.Text, out int duzina) && duzina > 0)
            {
                bool postoji = false;


                for (int i = 0; i < listBoxSipke.Items.Count; i++) //trazimo istu duzinu
                {
                    string item = listBoxSipke.Items[i].ToString();
                    if (item.Contains($"sipki od {duzina}m"))
                    {

                        string[] delovi = item.Split(' ');
                        int trenutniBroj = int.Parse(delovi[0]); //parsiranje


                        listBoxSipke.Items[i] = $"{trenutniBroj + broj} sipki od {duzina}m";
                        postoji = true;
                        break;
                    }
                }


                if (!postoji)
                {
                    listBoxSipke.Items.Add($"{broj} sipki od {duzina}m");
                }


                textBoxBrojSipki.Clear();
                textBoxDuzinaSipki.Clear();
            }
            else
            {
                MessageBox.Show("Unesite ispravne vrednosti!", "Greska", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
        }



        private void buttonIseci_Click(object sender, EventArgs e)
        {
            listBoxRezultat.Visible = true;


            List<int> trazeniDelovi = new List<int>();
            foreach (var item in listBoxSipke.Items)
            {
                string[] delovi = item.ToString().Split(' ');
                int broj = int.Parse(delovi[0]);
                int duzina = int.Parse(delovi[3].Replace("m", ""));
                for (int i = 0; i < broj; i++)
                    trazeniDelovi.Add(duzina);
            }

            trazeniDelovi.Sort((a, b) => b.CompareTo(a));


            List<int> dostupneSipke = new List<int>();
            foreach (var item in listBox1.Items)
            {
                string[] delovi = item.ToString().Split(' ');
                int broj = int.Parse(delovi[0]);
                int duzina = int.Parse(delovi[3].Replace("m", ""));
                for (int i = 0; i < broj; i++)
                    dostupneSipke.Add(duzina);
            }


            dostupneSipke.Sort((a, b) => b.CompareTo(a));


            Dictionary<int, List<int>> iseceneSipke = new Dictionary<int, List<int>>();
            List<int> otpad = new List<int>();


            foreach (int duzina in trazeniDelovi)
            {
                bool iseceno = false;
                for (int i = 0; i < dostupneSipke.Count; i++)
                {
                    if (dostupneSipke[i] >= duzina)
                    {

                        if (!iseceneSipke.ContainsKey(dostupneSipke[i]))
                            iseceneSipke[dostupneSipke[i]] = new List<int>();


                        iseceneSipke[dostupneSipke[i]].Add(duzina);
                        dostupneSipke[i] -= duzina;
                        iseceno = true;
                        break;
                    }
                }

                if (!iseceno)
                {
                    MessageBox.Show($"Nema dovoljno velike sipke za {duzina}m!", "Greska", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return; 
                }
            }


            listBoxRezultat.Items.Clear();

          
            List<int> preostaleSipke = dostupneSipke.Where(s => s > 0).ToList();

           
            if (preostaleSipke.Count > 0)
            {
                listBoxRezultat.Items.Add("Preostale sipke:");
                foreach (var duzina in preostaleSipke)
                {
                    listBoxRezultat.Items.Add($"{duzina}m");
                }
            }
            else
            {
                listBoxRezultat.Items.Add("Nema preostalih sipki.");
            }
            listBoxRezultat.Items.Add($"Ukupna duzina preostalih sipki je: {preostaleSipke.Sum()}m");

            listBox1.Items.Clear();

           
            var grupisaneSipke = preostaleSipke
                .GroupBy(s => s)
                .Select(g => new { Duzina = g.Key, Broj = g.Count() });

            foreach (var grupa in grupisaneSipke)
            {
                listBox1.Items.Add($"{grupa.Broj} sipki od {grupa.Duzina}m");
            }

            
            panelCrtanje.Invalidate();

        }

        private void panelCrtanje_Paint(object sender, PaintEventArgs e)
        {
           
            e.Graphics.Clear(this.BackColor);
            CrtajIzListBoxa(listBox1, e.Graphics);
        }

        private void CrtajIzListBoxa(ListBox lb, Graphics g)
        {
            int x = 10;
            int y = 10;
            int visina = 20;
            int razmak = 10;

            foreach (var item in lb.Items)
            {
                string tekst = item.ToString();
                string[] delovi = tekst.Split(' ');

                if (delovi.Length >= 4)
                {
                    if (int.TryParse(delovi[0], out int broj) &&
                        int.TryParse(delovi[3].Replace("m", ""), out int duzina))
                    {
                      
                        int sirina = duzina * 25; 

                        for (int i = 0; i < broj; i++)
                        {
                           
                            g.FillRectangle(Brushes.Green, x, y, sirina, visina);
                            g.DrawRectangle(Pens.Black, x, y, sirina, visina);
                            g.DrawString($"{duzina}m", this.Font, Brushes.White, x + 5, y + 2);

                            y += visina + razmak;
                        }
                    }
                }
            }
        }
    }
}