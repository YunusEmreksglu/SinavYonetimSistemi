using SorumlulukSınavı_Deneme2;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using System.Data.OleDb;

namespace SorumlulukSınavı_Deneme2
{
    public partial class frm_Veriler : Form
    {
        public frm_Veriler()
        {
            InitializeComponent();
        }
        SQLKod SQL = new SQLKod();
        OleDbConnection  baglanti = new OleDbConnection ();
        OleDbCommand  komut = new OleDbCommand ();
        public string veri = "";
        public void TBL()
        {
            switch (veri)
            {
                case "B": dataGridView1.DataSource = SQL.TabloOlustur("select * from tbl_Brans where Durum="+ (checkBox1.Checked!=true) + " ORDER BY Branslar ASC ", SQL.baglanti()); comboBox1.Hide();  break;
                case "D": dataGridView1.DataSource = SQL.TabloOlustur("select * from tbl_Ders where Durum=" + (checkBox1.Checked != true) + " ORDER BY Dersler ASC", SQL.baglanti()); comboBox1.Hide(); break;
                case "O": dataGridView1.DataSource = SQL.TabloOlustur("select tbl_Ogretmen.id,İsim_Soyisim ,tbl_Brans.Branslar from tbl_Ogretmen inner join tbl_Brans on tbl_Ogretmen.Brans_id=tbl_Brans.id where tbl_Ogretmen.Durum="+ (checkBox1.Checked!=true) + " ORDER BY Branslar ASC", SQL.baglanti()); break;
                case "MY": dataGridView1.DataSource = SQL.TabloOlustur("select * from tbl_MudurY where tbl_MudurY.Durum=" + (checkBox1.Checked != true) + ";", SQL.baglanti()); comboBox1.Hide(); break;
                case "Do": dataGridView1.DataSource = SQL.TabloOlustur("select * from tbl_Donem ORDER BY Donemler ASC", SQL.baglanti()); comboBox1.Hide(); checkBox1.Hide(); btn_sil.Hide(); DK.Visible = true; break;
                case "SF": dataGridView1.DataSource = SQL.TabloOlustur("select * from tbl_Sınıf where Durum=" + (checkBox1.Checked != true) + " ORDER BY Sınıf ASC", SQL.baglanti()); comboBox1.Hide();  break;
                case "DoOS": dataGridView1.DataSource = SQL.TabloOlustur("select * from tbl_DonemOS ORDER BY Donemler ASC", SQL.baglanti()); comboBox1.Hide(); checkBox1.Hide(); btn_sil.Hide(); break;

            }
        }
        private void Veriler_Load(object sender, EventArgs e)
        {
            this.FormBorderStyle = FormBorderStyle.FixedSingle;


            comboBox1.DataSource = SQL.TabloOlustur("select * from tbl_Brans where durum="+true+"", SQL.baglanti());
            comboBox1.DisplayMember = "Branslar";
            comboBox1.ValueMember = "id";

            baglanti = SQL.baglanti();

            TBL();

            this.dataGridView1.Columns["id"].Visible = false;
            if (veri == "B" || veri == "D" || veri == "MY" || veri=="SF")
            {
                this.dataGridView1.Columns["Durum"].Visible = false;    
            }

            
        }

