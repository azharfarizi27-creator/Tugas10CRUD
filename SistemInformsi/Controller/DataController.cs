using MySqlConnector;
using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace SistemInformsi.Controller
{
    internal class DataController : Model.Connection
    {

        public DataTable tampilkanData(MySqlCommand cmd)
        {
            DataTable data = new DataTable();
            try
            {
                string show =
                    "SELECT m.nim, m.nama, f.nama_fakultas, p.nama_prodi, m.alamat, m.no_hp " +
                    "FROM mahasiswa m " +
                    "INNER JOIN fakultas f ON m.id_fakultas = f.id_fakultas " +
                    "INNER JOIN prodi p ON m.id_prodi = p.id_prodi";

                da = new MySqlDataAdapter(show, GetConn());
                da.Fill(data);
            }
            catch (Exception ex)
            {
                MessageBox.Show("Gagal menampilkan data: " + ex.Message);
            }
            return data;
        }

        public void AddMhs(string Nim, string Nama, int Id_Fakultas, int Id_Prodi, string Alamat, string No_Hp)
        {
            string addmhsbaru = "INSERT INTO mahasiswa " +
                                "(Nim, Nama, Id_Fakultas, Id_Prodi, Alamat, No_Hp) " +
                                "VALUES (@nim, @nama, @id_fakultas, @id_prodi, @alamat, @no_hp)";

            try
            {
                MySqlConnection conn = GetConn();  // ambil koneksi
                conn.Open();                       // buka koneksi ⬅⬅⬅ INI WAJIB

                cmd = new MySqlCommand(addmhsbaru, conn);

                cmd.Parameters.Add("@nim", MySqlDbType.VarChar).Value = Nim;
                cmd.Parameters.Add("@nama", MySqlDbType.VarChar).Value = Nama;
                cmd.Parameters.Add("@id_fakultas", MySqlDbType.Int32).Value = Id_Fakultas;
                cmd.Parameters.Add("@id_prodi", MySqlDbType.Int32).Value = Id_Prodi;
                cmd.Parameters.Add("@alamat", MySqlDbType.VarChar).Value = Alamat;
                cmd.Parameters.Add("@no_hp", MySqlDbType.VarChar).Value = No_Hp;

                cmd.ExecuteNonQuery();

                conn.Close();   // tutup koneksi
            }
            catch (Exception ex)
            {
                MessageBox.Show("Tambah Mahasiswa gagal : " + ex.Message);
            }
        }


        public void UpdateMhs(string Nim, string Nama, int Id_Fakultas, int Id_Prodi, string Alamat, string No_Hp)
        {
            string update = "UPDATE mahasiswa SET " +
                            "Nama=@nama, " +
                            "Id_Fakultas=@id_fakultas, " +
                            "Id_Prodi=@id_prodi, " +
                            "Alamat=@alamat, " +
                            "No_Hp=@no_hp " +
                            "WHERE Nim=@nim";

            using (MySqlConnection conn = GetConn())
            {
                conn.Open();   // ← INI YANG WAJIB

                using (MySqlCommand cmd = new MySqlCommand(update, conn))
                {
                    cmd.Parameters.Add("@nim", MySqlDbType.VarChar).Value = Nim;
                    cmd.Parameters.Add("@nama", MySqlDbType.VarChar).Value = Nama;
                    cmd.Parameters.Add("@id_fakultas", MySqlDbType.Int32).Value = Id_Fakultas;
                    cmd.Parameters.Add("@id_prodi", MySqlDbType.Int32).Value = Id_Prodi;
                    cmd.Parameters.Add("@alamat", MySqlDbType.VarChar).Value = Alamat;
                    cmd.Parameters.Add("@no_hp", MySqlDbType.VarChar).Value = No_Hp;

                    cmd.ExecuteNonQuery();
                }
            }

            MessageBox.Show("Data Mahasiswa Berhasil Diupdate!");
        }

        public void DeleteMahasiswa(string nim)
        {
            try
            {
                using (MySqlConnection conn = new MySqlConnection("server=localhost;user id=root;password=;database=akademik;"))
                {
                    conn.Open();

                    string query = "DELETE FROM mahasiswa WHERE nim=@nim";

                    using (MySqlCommand cmd = new MySqlCommand(query, conn))
                    {
                        cmd.Parameters.AddWithValue("@nim", nim);
                        cmd.ExecuteNonQuery();
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Delete Data Mahasiswa Gagal: " + ex.Message);
            }

        }

    }
}
