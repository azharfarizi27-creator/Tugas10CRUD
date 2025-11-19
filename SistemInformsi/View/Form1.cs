using MySqlConnector;
using SistemInformsi.Controller;
using SistemInformsi.View;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace SistemInformsi
{
    public partial class Form1 : Form
    {
        DataController dataController;

        public Form1()
        {
            dataController = new DataController();
            InitializeComponent();
        }

        private void Form1_Load(object sender, EventArgs e)
        {
            showTable(); //dipanggil di sini supaya saat form tampil, langsung muncul data barang di tabel

        }

        bool showTable() //ambil dr db and show in dgv
        {
            dataGridView1.DataSource = dataController.tampilkanData(new MySqlCommand("SELECT m.nim,m.nama,f.nama_fakultas,p.nama_prodi,m.alamat,m.no_hp" +
                "FROM mahasiswa m" +
                "INNER JOIN fakultas f ON m.id_fakultas = f.id_fakultas" +
                "INNER JOIN prodi p ON m.id_prodi = p.id_prodi"));
            dataGridView1.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;

            return true;
        }

        private void btn_add_Click(object sender, EventArgs e)
        {
            Addmhs addMhs = new Addmhs();
            addMhs.Show();
            this.Hide();
        }

        private void btn_update_Click(object sender, EventArgs e)
        {



            if (dataGridView1.CurrentRow == null)
            {
                MessageBox.Show("Pilih data terlebih dahulu!");
                return;
            }
            UpdateData updateData = new UpdateData();
           

            updateData.txt_nim.Text = dataGridView1.CurrentRow.Cells[0].Value.ToString();
            updateData.txt_nama.Text = dataGridView1.CurrentRow.Cells[1].Value.ToString();
            updateData.cb_fakultas.Text = dataGridView1.CurrentRow.Cells[2].Value.ToString();
            updateData.cb_prodi.Text = dataGridView1.CurrentRow.Cells[3].Value.ToString();
            updateData.txt_alamat.Text = dataGridView1.CurrentRow.Cells[4].Value.ToString();
            updateData.txt_notel.Text = dataGridView1.CurrentRow.Cells[5].Value.ToString();

            updateData.ShowDialog();
            this.Hide();
        }

        private void btn_delete_Click(object sender, EventArgs e)
        {

            string deleteNim = this.dataGridView1.CurrentRow.Cells[0].Value.ToString();

            dataController.DeleteMahasiswa(deleteNim);

            showTable();

            MessageBox.Show("Data mahasiswa berhasil dihapus");
        }


      
        
    }



}
