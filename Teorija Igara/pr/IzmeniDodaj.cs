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
    public partial class IzmeniDodaj : Form
    {
        public int BrojSipki { get; private set; } 
        public int DuzinaSipki { get; private set; } 
        public IzmeniDodaj()
        {
            InitializeComponent();
        }

        private void buttonPotvrda_Click(object sender, EventArgs e)
        {
            if (int.TryParse(textBoxBrojSipki.Text, out int broj) && broj > 0 &&
           int.TryParse(textBoxDuzinaSipki.Text, out int duzina) && duzina > 0)
            {
                BrojSipki = broj;
                DuzinaSipki = duzina;
                DialogResult = DialogResult.OK;
                Close();
            }
            else
            {
                MessageBox.Show("Unesite validne vrednosti za broj i duzinu sipki.", "Greska", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
        }
    }
}
