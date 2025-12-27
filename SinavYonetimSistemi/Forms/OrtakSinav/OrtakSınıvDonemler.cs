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
    public partial class OrtakSınıvDonemler : Form
    {
        public OrtakSınıvDonemler()
        {
            InitializeComponent();
        }

        public string Sınav = "";
        private void button2_Click(object sender, EventArgs e)
        {
            this.Close();
        }
        private void button1_Click(object sender, EventArgs e)
        {
            if (comboBox1.Text!="" && (radioButton1.Checked==true || radioButton2.Checked == true || radioButton3.Checked == true || radioButton4.Checked == true))
            {
                panel1.Controls.Clear();
                OrtakSinavlar fr = new OrtakSinavlar();
                fr.TopLevel = false;
                fr.donemid = comboBox1.SelectedValue.ToString();
                fr.Sınav = Sınav;
                panel1.Controls.Add(fr);
                fr.Show();
                fr.Dock = DockStyle.Fill;
                fr.BringToFront();

            }
            else
            {
                MessageBox.Show("Sınav Dönemi Seçin");
            }

        }

        private void DonemlerOrtakSınıv_Load(object sender, EventArgs e)
        {
            SQLKod SQl = new SQLKod();
            this.FormBorderStyle = FormBorderStyle.FixedSingle;

            comboBox1.DataSource = SQl.TabloOlustur("select * from tbl_DonemOS", SQl.baglanti());
            comboBox1.DisplayMember = "Donemler";
            comboBox1.ValueMember = "id";
        }

        private void radioButton_CheckedChanged(object sender, EventArgs e)
        {
            if (((RadioButton)sender).Checked == true)
            {
                Sınav = ((RadioButton)sender).Tag.ToString();
            }
        }
    }
}
