namespace SistemInformsi.View
{
    partial class Addmhs
    {
        /// <summary>
        /// Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        /// Clean up any resources being used.
        /// </summary>
        /// <param name="disposing">true if managed resources should be disposed; otherwise, false.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        /// <summary>
        /// Required method for Designer support - do not modify
        /// the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            this.label1 = new System.Windows.Forms.Label();
            this.lbl_nim = new System.Windows.Forms.Label();
            this.lbl_nama = new System.Windows.Forms.Label();
            this.lbl_fak = new System.Windows.Forms.Label();
            this.menuStrip1 = new System.Windows.Forms.MenuStrip();
            this.cb_fakultas = new System.Windows.Forms.ComboBox();
            this.cb_prodi = new System.Windows.Forms.ComboBox();
            this.label2 = new System.Windows.Forms.Label();
            this.label3 = new System.Windows.Forms.Label();
            this.label5 = new System.Windows.Forms.Label();
            this.txt_nim = new System.Windows.Forms.TextBox();
            this.txt_nama = new System.Windows.Forms.TextBox();
            this.txt_alamat = new System.Windows.Forms.TextBox();
            this.txt_notel = new System.Windows.Forms.TextBox();
            this.btn_save = new System.Windows.Forms.Button();
            this.btn_back = new System.Windows.Forms.Button();
            this.SuspendLayout();
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Location = new System.Drawing.Point(254, 51);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(35, 13);
            this.label1.TabIndex = 0;
            this.label1.Text = "label1";
            // 
            // lbl_nim
            // 
            this.lbl_nim.AutoSize = true;
            this.lbl_nim.Location = new System.Drawing.Point(65, 128);
            this.lbl_nim.Name = "lbl_nim";
            this.lbl_nim.Size = new System.Drawing.Size(25, 13);
            this.lbl_nim.TabIndex = 1;
            this.lbl_nim.Text = "Nim";
            // 
            // lbl_nama
            // 
            this.lbl_nama.AutoSize = true;
            this.lbl_nama.Location = new System.Drawing.Point(65, 167);
            this.lbl_nama.Name = "lbl_nama";
            this.lbl_nama.Size = new System.Drawing.Size(35, 13);
            this.lbl_nama.TabIndex = 2;
            this.lbl_nama.Text = "Nama";
            // 
            // lbl_fak
            // 
            this.lbl_fak.AutoSize = true;
            this.lbl_fak.Location = new System.Drawing.Point(65, 204);
            this.lbl_fak.Name = "lbl_fak";
            this.lbl_fak.Size = new System.Drawing.Size(47, 13);
            this.lbl_fak.TabIndex = 3;
            this.lbl_fak.Text = "Fakultas";
            // 
            // menuStrip1
            // 
            this.menuStrip1.Location = new System.Drawing.Point(0, 0);
            this.menuStrip1.Name = "menuStrip1";
            this.menuStrip1.Size = new System.Drawing.Size(800, 24);
            this.menuStrip1.TabIndex = 4;
            this.menuStrip1.Text = "menuStrip1";
            // 
            // cb_fakultas
            // 
            this.cb_fakultas.FormattingEnabled = true;
            this.cb_fakultas.Location = new System.Drawing.Point(118, 201);
            this.cb_fakultas.Name = "cb_fakultas";
            this.cb_fakultas.Size = new System.Drawing.Size(133, 21);
            this.cb_fakultas.TabIndex = 5;
            this.cb_fakultas.SelectedIndexChanged += new System.EventHandler(this.comboBox1_SelectedIndexChanged);
            this.cb_fakultas.SelectionChangeCommitted += new System.EventHandler(this.comboBox1_SelectedIndexChanged);
            // 
            // cb_prodi
            // 
            this.cb_prodi.FormattingEnabled = true;
            this.cb_prodi.Location = new System.Drawing.Point(118, 240);
            this.cb_prodi.Name = "cb_prodi";
            this.cb_prodi.Size = new System.Drawing.Size(133, 21);
            this.cb_prodi.TabIndex = 6;
            // 
            // label2
            // 
            this.label2.AutoSize = true;
            this.label2.Location = new System.Drawing.Point(65, 243);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(31, 13);
            this.label2.TabIndex = 7;
            this.label2.Text = "Prodi";
            // 
            // label3
            // 
            this.label3.AutoSize = true;
            this.label3.Location = new System.Drawing.Point(65, 281);
            this.label3.Name = "label3";
            this.label3.Size = new System.Drawing.Size(39, 13);
            this.label3.TabIndex = 8;
            this.label3.Text = "Alamat";
            // 
            // label5
            // 
            this.label5.AutoSize = true;
            this.label5.Location = new System.Drawing.Point(65, 315);
            this.label5.Name = "label5";
            this.label5.Size = new System.Drawing.Size(32, 13);
            this.label5.TabIndex = 9;
            this.label5.Text = "Notel";
            this.label5.Click += new System.EventHandler(this.label5_Click);
            // 
            // txt_nim
            // 
            this.txt_nim.Location = new System.Drawing.Point(118, 128);
            this.txt_nim.Name = "txt_nim";
            this.txt_nim.Size = new System.Drawing.Size(133, 20);
            this.txt_nim.TabIndex = 10;
            // 
            // txt_nama
            // 
            this.txt_nama.Location = new System.Drawing.Point(118, 164);
            this.txt_nama.Name = "txt_nama";
            this.txt_nama.Size = new System.Drawing.Size(133, 20);
            this.txt_nama.TabIndex = 11;
            // 
            // txt_alamat
            // 
            this.txt_alamat.Location = new System.Drawing.Point(118, 278);
            this.txt_alamat.Name = "txt_alamat";
            this.txt_alamat.Size = new System.Drawing.Size(133, 20);
            this.txt_alamat.TabIndex = 12;
            // 
            // txt_notel
            // 
            this.txt_notel.Location = new System.Drawing.Point(118, 312);
            this.txt_notel.Name = "txt_notel";
            this.txt_notel.Size = new System.Drawing.Size(133, 20);
            this.txt_notel.TabIndex = 13;
            // 
            // btn_save
            // 
            this.btn_save.Location = new System.Drawing.Point(223, 383);
            this.btn_save.Name = "btn_save";
            this.btn_save.Size = new System.Drawing.Size(75, 23);
            this.btn_save.TabIndex = 14;
            this.btn_save.Text = "Save";
            this.btn_save.UseVisualStyleBackColor = true;
            this.btn_save.Click += new System.EventHandler(this.btn_save_Click);
            // 
            // btn_back
            // 
            this.btn_back.Location = new System.Drawing.Point(412, 383);
            this.btn_back.Name = "btn_back";
            this.btn_back.Size = new System.Drawing.Size(75, 23);
            this.btn_back.TabIndex = 15;
            this.btn_back.Text = "Back";
            this.btn_back.UseVisualStyleBackColor = true;
            this.btn_back.Click += new System.EventHandler(this.btn_back_Click);
            // 
            // Addmhs
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(800, 450);
            this.Controls.Add(this.btn_back);
            this.Controls.Add(this.btn_save);
            this.Controls.Add(this.txt_notel);
            this.Controls.Add(this.txt_alamat);
            this.Controls.Add(this.txt_nama);
            this.Controls.Add(this.txt_nim);
            this.Controls.Add(this.label5);
            this.Controls.Add(this.label3);
            this.Controls.Add(this.label2);
            this.Controls.Add(this.cb_prodi);
            this.Controls.Add(this.cb_fakultas);
            this.Controls.Add(this.lbl_fak);
            this.Controls.Add(this.lbl_nama);
            this.Controls.Add(this.lbl_nim);
            this.Controls.Add(this.label1);
            this.Controls.Add(this.menuStrip1);
            this.MainMenuStrip = this.menuStrip1;
            this.Name = "Addmhs";
            this.Text = "Addmhs";
            this.Load += new System.EventHandler(this.Addmhs_Load);
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.Label lbl_nim;
        private System.Windows.Forms.Label lbl_nama;
        private System.Windows.Forms.Label lbl_fak;
        private System.Windows.Forms.MenuStrip menuStrip1;
        private System.Windows.Forms.ComboBox cb_fakultas;
        private System.Windows.Forms.ComboBox cb_prodi;
        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.Label label3;
        private System.Windows.Forms.Label label5;
        private System.Windows.Forms.TextBox txt_nim;
        private System.Windows.Forms.TextBox txt_nama;
        private System.Windows.Forms.TextBox txt_alamat;
        private System.Windows.Forms.TextBox txt_notel;
        private System.Windows.Forms.Button btn_save;
        private System.Windows.Forms.Button btn_back;
    }
}