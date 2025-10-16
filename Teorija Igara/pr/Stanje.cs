using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace pr
{
    public partial class Stanje : Form
    {

        private List<(int Broj, int Duzina)> sipke; 
        public Stanje(List<(int Broj, int Duzina)> pocetneSipke)
        {
            InitializeComponent();
            sipke = new List<(int Broj, int Duzina)>(pocetneSipke);
            OsveziListu();
          

        }

        private void OsveziListu()
        {
            listBoxSipke.Items.Clear();
            foreach (var sipka in sipke)
            {
                listBoxSipke.Items.Add($"{sipka.Broj} sipki od {sipka.Duzina}m");
            }
        }
        private void button1_Click(object sender, EventArgs e)
        {
         

            
            using (IzmeniDodaj id = new IzmeniDodaj())
            {
                if (id.ShowDialog() == DialogResult.OK)
                {
                    bool postoji = false;

                    
                    for (int i = 0; i < sipke.Count; i++)
                    {
                        if (sipke[i].Item2 == id.DuzinaSipki) 
                        {
                           
                            sipke[i] = (sipke[i].Item1 + id.BrojSipki, sipke[i].Item2);
                            postoji = true;
                            break;
                        }
                    }

                    
                    if (!postoji)
                    {
                        sipke.Add((id.BrojSipki, id.DuzinaSipki));
                    }

                    
                    OsveziListu();
                }
            }
        }

        private void buttonZavrsi_Click(object sender, EventArgs e)
        {
            List<(int Broj, int Duzina)> podaci = new List<(int, int)>();

           
            foreach (var item in listBoxSipke.Items)
            {
                string[] delovi = item.ToString().Split(' ');

               
                int broj = int.Parse(delovi[0]); 
                int duzina = int.Parse(delovi[3].Replace("m", "")); 

                podaci.Add((broj, duzina)); 
            }

           
            Kolicina form2 = new Kolicina(podaci);
            form2.Show();
        }
    }
}
