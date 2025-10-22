using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.IO;
using System.Linq;
using System.Security.Policy;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using System.Xml.Linq;

namespace Lab2
{
    public partial class Bai2: Form
    {
        string path;
        public Bai2()
        {
            InitializeComponent();
            path = Path.Combine(Application.StartupPath, @"..\..\Input-Output\input2.txt");
            path = Path.GetFullPath(path);
        }

        private void btnDocFile_Click(object sender, EventArgs e)
        {
            try
            {
                using (FileStream fs = new FileStream(path, FileMode.Open, FileAccess.Read))
                {

                    StreamReader reader = new StreamReader(fs);
                    string content = reader.ReadToEnd();

                
                    FileInfo fi = new FileInfo(path);
                    string fileName = fi.Name;      
                    string url = fi.FullName; 
                    string fileSize = fi.Length + " bytes";

       
                    int lineCount = content.Split('\n').Length;
                    int wordCount = content.Split(new char[] { ' ', '\t', '\r', '\n' },
                        StringSplitOptions.RemoveEmptyEntries).Length;
                    int charCount = content.Length;

                    txtName.Text = fileName;
                    txtSize.Text = fileSize;
                    txtURL.Text = url;
                    txtLine.Text = lineCount.ToString();
                    txtWord.Text = wordCount.ToString();
                    txtChar.Text = charCount.ToString();
                    richTextBoxKQ.Text = content;
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi đọc file: " + ex.Message,"Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btnThoat_Click(object sender, EventArgs e)
        {
            this.Close();
        }
    }
}
