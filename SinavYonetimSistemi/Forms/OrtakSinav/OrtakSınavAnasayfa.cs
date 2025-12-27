using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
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
    public partial class OrtakSınavAnasayfa : Form
    {
        private readonly SorumlulukSınavı_Deneme2.Core.Interfaces.IDatabaseService _databaseService;

        public OrtakSınavAnasayfa() : this(SorumlulukSınavı_Deneme2.Core.ServiceContainer.Resolve<SorumlulukSınavı_Deneme2.Core.Interfaces.IDatabaseService>())
        {
        }

        public OrtakSınavAnasayfa(SorumlulukSınavı_Deneme2.Core.Interfaces.IDatabaseService databaseService)
        {
            InitializeComponent();
            _databaseService = databaseService;
        }
        public void Kontrol()
        {
            //if (File.Exists("DT_SorumlulukS.mdb"))
            //{
            //    label4.Text = "✓";
            //    label4.ForeColor = Color.Green;
            //    foreach (Control item in this.Controls)
            //    {
            //        item.Enabled = true;
            //    }

            //}
            //else
            //{
            //    label4.Text = "X";
            //    label4.ForeColor = Color.Red;
            //    foreach (Control item in this.Controls)
            //    {
            //        item.Enabled = true;
            //    }
            //    linkLabel1.Enabled = true;
            //    label4.Enabled = false;
            //}
            //label4.Enabled = false;
        }

        private void btn_Veri_Click(object sender, EventArgs e)
        {
            frm_Veriler fr = new frm_Veriler();
            fr.veri = ((Button)sender).Tag.ToString();
            fr.ShowDialog();
        }


        private void btn_SSG_Click_1(object sender, EventArgs e)
        {
            OrtakSınavPDF fr = new OrtakSınavPDF();
            fr.ShowDialog();
        }

        private void btn_Sinav_Click_1(object sender, EventArgs e)
        {
            OrtakSınıvDonemler fr = new OrtakSınıvDonemler();
            
            fr.ShowDialog();
        }

        private void OrtakSınavAnasayfa_FormClosing(object sender, FormClosingEventArgs e)
        {
            Environment.Exit(1);
        }

        private void OrtakSınavAnasayfa_Load(object sender, EventArgs e)
        {
            toolTip1.SetToolTip(this.label5, "Müdür değiştirmek için tıklayın");
            this.FormBorderStyle = FormBorderStyle.FixedSingle;
            Kontrol();
            
            var results = from myRow in _databaseService.ExecuteQuery("select * from tbl_Mudur").AsEnumerable()
                          select myRow;
            foreach (var item in results)
            {
                label5.Text = "Müdür: " + item[1].ToString();
            }
        }
        
        private void label6_Click(object sender, EventArgs e)
        {
            AnaSayfa fr = new AnaSayfa();
            fr.Show();
            this.Hide();
        }

        private void label5_Click_1(object sender, EventArgs e)
        {
            frm_Mudur fr = new frm_Mudur();
            fr.ShowDialog(); // Bu yöntem için ShowDialog() mutlak gerekliliktir.

            string kapama = fr.kapama;

            if (kapama == "+")
            {
                var results = from myRow in _databaseService.ExecuteQuery("select * from tbl_Mudur").AsEnumerable()
                              select myRow;
                foreach (var item in results)
                {
                    label5.Text = "Müdür: " + item[1].ToString();

                }
            }
        }
    }
}
