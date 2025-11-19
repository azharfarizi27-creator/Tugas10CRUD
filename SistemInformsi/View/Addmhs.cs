using MySqlConnector;
using SistemInformsi.Controller;
using SistemInformsi.Model;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace SistemInformsi.View
{
    public partial class Addmhs : Form
    {
        Connection koneksi = new Connection();

        public Addmhs()
        {
            
            InitializeComponent();
        }

        private void listBox1_SelectedIndexChanged(object sender, EventArgs e)
        {

        }

        private void comboBox1_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (cb_fakultas.SelectedValue == null || cb_fakultas.SelectedValue is DataRowView)
                return;

            int idFakultas = Convert.ToInt32(cb_fakultas.SelectedValue);
            LoadProdi(idFakultas);
        }


        private void label5_Click(object sender, EventArgs e)
        {

        }

        private void Addmhs_Load(object sender, EventArgs e)
        {
            LoadFakultas();
            cb_fakultas.SelectedIndexChanged += comboBox1_SelectedIndexChanged;
        }

        void LoadFakultas()
        {
            using (MySqlConnection conn = koneksi.GetConn())
            {
                conn.Open();

                string query = "SELECT id_fakultas, nama_fakultas FROM fakultas";
                MySqlCommand cmd = new MySqlCommand(query, conn);
                MySqlDataReader dr = cmd.ExecuteReader();

                DataTable dt = new DataTable();
                dt.Load(dr);

                cb_fakultas.DataSource = dt;
                cb_fakultas.DisplayMember = "nama_fakultas";
                cb_fakultas.ValueMember = "id_fakultas";
            }

           
        }

        void LoadProdi(int idFakultas)
        {
            using (MySqlConnection conn = koneksi.GetConn())
            {
                conn.Open();

                string query = "SELECT id_prodi, nama_prodi FROM prodi WHERE id_fakultas = @id";
                MySqlCommand cmd = new MySqlCommand(query, conn);

                cmd.Parameters.AddWithValue("@id", idFakultas);

                MySqlDataReader dr = cmd.ExecuteReader();
                DataTable dt = new DataTable();
                dt.Load(dr);

                cb_prodi.DataSource = dt;
                cb_prodi.DisplayMember = "nama_prodi";
                cb_prodi.ValueMember = "id_prodi";
            }
        
        }

        private void btn_save_Click(object sender, EventArgs e)
        {
            // Validasi input
            if (string.IsNullOrWhiteSpace(txt_nim.Text) ||
                string.IsNullOrWhiteSpace(txt_nama.Text) ||
                cb_fakultas.SelectedIndex == -1 ||
                cb_prodi.SelectedIndex == -1 ||
                string.IsNullOrWhiteSpace(txt_alamat.Text) ||
                string.IsNullOrWhiteSpace(txt_notel.Text))
            {
                MessageBox.Show("Semua data wajib diisi!",
                    "Peringatan", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            try
            {
                // Convert value combobox ke INT
                int idFakultas = Convert.ToInt32(cb_fakultas.SelectedValue);
                int idProdi = Convert.ToInt32(cb_prodi.SelectedValue);

                // Memanggil controller
                DataController controller = new DataController();
                controller.AddMhs(
                    txt_nim.Text,
                    txt_nama.Text,
                    idFakultas,
                    idProdi,
                    txt_alamat.Text,
                    txt_notel.Text
                );

                MessageBox.Show("Data Mahasiswa Berhasil Disimpan!",
                    "Sukses", MessageBoxButtons.OK, MessageBoxIcon.Information);

                // Reset input
                txt_nim.Clear();
                txt_nama.Clear();
                cb_fakultas.SelectedIndex = -1;
                cb_prodi.SelectedIndex = -1;
                txt_alamat.Clear();
                txt_notel.Clear();

                txt_nim.Focus();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Terjadi kesalahan: " + ex.Message,
                    "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btn_back_Click(object sender, EventArgs e)
        {
            Form1 form1 = new Form1();
            form1.Show();
            this.Close();
        }
    }
}
