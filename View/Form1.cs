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
using Db.View;
using MySqlConnector;

namespace Db
{
    public partial class Form1 : Form
    {
        BarangController barangController;
        public Form1()
        {
            barangController = new Controller.BarangController();
            InitializeComponent();
        }

        private void button1_Click(object sender, EventArgs e)
        {
            AddBarang addBarang = new AddBarang();
            addBarang.Show();
            this.Hide();
        }

        private void button2_Click(object sender, EventArgs e)
        {

        }

        private void label1_Click(object sender, EventArgs e)
        {

        }

        private void Form1_Load(object sender, EventArgs e)
        {
            showTable();

        }

        bool showTable()
        {
            dataGridView1.DataSource = barangController.tampilkanBarang(new MySqlCommand("SELECT * FROM barang"));
            dataGridView1.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;

            return true;
        }
        private void dataGridView1_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {

        }

        private void btnDelete_Click(object sender, EventArgs e)
        {

        }
    }
}
