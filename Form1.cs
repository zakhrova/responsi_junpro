using System;
using System.Data;
using System.Windows.Forms;
using Npgsql;

namespace WinFormsApp1
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
            this.Load += Form1_Load;
        }

        private void button1_Click(object sender, EventArgs e)
        {

        }

        private void label1_Click(object sender, EventArgs e)
        {

        }

        private void richTextBox1_TextChanged(object sender, EventArgs e)
        {

        }

        private void label6_Click(object sender, EventArgs e)
        {

        }

        private void label7_Click(object sender, EventArgs e)
        {

        }
    }
}



namespace WinFormsApp1
{
    public partial class Form1 : Form
    {
        private readonly string connString =
            "Host=localhost;Port=5432;Database=zakhrova;Username=postgres;Password=543625";

        public Form1()
        {
            InitializeComponent();
            
        }

        private void Form1_Load(object sender, EventArgs e)
        {
            LoadProyek();
            LoadDeveloperGrid();
        }

        private void LoadProyek()
        {
            using var conn = new NpgsqlConnection(connString);
            using var cmd = new NpgsqlCommand("SELECT id_proyek, nama_proyek FROM proyek ORDER BY nama_proyek;", conn);
            using var adapter = new NpgsqlDataAdapter(cmd);

            var dt = new DataTable();
            adapter.Fill(dt);

            comboBox1.DisplayMember = "nama_proyek";
            comboBox1.ValueMember = "id_proyek";
            comboBox1.DataSource = dt;
        }

        private void LoadDeveloperGrid()
        {
            string sql = @"
                SELECT 
                    d.id_dev,
                    d.nama_dev,
                    p.nama_proyek,
                    d.status_kontrak,
                    d.fitur_selesai,
                    d.jumlah_bug
                FROM developer d
                JOIN proyek p ON d.id_proyek = p.id_proyek
                ORDER BY d.id_dev;";

            using var conn = new NpgsqlConnection(connString);
            using var cmd = new NpgsqlCommand(sql, conn);
            using var adapter = new NpgsqlDataAdapter(cmd);

            var dt = new DataTable();
            adapter.Fill(dt);

            dataGridView1.DataSource = dt;
        }
    }
}