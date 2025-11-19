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
    public partial class UpdateData : Form
    {
        Connection koneksi = new Connection();
        DataController dataController = new DataController();

        public UpdateData()
        {
            InitializeComponent();
            LoadFakultas();   // ← PENTING
        }

        private void LoadFakultas()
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

        private void LoadProdi(int idFakultas)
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

        private void cb_fakultas_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (cb_fakultas.SelectedValue != null &&
                int.TryParse(cb_fakultas.SelectedValue.ToString(), out int idFakultas))
            {
                LoadProdi(idFakultas);
            }
        }


        private void btn_save_Click(object sender, EventArgs e)
        {
            string nim = txt_nim.Text;
            string nama = txt_nama.Text;
            string alamat = txt_alamat.Text;
            string nohp = txt_notel.Text;

            int idFakultas = Convert.ToInt32(cb_fakultas.SelectedValue);
            int idProdi = Convert.ToInt32(cb_prodi.SelectedValue);

            if (string.IsNullOrWhiteSpace(nim) ||
                string.IsNullOrWhiteSpace(nama) ||
                cb_fakultas.SelectedIndex == -1 ||
                cb_prodi.SelectedIndex == -1 ||
                string.IsNullOrWhiteSpace(alamat) ||
                string.IsNullOrWhiteSpace(nohp))
            {
                MessageBox.Show("Semua data wajib diisi!");
                return;
            }

            try
            {
                dataController.UpdateMhs(
                    nim,
                    nama,
                    idFakultas,
                    idProdi,
                    alamat,
                    nohp
                );

                MessageBox.Show("Data berhasil diperbarui!");

                Form1 main = new Form1();
                main.Show();
                this.Close();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Gagal update: " + ex.Message);
            }
        }

        private void btn_back_Click(object sender, EventArgs e)
        {
            Form1 f = new Form1();
            f.Show();
            this.Close();
        }

        private void txt_nim_TextChanged(object sender, EventArgs e)
        {

        }
    }
    
}
