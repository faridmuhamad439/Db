using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using Db.Controller;

namespace Db.View
{
    public partial class AddBarang : Form
    {
        BarangController barangController;
        public AddBarang()
        {
            barangController = new BarangController();
            InitializeComponent();
        }

        private void label1_Click(object sender, EventArgs e)
        {

        }

        private void txt_id_Load(object sender, EventArgs e)
        {

        }

        private void txt_jml_TextChanged(object sender, EventArgs e)
        {

        }

        private void button2_Click(object sender, EventArgs e)
        {
            barangController.AddBarang(txt_id.Text, txt_nama.Text, txt_jml.Text); //mengirim data dari form ke controller untuk disimpan ke database
            this.Controls.Clear(); //Digunakan untuk membersihkan form setelah data disimpan.
            txt_id.Focus(); //Mengarahkan kursor kembali ke kolom id
            MessageBox.Show("Data Berhasil Disimpan!");

            Form1 form1 = new Form1();
            form1.Show();
            this.Hide();
        }

        private void button1_Click(object sender, EventArgs e)
        {
            Form1 form1 = new Form1();
            form1.Show();
            this.Hide();
        }
    }
}