        private void btn_Ekle_Click(object sender, EventArgs e)
        {
            baglanti.Open();
            switch (veri)
            {
                case "B":
                    {
                        
                        
                        komut = new OleDbCommand ("SELECT COUNT( * ) FROM tbl_Brans where Branslar ='" + textBox1.Text + "'", baglanti);

                        int b = Convert.ToInt32(komut.ExecuteScalar());
                        if (textBox1.Text == "") { MessageBox.Show("Boşlukları Doldurun"); baglanti.Close(); break; }
                        else if (b >= 1) { MessageBox.Show("Ekleyemezsiniz"); baglanti.Close(); break; }

                        string kayit = "insert into tbl_Brans(Branslar) values (@Branslar)";

                        komut = new OleDbCommand (kayit, baglanti);
                        komut.Parameters.AddWithValue("@Branslar", textBox1.Text);
                        break;
                    }
                case "D":
                    {
                        
                        komut = new OleDbCommand ("SELECT COUNT( * ) FROM tbl_Ders where Dersler ='" + textBox1.Text + "'", baglanti);

                        int b = Convert.ToInt32(komut.ExecuteScalar());
                        if (textBox1.Text == "") { MessageBox.Show("Boşlukları Doldurun"); baglanti.Close(); break; }
                        else if (b >= 1) { MessageBox.Show("Ekleyemezsiniz"); baglanti.Close(); break; }

                        string kayit = "insert into tbl_Ders(Dersler) values (@Dersler)";

                        komut = new OleDbCommand (kayit, baglanti);
                        komut.Parameters.AddWithValue("@Dersler", textBox1.Text);
                        break;
                    }
                case "O":
                    {
                        komut = new OleDbCommand ("SELECT COUNT( * ) FROM tbl_Ogretmen where İsim_Soyisim ='" + textBox1.Text + "'", baglanti);

                        int b = Convert.ToInt32(komut.ExecuteScalar());
                        if (textBox1.Text == "") { MessageBox.Show("Boşlukları Doldurun"); baglanti.Close(); break; }
                        else if (b >= 1) { MessageBox.Show("Ekleyemezsiniz"); baglanti.Close(); break; }

                        string kayit = "insert into tbl_Ogretmen(İsim_Soyisim,Brans_id) values (@İsim_Soyisim,@Brans_id)";

                        komut = new OleDbCommand (kayit, baglanti);
                        komut.Parameters.AddWithValue("@İsim_Soyisim", textBox1.Text);
                        komut.Parameters.AddWithValue("@Brans_id", SQL.Yazma(SQL.TabloOlustur("select * from tbl_Brans", baglanti), "Branslar", comboBox1.Text, "id"));
                        break;
                    }
                case "MY":
                    {
                        komut = new OleDbCommand("SELECT COUNT( * ) FROM tbl_MudurY where İsim_Soyisim ='" + textBox1.Text + "'", baglanti);

                        int b = Convert.ToInt32(komut.ExecuteScalar());
                        if (textBox1.Text == "") { MessageBox.Show("Boşlukları Doldurun"); baglanti.Close(); break; }
                        else if (b >= 1) { MessageBox.Show("Ekleyemezsiniz"); baglanti.Close(); break; }

                        string kayit = "insert into tbl_MudurY(İsim_Soyisim) values (@İsim_Soyisim)";

                        komut = new OleDbCommand(kayit, baglanti);
                        komut.Parameters.AddWithValue("@İsim_Soyisim", textBox1.Text);
       
                        break;
                    }
                case "Do":
                    {
                        komut = new OleDbCommand ("SELECT COUNT( * ) FROM tbl_Donem where Donemler ='" + textBox1.Text + "'", baglanti);

                        int b = Convert.ToInt32(komut.ExecuteScalar());
                        if (textBox1.Text == "") { MessageBox.Show("Boşlukları Doldurun"); baglanti.Close(); break; }
                        else if (b >= 1) { MessageBox.Show("Ekleyemezsiniz"); baglanti.Close(); break; }

                        string kayit = "insert into tbl_Donem(Donemler) values (@Donemler)";

                        komut = new OleDbCommand (kayit, baglanti);
                        komut.Parameters.AddWithValue("@Donemler", textBox1.Text);
                        break;
                    }
                case "DoOS":
                    {
                        komut = new OleDbCommand("SELECT COUNT( * ) FROM tbl_DonemOS where Donemler ='" + textBox1.Text + "'", baglanti);

                        int b = Convert.ToInt32(komut.ExecuteScalar());
                        if (textBox1.Text == "") { MessageBox.Show("Boşlukları Doldurun"); baglanti.Close(); break; }
                        else if (b >= 1) { MessageBox.Show("Ekleyemezsiniz"); baglanti.Close(); break; }

                        string kayit = "insert into tbl_DonemOS(Donemler) values (@Donemler)";

                        komut = new OleDbCommand(kayit, baglanti);
                        komut.Parameters.AddWithValue("@Donemler", textBox1.Text);
                        break;
                    }
                case "SF":
                    {
                        komut = new OleDbCommand("SELECT COUNT( * ) FROM tbl_Sınıf where Sınıf ='" + textBox1.Text.Split('-')[0] + "' and sube='"+ textBox1.Text.Split('-')[1] + "'", baglanti);

                        int b = Convert.ToInt32(komut.ExecuteScalar());
                        if (textBox1.Text == "") { MessageBox.Show("Boşlukları Doldurun"); baglanti.Close(); break; }
                        else if (b >= 1) { MessageBox.Show("Ekleyemezsiniz"); baglanti.Close(); break; }

                        string kayit = "insert into tbl_Sınıf(Sınıf,sube) values (@Sınıf,@sube)";

                        komut = new OleDbCommand(kayit, baglanti);
                        komut.Parameters.AddWithValue("@Sınıf", textBox1.Text.Split('-')[0]);
                        komut.Parameters.AddWithValue("@sube", textBox1.Text.Split('-')[1]);

                        break;
                    }

            }
            komut.ExecuteNonQuery();
            baglanti.Close();
            TBL();
        }
        private void btn_Degistir_Click(object sender, EventArgs e)
        {
            baglanti.Open();
            string kayit = "";
            switch (veri)
            {
                case "B":
                    {
                        if (textBox1.Text == "") { MessageBox.Show("Boşlukları Doldurun"); baglanti.Close(); break; }
                        kayit = "update tbl_Brans set Branslar='"+textBox1.Text+"' where id="+ dataGridView1.SelectedRows[0].Cells["id"].Value.ToString() + "";
                        break;
                    }
                case "D":
                    {
                        if (textBox1.Text == "") { MessageBox.Show("Boşlukları Doldurun"); baglanti.Close(); break; }
                        kayit = "update tbl_Ders set Dersler='" + textBox1.Text + "' where id=" + dataGridView1.SelectedRows[0].Cells["id"].Value.ToString() + "";
                        break;
                    }
                case "O":
                    {
                        if (textBox1.Text == "") { MessageBox.Show("Boşlukları Doldurun"); baglanti.Close(); break; }
                        kayit = "update tbl_Ogretmen set İsim_Soyisim='" + textBox1.Text + "', Brans_id="+ Convert.ToInt32(SQL.Yazma(SQL.TabloOlustur("select * from tbl_Brans", baglanti), "Branslar", comboBox1.Text, "id")) + " where id=" + Convert.ToInt32(dataGridView1.SelectedRows[0].Cells["id"].Value) + "";
                        break;
                    }
                case "MY":
                    {
                        if (textBox1.Text == "") { MessageBox.Show("Boşlukları Doldurun"); baglanti.Close(); break; }
                        kayit = "update tbl_MudurY set İsim_Soyisim='" + textBox1.Text + "' where id=" + dataGridView1.SelectedRows[0].Cells["id"].Value.ToString() + "";
                        break;
                    }
                case "Do":
                    {
                        if (textBox1.Text == "") { MessageBox.Show("Boşlukları Doldurun"); baglanti.Close(); break; }
                        kayit = "update tbl_Donem set Donemler='" + textBox1.Text + "' where id=" + dataGridView1.SelectedRows[0].Cells["id"].Value.ToString() + "";
                        break;
                    }
                case "DoOS":
                    {
                        if (textBox1.Text == "") { MessageBox.Show("Boşlukları Doldurun"); baglanti.Close(); break; }
                        kayit = "update tbl_DonemOS set Donemler='" + textBox1.Text + "' where id=" + dataGridView1.SelectedRows[0].Cells["id"].Value.ToString() + "";
                        break;
                    }
                case "SF":
                    {
                        if (textBox1.Text == "") { MessageBox.Show("Boşlukları Doldurun"); baglanti.Close(); break; }
                        kayit = "update tbl_Sınıf set Sınıf='" + textBox1.Text.Split('-')[0] + "' and sube='"+ textBox1.Text.Split('-')[1] + "'where id=" + dataGridView1.SelectedRows[0].Cells["id"].Value.ToString() + "";
                        break;
                    }

            }
            komut = new OleDbCommand(kayit, baglanti);
            komut.ExecuteNonQuery();
            baglanti.Close();
            TBL();
        }
        private void btn_Ekle_GeriGetir(object sender, EventArgs e)
        {
            baglanti.Open();
            string kayit = "";
            switch (veri)
            {

                case "B":
                    {
                        kayit = "update tbl_Brans set tbl_Brans.Durum=" + true + "  where id=" + Convert.ToInt32(dataGridView1.SelectedRows[0].Cells["id"].Value) + ";";
                        break;
                    }
                case "D":
                    {
                        kayit = "update tbl_Ders set tbl_Ders.Durum=" + true + "  where id=" + Convert.ToInt32(dataGridView1.SelectedRows[0].Cells["id"].Value) + ";";
                        break;
                    }
                case "O":
                    {
                        kayit = "update tbl_Ogretmen set tbl_Ogretmen.Durum=" + true + "  where id=" + Convert.ToInt32(dataGridView1.SelectedRows[0].Cells["id"].Value) + ";";
                        break;
                    }
                case "MY":
                    {
                        kayit = "update tbl_MudurY set tbl_MudurY.Durum=" + true + "  where id=" + Convert.ToInt32(dataGridView1.SelectedRows[0].Cells["id"].Value) + ";";
                        break;
                    }
                case "SF":
                    {
                        kayit = "update tbl_Sınıf set tbl_Sınıf.Durum=" + true + "  where id=" + Convert.ToInt32(dataGridView1.SelectedRows[0].Cells["id"].Value) + ";";
                        break;
                    }
            }
            komut = new OleDbCommand(kayit, baglanti);
            komut.ExecuteNonQuery();
            baglanti.Close();
            TBL();


        }
        private void btn_sil_Click(object sender, EventArgs e)
        {
            baglanti.Open();
            string kayit = "";
            switch (veri)
            {

                case "B":
                    {
                        kayit = "update tbl_Brans set tbl_Brans.Durum=" + false + "  where id=" + Convert.ToInt32(dataGridView1.SelectedRows[0].Cells["id"].Value) + ";";
                        break;
                    }
                case "D":
                    {
                        kayit = "update tbl_Ders set tbl_Ders.Durum=" + false + "  where id=" + Convert.ToInt32(dataGridView1.SelectedRows[0].Cells["id"].Value) + ";";
                        break;
                    }
                case "O":
                    {
                        kayit = "update tbl_Ogretmen set tbl_Ogretmen.Durum=" + false + "  where id=" + Convert.ToInt32(dataGridView1.SelectedRows[0].Cells["id"].Value) + ";";
                        break;
                    }
                case "MY":
                    {
                        kayit = "update tbl_MudurY set tbl_MudurY.Durum=" + false + "  where id=" + Convert.ToInt32(dataGridView1.SelectedRows[0].Cells["id"].Value) + ";";
                        break;
                    }
                case "SF":
                    {
                        kayit = "update tbl_Sınıf set tbl_Sınıf.Durum=" + false + "  where id=" + Convert.ToInt32(dataGridView1.SelectedRows[0].Cells["id"].Value) + ";";
                        break;
                    }
            }
            komut = new OleDbCommand(kayit, baglanti);
            komut.ExecuteNonQuery();
            baglanti.Close();
            TBL();
        }

