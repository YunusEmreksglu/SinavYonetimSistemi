using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace SorumlulukSınavı_Deneme2
{
    public partial class Giriş : Form
    {
        public Giriş()
        {
            InitializeComponent();
        }

        private void button1_Click(object sender, EventArgs e)
        {
            AnaSayfa fr = new AnaSayfa();
            fr.Show();
            this.Hide();
        }

        private void button2_Click(object sender, EventArgs e)
        {

            OrtakSınavAnasayfa fr = new OrtakSınavAnasayfa();
            fr.Show();
            this.Hide();
        }
    }
}
