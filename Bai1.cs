using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace Lab2
{
    public partial class Bai1: Form
    {
        string path;
        public Bai1()
        {
            InitializeComponent();
            
        }

        private void btnDocFile_Click(object sender, EventArgs e)
        {
            try
            {
                path = Path.Combine(Application.StartupPath, @"..\..\Input-Output\input1.txt");
                path = Path.GetFullPath(path);
                using (StreamReader reader = new StreamReader(path))
                {
                    richTextBoxKQ.Text = reader.ReadToEnd();
                }
            }
            catch (Exception ex) 
            {
                MessageBox.Show($"Lỗi đọc file: {ex.Message}");
            }
        }

        private void btnGhiFile_Click(object sender, EventArgs e)
        {
            try
            {
                path = Path.Combine(Application.StartupPath, @"..\..\Input-Output\output1.txt");
                path = Path.GetFullPath(path);
                using (StreamWriter writer = new StreamWriter(path))
                {
                    writer.Write(richTextBoxKQ.Text.ToUpper());

                }
                MessageBox.Show("Đã ghi file thành công!");
            }
            catch (Exception ex) 
            {
                MessageBox.Show($"Lỗi ghi file: {ex.Message}");
            }
        }

        private void btnThoat_Click(object sender, EventArgs e)
        {
            this.Close();
        }
    }
}
