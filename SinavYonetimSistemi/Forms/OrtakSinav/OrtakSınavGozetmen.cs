using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Data.OleDb;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace SorumlulukSınavı_Deneme2
{
    public partial class OrtakSınavGozetmen : Form
    {
        public OrtakSınavGozetmen()
        {
            InitializeComponent();
        }
        public string Sınıf = "";
        public string Sınavid = "";
        SQLKod SQl = new SQLKod();
        OleDbCommand komut;
        private void OrtakSınavGozetmen_Load(object sender, EventArgs e)
        {
            comboBox2.DataSource = SQl.TabloOlustur("select * from tbl_Ogretmen where tbl_Ogretmen.Durum=" + true + " ORDER BY İsim_Soyisim ASC ", SQl.baglanti());
            comboBox2.DisplayMember = "İsim_Soyisim";
            comboBox2.ValueMember = "id";

            comboBox1.DataSource = SQl.TabloOlustur("select id, Sınıf+'-'+sube as Sınıflar from tbl_Sınıf " + Sınıf + " and Durum=" + true + " ", SQl.baglanti());
            comboBox1.DisplayMember = "Sınıflar";
            comboBox1.ValueMember = "id";

            dataGridView1.DataSource = SQl.TabloOlustur("select tbl_OrtakSinavAtama.id,Sınıf+'-'+Sube as Sınıflar,İsim_Soyisim from (tbl_OrtakSinavAtama inner join tbl_ogretmen on tbl_ogretmen.id = tbl_OrtakSinavAtama.Gozetmen) inner join tbl_Sınıf on tbl_OrtakSinavAtama.Sınıf_id = tbl_Sınıf.id  where OrtakSinav_id=" + Sınavid + "", SQl.baglanti());
            this.dataGridView1.Columns["id"].Visible = false;
        }

        private void button1_Click(object sender, EventArgs e)
        {
            if (Convert.ToInt32(SQl.Bul(SQl.TabloOlustur("select count(*) as sonuc from tbl_OrtakSinavAtama where OrtakSinav_id =" + Sınavid.ToString() + " and Sınıf_id=" + comboBox1.SelectedValue.ToString() + "", SQl.baglanti()), "sonuc")) >= 1)
            {
                MessageBox.Show("Bu sınıf daha önce eklenmiş");
            }
            else if (Convert.ToInt32(SQl.Bul(SQl.TabloOlustur("select count(*) as sonuc from tbl_OrtakSinavAtama where OrtakSinav_id =" + Sınavid.ToString() + " and Gozetmen=" + comboBox2.SelectedValue.ToString() + "", SQl.baglanti()), "sonuc")) >= 1)
            {
                MessageBox.Show("Bu oğretmen daha önce eklenmiş");
            }
            else if (comboBox1.Text == "" || comboBox2.Text == "")
            {
                MessageBox.Show("Boşlukları doldurun");
            }
            else
            {
                OleDbConnection baglanti = SQl.baglanti();
                baglanti.Open();
                string kayit = "insert into tbl_OrtakSinavAtama(Sınıf_id,Gozetmen,OrtakSinav_id) values (@Sınıf_id,@Gozetmen,@OrtakSinav_id)";

                komut = new OleDbCommand(kayit, baglanti);

                komut.Parameters.AddWithValue("@Sınıf_id", comboBox1.SelectedValue.ToString());

                komut.Parameters.AddWithValue("@Gozetmen", comboBox2.SelectedValue.ToString());

                komut.Parameters.AddWithValue("@OrtakSinav_id", Sınavid);



                komut.ExecuteNonQuery();

                baglanti.Close();
                MessageBox.Show("Gozetmen Başarılı Bir Şekilde Eklendi");

                dataGridView1.DataSource = SQl.TabloOlustur("select tbl_OrtakSinavAtama.id,Sınıf+Sube as Sınıflar,İsim_Soyisim from (tbl_OrtakSinavAtama inner join tbl_ogretmen on tbl_ogretmen.id = tbl_OrtakSinavAtama.Gozetmen) inner join tbl_Sınıf on tbl_OrtakSinavAtama.Sınıf_id = tbl_Sınıf.id  where OrtakSinav_id=" + Sınavid + "", SQl.baglanti());
                this.dataGridView1.Columns["id"].Visible = false;
            }

        }

        private void button2_Click(object sender, EventArgs e)
        {
            OleDbConnection baglanti = SQl.baglanti();

            komut = new OleDbCommand("DELETE FROM tbl_OrtakSinavAtama WHERE id=@id", baglanti);
            komut.Parameters.AddWithValue("@id", dataGridView1.CurrentRow.Cells[0].Value);
            baglanti.Open();
            komut.ExecuteNonQuery();
            baglanti.Close();

            dataGridView1.DataSource = SQl.TabloOlustur("select tbl_OrtakSinavAtama.id,Sınıf+Sube as Sınıflar,İsim_Soyisim from (tbl_OrtakSinavAtama inner join tbl_ogretmen on tbl_ogretmen.id = tbl_OrtakSinavAtama.Gozetmen) inner join tbl_Sınıf on tbl_OrtakSinavAtama.Sınıf_id = tbl_Sınıf.id  where OrtakSinav_id=" + Sınavid + "", SQl.baglanti());
            this.dataGridView1.Columns["id"].Visible = false;
        }

        private void button3_Click(object sender, EventArgs e)
        {
            OleDbConnection baglanti = SQl.baglanti();
            if (baglanti.State == ConnectionState.Closed) baglanti.Open();
            if (comboBox1.Text == "" || comboBox2.Text == "")
            {
                MessageBox.Show("Boşlukları Doldurun");

            }
            else
            {

                string kayit = "update tbl_OrtakSinavAtama set Sınıf_id=@Sınıf_id,Gozetmen=@Gozetmen where id=" + dataGridView1.SelectedRows[0].Cells[0].Value.ToString() + "";

                komut = new OleDbCommand(kayit, baglanti);

                komut.Parameters.AddWithValue("@Sınıf_id", comboBox1.SelectedValue);

                komut.Parameters.AddWithValue("@Gozetmen", comboBox2.SelectedValue);



                komut.ExecuteNonQuery();

                baglanti.Close();

                dataGridView1.DataSource = SQl.TabloOlustur("select tbl_OrtakSinavAtama.id,Sınıf+Sube as Sınıflar,İsim_Soyisim from (tbl_OrtakSinavAtama inner join tbl_ogretmen on tbl_ogretmen.id = tbl_OrtakSinavAtama.Gozetmen) inner join tbl_Sınıf on tbl_OrtakSinavAtama.Sınıf_id = tbl_Sınıf.id  where OrtakSinav_id=" + Sınavid + "", SQl.baglanti());
                this.dataGridView1.Columns["id"].Visible = false;

                MessageBox.Show("Gozetmen Başarılı Bir Şekilde Güncellendi");

            }
        }
    }
}