        private void checkBox1_CheckedChanged(object sender, EventArgs e)
        {
            TBL();
            if (checkBox1.Checked == true)
            {
                textBox1.Hide();
                comboBox1.Hide();
                btn_sil.Hide();
                btn_Degistir.Hide();
                btn_Ekle.Left -= 280;
                btn_Ekle.Text = "Silinenlerden Kaldır";
                btn_Ekle.Width = 200;
                btn_Ekle.Click -= btn_Ekle_Click;
                btn_Ekle.Click += btn_Ekle_GeriGetir;
                btn_Ekle.TextAlign = ContentAlignment.MiddleCenter;
                btn_Ekle.BackgroundImage = null;

            }
            else
            {
                textBox1.Show();
                if (veri == "O") { comboBox1.Show(); }
                btn_sil.Show();
                btn_Degistir.Show();
                btn_Ekle.Left += 280;
                btn_Ekle.Text = "Ekle";
                btn_Ekle.Width = 75;
                btn_Ekle.Click += btn_Ekle_Click;
                btn_Ekle.Click -= btn_Ekle_GeriGetir;
                btn_Ekle.TextAlign = ContentAlignment.TopLeft;
                btn_Ekle.BackgroundImage = Image.FromFile("Resimler/Arti.png");
            }
        }
        private void dataGridView1_SelectionChanged(object sender, EventArgs e)
        {
            try {
                if (veri=="SF")
                {
                    textBox1.Text = dataGridView1.SelectedRows[0].Cells[1].Value.ToString()+"-"+ dataGridView1.SelectedRows[0].Cells[2].Value.ToString();
                }
                else
                {
                    textBox1.Text = dataGridView1.SelectedRows[0].Cells[1].Value.ToString();
                }
                



            }
            catch (Exception) { }

        }

