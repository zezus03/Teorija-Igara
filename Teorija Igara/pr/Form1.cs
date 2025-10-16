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
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }

        private void button1_Click(object sender, EventArgs e)
        {
            List<(int Broj, int Duzina)> sipke = new List<(int Broj, int Duzina)>
    {
       
    };

            Stanje stanje = new Stanje(sipke);
            stanje.Show();

        }

        private void button2_Click(object sender, EventArgs e)
        {
           List<(int Broj, int Duzina)> sipke = new List<(int Broj, int Duzina)>
            {

            };
            

            Kolicina kolicina = new Kolicina(sipke);
            kolicina.Show();
        }

       
    }
}
