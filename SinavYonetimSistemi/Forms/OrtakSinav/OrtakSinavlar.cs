using System;
using System.Collections;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Data.OleDb;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using System.Data.OleDb;

namespace SorumlulukSınavı_Deneme2
{
    public partial class OrtakSinavlar : Form
    {
        public OrtakSinavlar()
        {
            InitializeComponent();
        }
        SQLKod SQL = new SQLKod();
        OleDbCommand komut;
        OleDbDataReader oku;
        public string donemid;
        public string Sınav = "";
        ArrayList dersler = new ArrayList();
        int b = 0;

        public void TBL()
        {
            dataGridView1.DataSource = SQL.TabloOlustur("select tbl_OrtakSinav.id,tbl_Ders.dersler,Tarih,saat,İsim_Soyisim,Sınıf from (tbl_OrtakSinav inner join tbl_ogretmen on tbl_ogretmen.id= tbl_OrtakSinav.komisyon) inner join tbl_Ders on tbl_Ders.id = tbl_OrtakSinav.ders where Donem=" + donemid + " and Ders_Donem='" + Sınav + "'", SQL.baglanti());
            this.dataGridView1.Columns["id"].Visible = false;
            //this.dataGridView1.Columns["Sınıf"].Visible = false;
        }
        private void OrtakSinavlar_Load(object sender, EventArgs e)
        {
            b = 0;
            comboBox3.DataSource = SQL.TabloOlustur("select * from tbl_Ogretmen where tbl_Ogretmen.Durum=" + true + " ORDER BY İsim_Soyisim ASC ", SQL.baglanti());
            comboBox3.DisplayMember = "İsim_Soyisim";
            comboBox3.ValueMember = "id";
            
            comboBox1.DataSource = SQL.TabloOlustur("select * from tbl_Ders where Durum=" + true + " ORDER BY Dersler ASC ", SQL.baglanti());
            comboBox1.DisplayMember = "Dersler";
            comboBox1.ValueMember = "id";

            TBL();

            OleDbConnection baglanti = SQL.baglanti();
            baglanti.Open();
            
          
            baglanti.Close();
        }
        public string WHR;
        private void comboBox1_SelectedIndexChanged(object sender, EventArgs e)
        {}

        private void button1_Click(object sender, EventArgs e)
        {
            bool SNFI = true;
            bool kayit = true;
            b = 0;
           
            if (comboBox1.Text == "" || comboBox2.Text == "" || comboBox3.Text == "" || (checkBox1.Checked ==false && checkBox2.Checked == false && checkBox3.Checked == false && checkBox4.Checked == false && checkBox5.Checked == false))
            {
                MessageBox.Show("Boşlukları doldurun");
                kayit = false;
            }

            else if (Convert.ToInt32(SQL.Bul(SQL.TabloOlustur("select count(*) as sonuc from tbl_OrtakSinav where Komisyon =" + comboBox3.SelectedValue.ToString() + " and Donem=" + donemid + " and Ders_Donem='" + Sınav + "'", SQL.baglanti()), "sonuc")) >= 1)
            {
                MessageBox.Show("Bu Komisyon daha önce başka bir derse atanmış ");
                kayit = false;
            }
            else if (Convert.ToInt32(SQL.Bul(SQL.TabloOlustur("select count(*) as sonuc from tbl_OrtakSinav where Ders =" + comboBox1.SelectedValue + " and Donem=" + donemid + " and Ders_Donem='" + Sınav + "'", SQL.baglanti()), "sonuc")) >= 1)
            {
                
                foreach (string item in SQL.Bul(SQL.TabloOlustur("select Sınıf from tbl_OrtakSinav where Ders =" + comboBox1.SelectedValue + " and Donem=" + donemid + " and Ders_Donem='" + Sınav + "'", SQL.baglanti()), "Sınıf").ToString().Split('.'))
                {
                    if (item == "9" && checkBox1.Checked == true) SNFI = false;
                    if (item == "10" && checkBox2.Checked == true) SNFI = false;
                    if (item == "11" && checkBox3.Checked == true) SNFI = false;
                    if (item == "12" && checkBox4.Checked == true) SNFI = false;
                }
                if (SNFI==false)
                {
                    MessageBox.Show("Bu derse aynı sınıflar atanmış");
                    kayit = false;
                }
                else
                {
                    kayit = true;
                }
            }
            if (kayit)
            {
                OleDbConnection baglanti = SQL.baglanti();
                baglanti.Open();
                string kayitKod = "insert into tbl_OrtakSinav(Ders,Tarih,Saat,Komisyon,Donem,Ders_Donem,Sınıf) values (@Ders,@Tarih,@Saat,@Komisyon,@Donem,@Ders_Donem,@Sınıf)";

                komut = new OleDbCommand(kayitKod, baglanti);

                komut.Parameters.AddWithValue("@Ders", comboBox1.SelectedValue);

                komut.Parameters.AddWithValue("@Tarih", (dateTimePicker1.Value.ToString()).Split(' ')[0]);

                komut.Parameters.AddWithValue("@Saat", comboBox2.Text);

                komut.Parameters.AddWithValue("@Komisyon", comboBox3.SelectedValue);

                komut.Parameters.AddWithValue("@Donem", donemid);

                komut.Parameters.AddWithValue("@Ders_Donem", Sınav);

                string SNF = "";
                
                if (checkBox1.Checked == true) SNF += "9.";
                if (checkBox2.Checked == true) SNF += "10.";
                if (checkBox3.Checked == true) SNF += "11.";
                if (checkBox4.Checked == true) SNF += "12";
                if (checkBox5.Checked == true) SNF = "9.10.11.12";
                komut.Parameters.AddWithValue("@Sınıf", SNF);



                komut.ExecuteNonQuery();

                baglanti.Close();
                MessageBox.Show("Sinav Başarılı Bir Şekilde Eklendi");

                TBL();
                
            }

        }

   

