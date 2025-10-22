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
    public partial class Bai3 : Form
    {
        string inputPath, outputPath;
        public Bai3()
        {
            InitializeComponent();
            inputPath = Path.GetFullPath(Path.Combine(Application.StartupPath, @"..\..\Input-Output\input3.txt"));
            outputPath = Path.GetFullPath(Path.Combine(Application.StartupPath, @"..\..\Input-Output\output3.txt"));
        }

        private void btnDocFile_Click(object sender, EventArgs e)
        {
            try
            {
                using (FileStream fs = new FileStream(inputPath, FileMode.Open, FileAccess.Read))
                using (StreamReader sr = new StreamReader(fs))
                {
                    txtInput.Text = sr.ReadToEnd();
                }
                btnTinh.Enabled = true;
                MessageBox.Show("Đọc file thành công!", "Thông báo");
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi! Không đọc được file." + ex.Message, "Lỗi");
            }
        }

        private void btnTinh_Click(object sender, EventArgs e)
        {
            try
            {   if (string.IsNullOrWhiteSpace(txtInput.Text))
                {
                    MessageBox.Show("Chưa có dữ liệu!", "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    return;
                }
                using (StreamReader sr = new StreamReader(inputPath, Encoding.UTF8))
                using (StreamWriter sw = new StreamWriter(outputPath, false, Encoding.UTF8))
                {
                    string[] results = Calc(sr);
                    foreach (string line in results)
                        sw.WriteLine(line);
                }
                txtOutput.Text = File.ReadAllText(outputPath);
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi: " + ex.Message);
            }
        }

        private void btnThoat_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private string[] Calc(StreamReader sr)
        {
            List<string> output = new List<string>();
            string[] lines = sr.ReadToEnd().Split(new[] { '\r', '\n' }, StringSplitOptions.RemoveEmptyEntries);

            foreach (string line in lines)
            {
                string expr = line.Trim();
                if (string.IsNullOrEmpty(expr)) continue;

                
                string[] tokens = expr.Split(new char[] { '+', '-', '*', '/' }, StringSplitOptions.RemoveEmptyEntries);
                List<decimal> numbers = new List<decimal>();
                List<char> ops = new List<char>();

                foreach (char c in expr)
                    if ("+-*/".Contains(c))
                        ops.Add(c);

                foreach (string token in tokens)
                {

                    if (decimal.TryParse(token, out decimal num))

                        numbers.Add(num);
                    else
                    {
                        MessageBox.Show("Dữ liệu không hợp lệ trong biểu thức: " + expr, "Lỗi", MessageBoxButtons.OK,MessageBoxIcon.Error);
                        return new string[] { };
                    }
                }

                decimal result = numbers[0];
                for (int i = 1; i < numbers.Count; i++)
                {
                    switch (ops[i - 1])
                    {
                        case '+': result += numbers[i]; break;
                        case '-': result -= numbers[i]; break;
                        case '*': result *= numbers[i]; break;
                        case '/': result /= numbers[i]; break;
                    }
                }

                output.Add($"{expr} = {result}");
            }

            return output.ToArray();
        }
    }
}
    

