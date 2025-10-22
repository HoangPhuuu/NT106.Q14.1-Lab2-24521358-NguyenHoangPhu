using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.IO;
using System.Linq;
using System.Runtime.Serialization.Formatters.Binary;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using System.Xml.Linq;

namespace Lab2
{
    
    public partial class Bai4: Form
    {
        List<Student> students = new List<Student>();
        List<Student> readList = new List<Student>();
        int currentIndex = 0;
        string inputPath = Path.Combine(Application.StartupPath, @"..\..\Input-Output\input4.txt");
        string outputPath = Path.Combine(Application.StartupPath, @"..\..\Input-Output\output4.txt");
        public Bai4()
        {
            InitializeComponent();
        }

        private void btnAdd_Click(object sender, EventArgs e)
        {
            try
            {
                string name = txtName.Text.Trim();
                string mssv = txtMSSV.Text.Trim();
                string phone = txtPhone.Text.Trim();
                string c1 = txtC1.Text.Trim();
                string c2 = txtC2.Text.Trim();
                string c3 = txtC3.Text.Trim();

                if (!CheckInput(name, mssv, phone, c1, c2, c3))
                    return;
                Student s = new Student
                {
                    Name = name,
                    MSSV = mssv,
                    Phone = phone,
                    Course1 = float.Parse(c1),
                    Course2 = float.Parse(c2),
                    Course3 = float.Parse(c3)
                };
                s.ComputeAverage();

                students.Add(s);

                listBoxKQ.Items.Add("Name: " + s.Name);
                listBoxKQ.Items.Add("MSSV: " + s.MSSV);
                listBoxKQ.Items.Add("Phone: " + s.Phone);
                listBoxKQ.Items.Add("Course 1: " + s.Course1);
                listBoxKQ.Items.Add("Course 2: " + s.Course2);
                listBoxKQ.Items.Add("Course 3: " + s.Course3);
                listBoxKQ.Items.Add("-----------------------------\n");

                ClearInput();
            }
            catch
            {
                MessageBox.Show("Vui lòng nhập đúng dữ liệu!","Lỗi");
            }
        }
        

        private void btnWrite_Click(object sender, EventArgs e)
        {
            try
            {
                using (FileStream fs = new FileStream(inputPath, FileMode.Create, FileAccess.Write))
                {
                    BinaryFormatter bf = new BinaryFormatter();
                    bf.Serialize(fs, students);
                }

                MessageBox.Show("Đã ghi file thành công!");
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi khi ghi file: " + ex.Message, "Lỗi");
            }
        }

        private void btnRead_Click(object sender, EventArgs e)
        {
            try
            {
                if (!File.Exists(inputPath))
                {
                    MessageBox.Show("Không tìm thấy file input4.txt");
                    return;
                }

                using (FileStream fs = new FileStream(inputPath, FileMode.Open, FileAccess.Read))
                {
                    BinaryFormatter bf = new BinaryFormatter();
                    readList = (List<Student>)bf.Deserialize(fs);
                }


                if (readList.Count > 0)
                {
                    currentIndex = 0;
                    ShowStudent(readList[currentIndex]);
                    lblIndex.Text = "1";
                }
                else MessageBox.Show("File rỗng!");
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi khi đọc file: " + ex.Message);
            }
        }

        private void btnBack_Click(object sender, EventArgs e)
        {
            if (readList.Count == 0) return;
            if (currentIndex > 0)
            {
                currentIndex--;
                ShowStudent(readList[currentIndex]);
                lblIndex.Text = (currentIndex + 1).ToString();
            }
        }

        private void btnNext_Click(object sender, EventArgs e)
        {
            if (readList.Count == 0) return;
            if (currentIndex < readList.Count - 1)
            {
                currentIndex++;
                ShowStudent(readList[currentIndex]);
                lblIndex.Text = (currentIndex + 1).ToString();
            }
        }
        private void ShowStudent(Student s)
        {
            txtNameKQ.Text = s.Name;
            txtMSSVKQ.Text = s.MSSV;
            txtPhoneKQ.Text = s.Phone;
            txtC1KQ.Text = s.Course1.ToString();
            txtC2KQ.Text = s.Course2.ToString();
            txtC3KQ.Text = s.Course3.ToString();
            txtAvgKQ.Text = s.Average.ToString("0.00");
        }
        private void ClearInput()
        {
            txtName.Clear();
            txtMSSV.Clear();
            txtPhone.Clear();
            txtC1.Clear();
            txtC2.Clear();
            txtC3.Clear();
        }
        private bool CheckInput(string name, string mssv, string phone, string c1, string c2, string c3)
        {
            if (string.IsNullOrWhiteSpace(name) ||
                string.IsNullOrWhiteSpace(mssv) ||
                string.IsNullOrWhiteSpace(phone) ||
                string.IsNullOrWhiteSpace(c1) ||
                string.IsNullOrWhiteSpace(c2) ||
                string.IsNullOrWhiteSpace(c3))
            {
                MessageBox.Show("Vui lòng nhập đầy đủ thông tin!", "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return false;
            }

            if (!CheckMSSV(mssv)) return false;
            if (!CheckPhone(phone)) return false;
            if (!CheckScore(c1, c2, c3)) return false;

            return true;
        }
        private bool CheckMSSV(string mssv)
        {
            if (!System.Text.RegularExpressions.Regex.IsMatch(mssv, @"^\d{8}$"))
            {
                MessageBox.Show("Mã số sinh viên phải là 8 chữ số!","Lỗi", MessageBoxButtons.OK,MessageBoxIcon.Warning);
                return false;
            }
            return true;
        }
        private bool CheckPhone(string phone)
        {
            if (!System.Text.RegularExpressions.Regex.IsMatch(phone, @"^0\d{9}$"))
            {
                MessageBox.Show("Số điện thoại phải có 10 chữ số và bắt đầu bằng 0!", "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return false;
            }
            return true;
        }
        private bool CheckScore(string c1, string c2, string c3)
        {
            bool ok1 = float.TryParse(c1, out float course1);
            bool ok2 = float.TryParse(c2, out float course2);
            bool ok3 = float.TryParse(c3, out float course3);

            if (!ok1 || !ok2 || !ok3 ||
                course1 < 0 || course1 > 10 ||
                course2 < 0 || course2 > 10 ||
                course3 < 0 || course3 > 10)
            {
                MessageBox.Show("Điểm các học phần phải là số từ 0 đến 10!", "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return false;
            }

            return true;
        }
        private void btnDelete_Click(object sender, EventArgs e)
        {
            ClearInput();
        }
    }

    [Serializable]
    public class Student
    {
        public string Name { get; set; }
        public string MSSV { get; set; }
        public string Phone { get; set; }
        public float Course1 { get; set; }
        public float Course2 { get; set; }
        public float Course3 { get; set; }
        public float Average { get; set; }

        public void ComputeAverage()
        {
            Average = (Course1 + Course2 + Course3) / 3f;
        }

        public override string ToString()
        {
            return $"{Name}\n\r{MSSV}\n\r{Phone}\n\r{Course1}\n\r{Course2}\n\r{Course3}\n\r{Average}\n\r";
        }
    }
}