        private void button2_Click(object sender, EventArgs e)
        {
            b = 0;
            OleDbConnection baglanti = SQL.baglanti();

            komut = new OleDbCommand("select count(OrtakSinav_id)from tbl_OrtakSinavAtama where OrtakSinav_id=" + dataGridView1.SelectedRows[0].Cells[0].Value + "", baglanti);

            baglanti.Open();
            int g = Convert.ToInt32(komut.ExecuteScalar());
            baglanti.Close();
            if (g == 0)
            {
                komut = new OleDbCommand("DELETE FROM tbl_OrtakSinav WHERE id=@id", baglanti);
                komut.Parameters.AddWithValue("@id", dataGridView1.CurrentRow.Cells[0].Value);
                baglanti.Open();
                komut.ExecuteNonQuery();
                baglanti.Close();
                TBL();
                
            }
            else if (g > 0)
            {
                DialogResult dr = MessageBox.Show("Eklediğiniz Öğretmenlerde Silinecek", "Uyarı..!", MessageBoxButtons.YesNo, MessageBoxIcon.Warning);
                if (dr == DialogResult.Yes)
                {
                    komut = new OleDbCommand("DELETE FROM tbl_OrtakSinavAtama WHERE OrtakSinav_id=@OrtakSinav_id", baglanti);
                    komut.Parameters.AddWithValue("@Sinav_id", dataGridView1.SelectedRows[0].Cells[0].Value);
                    baglanti.Open();
                    komut.ExecuteNonQuery();
                    baglanti.Close();


                    komut = new OleDbCommand("DELETE FROM tbl_OrtakSinav WHERE id=@id", baglanti);
                    komut.Parameters.AddWithValue("@id", dataGridView1.SelectedRows[0].Cells[0].Value);
                    baglanti.Open();
                    komut.ExecuteNonQuery();
                    baglanti.Close();

                    TBL();
                    

                }
                if (dr == DialogResult.No)
                {

                }

            }
            panel1.Controls.Clear();
        }

