using System;
using System.Collections;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Data.OleDb;
using System.Drawing;
using System.Globalization;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace SorumlulukSınavı_Deneme2
{
    public partial class OrtakSınavPDF : Form
    {
        public OrtakSınavPDF()
        {
            InitializeComponent();
        }
        SQLKod SQL = new SQLKod();
        OleDbConnection baglanti = new OleDbConnection();
        OleDbCommand komut;
        OleDbDataReader oku;

        public void tablo()
        {

            dataGridView1.DataSource = SQL.TabloOlustur("select tbl_OrtakSinav.id,tbl_Ders.dersler,Tarih,saat,sınıf from (tbl_OrtakSinav inner join tbl_ogretmen on tbl_ogretmen.id= tbl_OrtakSinav.komisyon)  inner join tbl_Ders on tbl_Ders.id= tbl_OrtakSinav.ders where Donem=" + comboBox1.SelectedValue + " and Ders_Donem='" + Sınav + "'", SQL.baglanti());
            dataGridView1.Columns["id"].Visible = false;
        }
        private void OrtakSınavPDF_Load(object sender, EventArgs e)
        {
            comboBox1.DataSource = SQL.TabloOlustur("select * from tbl_DonemOs", SQL.baglanti());
            comboBox1.DisplayMember = "Donemler";
            comboBox1.ValueMember = "id";
            tablo();
        }
        string Sınav;
        private void radioButton4_CheckedChanged(object sender, EventArgs e)
        {
            if (((RadioButton)sender).Checked == true)
            {
                Sınav = ((RadioButton)sender).Tag.ToString();
            }
            tablo();
        }

        private void comboBox1_SelectedIndexChanged(object sender, EventArgs e)
        {
            try
            {
                tablo();
            }
            catch { }

        }

        public void ogrenci()
        {
            OrtakSinavOgrenci pdfogrnc = new OrtakSinavOgrenci();
            baglanti = SQL.baglanti();
            baglanti.Open();


            string Tarih = SQL.Bul(SQL.TabloOlustur("select tarih from tbl_OrtakSinav  where Donem=" + comboBox1.SelectedValue + " and Ders_Donem='" + Sınav + "' order by tarih ASC", SQL.baglanti()), "tarih").ToString().Split(' ')[0];

            string renk = "#BDBDBD";
            bool renkD = true;

            string html = "" + pdfogrnc.ilk() + pdfogrnc.baslık(comboBox1.Text.Split('-')[0] + "-" + comboBox1.Text.Split('-')[1], Sınav) + pdfogrnc.TablaB();

            var results = from myRow in SQL.TabloOlustur("select tbl_OrtakSinav.id,tbl_Ders.dersler,Tarih,saat,sınıf from (tbl_OrtakSinav inner join tbl_ogretmen on tbl_ogretmen.id= tbl_OrtakSinav.komisyon) inner join tbl_Ders on tbl_Ders.id= tbl_OrtakSinav.ders  where Donem=" + comboBox1.SelectedValue + " and Ders_Donem='" + Sınav + "' order by tarih ASC ,Saat DESC", baglanti).AsEnumerable()
                          select myRow;
            int siralama = 0;

            foreach (var Sinav in results)
            {
                if (Tarih != Sinav[2].ToString().Split(' ')[0])
                {
                    Tarih = Sinav[2].ToString().Split(' ')[0];
                    if (renkD == true)
                    {
                        renkD = false;
                        renk = "#fff";
                    }
                    else
                    {
                        renkD = true;
                        renk = "#BDBDBD";
                    }
                }

                siralama++;

                
  
                string Tgun= CultureInfo.GetCultureInfo("tr-TR").DateTimeFormat.DayNames[(int)DateTime.Parse(Sinav[2].ToString(), CultureInfo.GetCultureInfo("tr-TR")).DayOfWeek];
                
                html += pdfogrnc.Tablo(siralama.ToString(), Sinav[1].ToString(), Sinav[4].ToString(), Sinav[2].ToString().Split(' ')[0] +" "+ Tgun, Sinav[3].ToString(), renk);
            }




            html += pdfogrnc.son(SQL.Bul(SQL.TabloOlustur("select Mudur from tbl_Mudur ", baglanti), "Mudur"));
            html = html.Replace("\t", "");
            html = html.Replace("{Now}", DateTime.Now.ToString());
            var htmlToPdf = new NReco.PdfGenerator.HtmlToPdfConverter();
            htmlToPdf.GeneratePdf(html, null, "OrtakSinavOgrenci.pdf");

            MessageBox.Show("Çıktı Alındı");
            baglanti.Close();
        }

        public void ogretmenK()
        {
            OrtakSinavOgretmenKomisyon pdfogrnc = new OrtakSinavOgretmenKomisyon();
            baglanti = SQL.baglanti();
            baglanti.Open();

            string Tarih = SQL.Bul(SQL.TabloOlustur("select tarih from tbl_OrtakSinav  where Donem=" + comboBox1.SelectedValue + " and Ders_Donem='" + Sınav + "' order by tarih ASC", SQL.baglanti()), "tarih").ToString().Split(' ')[0];

            string renk = "#BDBDBD";
            bool renkD = true;

            string html = "" + pdfogrnc.ilk() + pdfogrnc.baslık(comboBox1.Text.Split('-')[0] + "-" + comboBox1.Text.Split('-')[1], Sınav) + pdfogrnc.TablaB();

            var results = from myRow in SQL.TabloOlustur("select tbl_OrtakSinav.id,tbl_Ders.dersler,Tarih,saat,sınıf,tbl_ogretmen.İsim_Soyisim from (tbl_OrtakSinav inner join tbl_ogretmen on tbl_ogretmen.id= tbl_OrtakSinav.komisyon) inner join tbl_Ders on tbl_Ders.id= tbl_OrtakSinav.ders  where Donem=" + comboBox1.SelectedValue + " and Ders_Donem='" + Sınav + "' order by tarih ASC  ,Saat DESC", baglanti).AsEnumerable()
                          select myRow;
            int siralama = 0;

            foreach (var Sinav in results)
            {
                if (Tarih != Sinav[2].ToString().Split(' ')[0])
                {
                    Tarih = Sinav[2].ToString().Split(' ')[0];
                    if (renkD == true)
                    {
                        renkD = false;
                        renk = "#fff";
                    }
                    else
                    {
                        renkD = true;
                        renk = "#BDBDBD";
                    }

                }
                siralama++;

                string Tgun = CultureInfo.GetCultureInfo("tr-TR").DateTimeFormat.DayNames[(int)DateTime.Parse(Sinav[2].ToString(), CultureInfo.GetCultureInfo("tr-TR")).DayOfWeek];

                html += pdfogrnc.Tablo(siralama.ToString(), Sinav[1].ToString(), Sinav[4].ToString(), Sinav[2].ToString().Split(' ')[0]+" "+ Tgun, Sinav[3].ToString(), Sinav[5].ToString(), renk);
            }




            html += pdfogrnc.son(SQL.Bul(SQL.TabloOlustur("select Mudur from tbl_Mudur ", baglanti), "Mudur"));
            html = html.Replace("\t", "");
            html = html.Replace("{Now}", DateTime.Now.ToString());
            var htmlToPdf = new NReco.PdfGenerator.HtmlToPdfConverter();
            htmlToPdf.GeneratePdf(html, null, "OrtakSinavOgretmenKomisyon.pdf");

            MessageBox.Show("Çıktı Alındı");
            baglanti.Close();
        }

        public void ogretmenG()
        {
            OrtakSinavOgretmenGozetmen pdfogrt = new OrtakSinavOgretmenGozetmen();
            baglanti = SQL.baglanti();
            baglanti.Open();

            string Tarih = SQL.Bul(SQL.TabloOlustur("select tarih from tbl_OrtakSinav  where Donem=" + comboBox1.SelectedValue + " and Ders_Donem='" + Sınav + "' order by tarih ASC", SQL.baglanti()), "tarih").ToString().Split(' ')[0];

            string renk = "#BDBDBD";
            bool renkD = true;

            string html = "" + pdfogrt.ilk() + pdfogrt.baslık(comboBox1.Text.Split('-')[0] + "-" + comboBox1.Text.Split('-')[1], Sınav) + pdfogrt.tabloB();

            var results = from myRow in SQL.TabloOlustur("select tbl_OrtakSinav.id,tbl_Ders.dersler,Tarih,saat,sınıf,tbl_Ogretmen.İsim_Soyisim from (tbl_OrtakSinav inner join tbl_ogretmen on tbl_ogretmen.id= tbl_OrtakSinav.komisyon) inner join tbl_Ders on tbl_Ders.id= tbl_OrtakSinav.ders  where Donem=" + comboBox1.SelectedValue + " and Ders_Donem='" + Sınav + "' order by tarih ASC  ,Saat DESC", baglanti).AsEnumerable()
                          select myRow;
            int siralama = 0;
            
            foreach (var Sinav in results)
            {
                if (Tarih != Sinav[2].ToString().Split(' ')[0])
                {
                    Tarih = Sinav[2].ToString().Split(' ')[0];
                    if (renkD == true)
                    {
                        renkD = false;
                        renk = "#fff";
                    }
                    else
                    {
                        renkD = true;
                        renk ="#BDBDBD";
                    }

                }

                string cnt = SQL.Bul(SQL.TabloOlustur("select count(*) as sayi from tbl_OrtakSinavAtama  where OrtakSinav_id=" + Sinav[0].ToString() + " ", SQL.baglanti()), "sayi").ToString();
                
                

                //if (cnt == "0")
                //{
                //    string Tgun = CultureInfo.GetCultureInfo("tr-TR").DateTimeFormat.DayNames[(int)DateTime.Parse(Sinav[2].ToString(), CultureInfo.GetCultureInfo("tr-TR")).DayOfWeek];
                //
                //    html += pdfogrt.tabloilk(siralama.ToString(), Sinav[1].ToString(), Sinav[2].ToString().Split(' ')[0]+" "+ Tgun, Sinav[3].ToString(), Sinav[5].ToString(), "0", "", "", renk);
                //
                //}

                if (cnt != "0")
                {
                    siralama++;

                    bool ilk = true;
                    string ilkgozetmen = SQL.Bul(SQL.TabloOlustur("select tbl_ogretmen.İsim_Soyisim from tbl_OrtakSinavAtama inner join tbl_ogretmen on tbl_ogretmen.id= tbl_OrtakSinavAtama.Gozetmen  where OrtakSinav_id=" + Sinav[0].ToString() + "", SQL.baglanti()), "İsim_Soyisim");
                    string ilkSınıf = SQL.Bul(SQL.TabloOlustur("select Sınıf +'-'+Sube as sınıflar from tbl_OrtakSinavAtama inner join tbl_Sınıf on tbl_Sınıf.id =tbl_OrtakSinavAtama.Sınıf_id  where OrtakSinav_id=" + Sinav[0].ToString() + "", SQL.baglanti()), "sınıflar");

                    string Tgun = CultureInfo.GetCultureInfo("tr-TR").DateTimeFormat.DayNames[(int)DateTime.Parse(Sinav[2].ToString(), CultureInfo.GetCultureInfo("tr-TR")).DayOfWeek];

                    html += pdfogrt.tabloilk(siralama.ToString(), Sinav[1].ToString(), Sinav[2].ToString().Split(' ')[0] +" "+Tgun, Sinav[3].ToString(), Sinav[5].ToString(), cnt, ilkgozetmen, ilkSınıf, renk);

                    if (cnt!="1")
                    {
                        

                        var gozetmen = from myRow in SQL.TabloOlustur("select tbl_ogretmen.İsim_Soyisim,Sınıf +'-'+Sube as sınıflar from (tbl_OrtakSinavAtama inner join tbl_ogretmen on tbl_ogretmen.id= tbl_OrtakSinavAtama.Gozetmen) inner join tbl_Sınıf on tbl_Sınıf.id =tbl_OrtakSinavAtama.Sınıf_id  where OrtakSinav_id=" + Sinav[0].ToString() + "", baglanti).AsEnumerable()
                                       select myRow;
                        foreach (var gztm in gozetmen)
                        {
                            if (ilk==false)
                            {
                                html += pdfogrt.tabloSon(gztm[0].ToString(), gztm[1].ToString(), renk);
                                
                            }
                            ilk = false;

                        }

                    }

                }

            }




            html += pdfogrt.son(SQL.Bul(SQL.TabloOlustur("select Mudur from tbl_Mudur ", baglanti), "Mudur"));
            html = html.Replace("\t", "");
            html = html.Replace("{Now}", DateTime.Now.ToString());
            var htmlToPdf = new NReco.PdfGenerator.HtmlToPdfConverter();
            htmlToPdf.GeneratePdf(html, null, "OrtakSinavOgretmenGözetmen.pdf");

            MessageBox.Show("Çıktı Alındı");
            baglanti.Close();
        }

        private void button1_Click(object sender, EventArgs e)
        {
            switch (pdfler)
            {
                case "ogr": ogrenci(); break;
                case "ogtK": ogretmenK(); break;
                case "ogtG": ogretmenG(); break;
            }

        }

        string pdfler = "";
        private void pdf(object sender, EventArgs e)
        {
            if (((RadioButton)sender).Checked == true)
            {
                pdfler = ((RadioButton)sender).Tag.ToString();
            }

        }

        private void button2_Click(object sender, EventArgs e)
        {
 
            if ((radioButton1.Checked == true || radioButton2.Checked == true || radioButton3.Checked == true || radioButton4.Checked == true) && (rbOgrenci.Checked == true || rbOgretmenK.Checked == true || rbOgretmenG.Checked == true))
            {
                comboBox1.Visible = false;
                button1.Visible = false;
                panel1.Visible = false;
                button2.Visible = false;
                button3.Visible = true;
                panel2.Visible = false;
                dataGridView1.Visible = false;
                this.WindowState = FormWindowState.Maximized;
                this.ControlBox = false;
                axAcroPDF1.Visible = true;
                axAcroPDF1.Dock= DockStyle.Fill; 
                switch (pdfler)
                {
                    case "ogr": axAcroPDF1.LoadFile("OrtakSinavOgrenci.pdf"); break;
                    case "ogtK": axAcroPDF1.LoadFile("OrtakSinavOgretmenKomisyon.pdf"); break;
                    case "ogtG": axAcroPDF1.LoadFile("OrtakSinavOgretmenGözetmen.pdf"); break;
                    default:
                        break;
                }
            }

            
        }

        private void button3_Click(object sender, EventArgs e)
        {
            comboBox1.Visible = true;
            button1.Visible = true;
            panel1.Visible = true;
            button2.Visible = true;
            button3.Visible = false;
            panel2.Visible = true;
            dataGridView1.Visible = true;
            this.WindowState = FormWindowState.Normal;
            this.ControlBox = true;
            axAcroPDF1.Visible = false;
            axAcroPDF1.Dock = DockStyle.None;
        }
    }
}