        private void DK_Click(object sender, EventArgs e)
        {
            if (textBox1.Text=="")
            {
                MessageBox.Show("Boşlukları Doldurun");
            }
            else if (dataGridView1.SelectedRows[0].Cells[1].Value.ToString() != textBox1.Text && 0== Convert.ToInt32(SQL.Bul(SQL.TabloOlustur("select COUNT(*) as sayi from tbl_Donem where Donemler='" + textBox1.Text + "'", SQL.baglanti()), "sayi")))
            {
                baglanti.Open();

                string kayitt = "insert into tbl_Donem(Donemler) values (@Donemler)";

                komut = new OleDbCommand(kayitt, baglanti);
                komut.Parameters.AddWithValue("@Donemler", textBox1.Text);

                komut.ExecuteNonQuery();

                baglanti.Close();


                var results = from myRow in SQL.TabloOlustur("select * from tbl_Sinav where Dönem_id=" + dataGridView1.SelectedRows[0].Cells[0].Value.ToString() , baglanti).AsEnumerable()
                              select myRow;
                foreach (var item in results)
                {
                    baglanti.Open();

                    string kayit = "insert into tbl_Sinav(Ders_id,Saat,Tarih,SinavTip,Dönem_id,OgrenciSayisi,Gecerlilik,MudurY_id,Sinif) values (@Ders_id,@Saat,@Tarih,@SinavTip,@Dönem_id,@OgrenciSayisi,@Gecerlilik,@MudurY_id,@Sinif)";

                    komut = new OleDbCommand(kayit, baglanti);

                    komut.Parameters.AddWithValue("@Ders_id", item[1]);

                    komut.Parameters.AddWithValue("@Saat", item[2]);

                    komut.Parameters.AddWithValue("@Tarih", item[3]);

                    komut.Parameters.AddWithValue("@SinavTip", item[4]);

                    komut.Parameters.AddWithValue("@Dönem_id", SQL.Bul(SQL.TabloOlustur("select id from tbl_Donem order by id DESC", SQL.baglanti()), "id"));

                    komut.Parameters.AddWithValue("@OgrenciSayisi", item[6]);

                    komut.Parameters.AddWithValue("@Gecerlilik", item[7]);

                    komut.Parameters.AddWithValue("@MudurY_id", item[8]);

                    komut.Parameters.AddWithValue("@Sinif", item[9]);

                    komut.ExecuteNonQuery();

                    baglanti.Close();
                    

                }
                MessageBox.Show("Kopyalama işlemi başarılı bir şekilde tamamlandı");
            }
        }
    }
}



























//3399485