        private void button3_Click(object sender, EventArgs e)
        {
            b = 0;
            OleDbConnection baglanti = SQL.baglanti();

            if (baglanti.State == ConnectionState.Closed) baglanti.Open();
            if (comboBox1.Text == "" || comboBox2.Text == "" || comboBox3.Text == "" )
            {
                MessageBox.Show("Boşlukları Doldurun");

            }
            else
            {

                string kayitkod = "update tbl_OrtakSinav set Ders=@Ders,Tarih=@Tarih,Saat=@Saat,Komisyon=@Komisyon,Sınıf=@Sınıf where id=" + dataGridView1.SelectedRows[0].Cells[0].Value.ToString() + "";

                komut = new OleDbCommand(kayitkod, baglanti);

                komut.Parameters.AddWithValue("@Ders", comboBox1.SelectedValue);

                komut.Parameters.AddWithValue("@Tarih", (dateTimePicker1.Value.ToString()).Split(' ')[0]);

                komut.Parameters.AddWithValue("@Saat", comboBox2.Text);

                komut.Parameters.AddWithValue("@Komisyon", comboBox3.SelectedValue);

                string SNF = "";

                if (checkBox1.Checked == true) SNF += "9.";
                if (checkBox2.Checked == true) SNF += "10.";
                if (checkBox3.Checked == true) SNF += "11.";
                if (checkBox4.Checked == true) SNF += "12";
                if (checkBox5.Checked == true) SNF = "9.10.11.12";
                komut.Parameters.AddWithValue("@Sınıf", SNF);


                komut.ExecuteNonQuery();

                baglanti.Close();

                TBL();
                panel1.Controls.Clear();
                MessageBox.Show("Sinav Başarılı Bir Şekilde Güncellendi");

            }
        }
        
        private void dataGridView1_SelectionChanged(object sender, EventArgs e)
        {
            try
            {
                OleDbConnection baglanti = SQL.baglanti();
                WHR = "where";
                int a = 0;
                foreach (var item in dataGridView1.SelectedRows[0].Cells[5].Value.ToString().Split('.'))
                {

                    if (a == 0)
                    {
                        WHR = WHR + " Sınıf ='" + item.ToString() + "'";
                        a++;
                    }
                    else
                    {
                        WHR = WHR + "or  Sınıf ='" + item.ToString() + "'";
                    }


                }

                checkBox1.Checked = false;
                checkBox2.Checked = false;
                checkBox3.Checked = false;
                checkBox4.Checked = false;
                checkBox5.Checked = false;

                comboBox1.Text= dataGridView1.SelectedRows[0].Cells[1].Value.ToString();
                comboBox2.Text = dataGridView1.SelectedRows[0].Cells[3].Value.ToString();
                comboBox3.Text = dataGridView1.SelectedRows[0].Cells[4].Value.ToString();
                dateTimePicker1.Text = dataGridView1.SelectedRows[0].Cells[2].Value.ToString();


                if (dataGridView1.SelectedRows[0].Cells[5].Value.ToString()== "9.10.11.12")
                {
                    checkBox5.Checked = true;
                }
                else
                {
                    foreach (string item in dataGridView1.SelectedRows[0].Cells[5].Value.ToString().Split('.'))
                    {
                        if (item == "9") checkBox1.Checked = true;
                        if (item == "10") checkBox2.Checked = true;
                        if (item == "11") checkBox3.Checked = true;
                        if (item == "12") checkBox4.Checked = true;

                    }
                }



                panel1.Controls.Clear();
                OrtakSınavGozetmen fr = new OrtakSınavGozetmen();
                fr.TopLevel = false;
                fr.Sınıf = WHR;
                fr.Sınavid = dataGridView1.SelectedRows[0].Cells[0].Value.ToString();
                panel1.Controls.Add(fr);
                fr.Show();
                fr.Dock = DockStyle.Fill;
                fr.BringToFront();
            }
            catch { }


        }

        private void checkBox5_CheckedChanged(object sender, EventArgs e)
        {
            if (checkBox5.Checked==true)
            {
                checkBox1.Enabled = false;
                checkBox2.Enabled = false;
                checkBox3.Enabled = false;
                checkBox4.Enabled = false;
            }
            else
            {
                checkBox1.Enabled = true;
                checkBox2.Enabled = true;
                checkBox3.Enabled = true;
                checkBox4.Enabled = true;
            }
        }

   
    }
  }

