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
using static System.Windows.Forms.VisualStyles.VisualStyleElement;

namespace Lab2
{
    public partial class Bai5: Form
    {
        class Phim
        {
            public string Ten { get; set; }
            public decimal GiaVeChuan { get; set; }
            public int Phong { get; set; }
            public List<string> GheDaBan { get; set; } = new List<string>();

            public int TongGhe => 15; // A1-5, B1-5, C1-5
            public int SoVeBan => GheDaBan.Count;
            public int SoVeTon => TongGhe - SoVeBan;
            public decimal DoanhThu => GheDaBan.Sum(g => TinhGiaVe(g));

            private decimal TinhGiaVe(string ghe)
            {
                if (string.IsNullOrEmpty(ghe)) return 0;
                string hang = ghe.Substring(0, 1).ToUpper();
                int so = int.Parse(ghe.Substring(1));

                if ((hang == "A" && (so == 1 || so == 5)) || (hang == "C" && (so == 1 || so == 5)))
                    return GiaVeChuan / 4; // vé vớt
                else if (hang == "B" && (so == 2 || so == 3 || so == 4))
                    return GiaVeChuan * 2; // VIP
                else
                    return GiaVeChuan; // vé thường
            }
        }

        List<Phim> dsPhim = new List<Phim>();
        string inputPath = Path.GetFullPath(Path.Combine(Application.StartupPath, @"..\..\Input-Output\input5.txt"));
        string outputPath = Path.GetFullPath(Path.Combine(Application.StartupPath, @"..\..\Input-Output\output5.txt"));

        public Bai5()
        {
            InitializeComponent();
        }

        private void Bai5_Load(object sender, EventArgs e)
        {
            progressBar1.Minimum = 0;
            progressBar1.Maximum = 100;
            progressBar1.Value = 0;

            btnXuatFile.Enabled = false;
        }


        private void btnBanVe_Click(object sender, EventArgs e)
        {
            DocFileInput(); 
            Random rd = new Random();

            foreach (var p in dsPhim)
            {
                p.GheDaBan.Clear();
                var dsGhe = TaoDanhSachGhe();
                int soVe = rd.Next(3, 6); // bán ngẫu nhiên 3-6 vé
                for (int i = 0; i < soVe; i++)
                {
                    string ghe = dsGhe[rd.Next(dsGhe.Count)];
                    if (!p.GheDaBan.Contains(ghe))
                        p.GheDaBan.Add(ghe);
                }
            }

            HienThiDanhSach();
            btnXuatFile.Enabled = true;
            MessageBox.Show("Đã bán vé thành công!");
            
        }

        // Khi bấm nút Xuất file
        private async void btnXuatFile_Click(object sender, EventArgs e)
        {
            if (dsPhim.Count == 0)
            {
                MessageBox.Show("Chưa có dữ liệu phim! Vui lòng bấm 'Bán vé' trước khi xuất file.",
                                "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }
            await Task.Run(() => XuatFileThongKe());
        }

        
        // Đọc file input5.txt
        private void DocFileInput()
        {
            dsPhim.Clear();
            try
            {
                string[] lines = File.ReadAllLines(inputPath);
                for (int i = 0; i < lines.Length; i += 3)
                {
                    if (i + 2 >= lines.Length) break;
                    string ten = lines[i].Trim();
                    decimal gia = decimal.Parse(lines[i + 1].Trim());
                    int phong = int.Parse(lines[i + 2].Trim());
                    dsPhim.Add(new Phim { Ten = ten, GiaVeChuan = gia, Phong = phong });
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi đọc file input5.txt: " + ex.Message, "Lỗi" , MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        // Hiển thị danh sách phim
        private void HienThiDanhSach()
        {
            txtInput.Clear();
            txtInput.AppendText("=== DANH SACH PHIM ===\r\n\r\n");

            foreach (var p in dsPhim)
            {
                txtInput.AppendText($"Phim: {p.Ten}\r\n");
                txtInput.AppendText($"  Giá vé chuẩn: {p.GiaVeChuan:N0} VND\r\n");
                txtInput.AppendText($"  Phòng chiếu: {p.Phong}\r\n");
                txtInput.AppendText($"  Số vé bán: {p.SoVeBan}\r\n");
                txtInput.AppendText($"  Số vé tồn: {p.SoVeTon}\r\n");
                txtInput.AppendText($"  Doanh thu: {p.DoanhThu:N0} VND\r\n");

                if (p.GheDaBan.Count > 0)
                    txtInput.AppendText($"  Ghế đã bán: {string.Join(", ", p.GheDaBan)}\r\n");

                txtInput.AppendText("\r\n");
            }
            txtInput.SelectionStart = 0;
            txtInput.ScrollToCaret();
        }

        private List<string> TaoDanhSachGhe()
        {
            var ds = new List<string>();
            foreach (var hang in new[] { "A", "B", "C" })
                for (int i = 1; i <= 5; i++)
                    ds.Add($"{hang}{i}");
            return ds;
        }
        private void XuatFileThongKe()
        {
            try
            {
                var thongKe = dsPhim
                    .OrderByDescending(p => p.DoanhThu)
                    .Select((p, i) => new
                    {
                        p.Ten,
                        p.SoVeBan,
                        p.SoVeTon,
                        TyLe = (decimal)p.SoVeBan / p.TongGhe * 100,
                        p.DoanhThu,
                        XepHang = i + 1
                    }).ToList();

                using (StreamWriter sw = new StreamWriter(outputPath))
                {
                    sw.WriteLine("=== THONG KE PHONG VE ===");
                    int progress = 0;
                    foreach (var tk in thongKe)
                    {
                        sw.WriteLine($"Phim: {tk.Ten}");
                        sw.WriteLine($"  Số vé bán: {tk.SoVeBan}");
                        sw.WriteLine($"  Số vé tồn: {tk.SoVeTon}");
                        sw.WriteLine($"  Tỷ lệ bán: {tk.TyLe:F2}%");
                        sw.WriteLine($"  Doanh thu: {tk.DoanhThu:N0} VND");
                        sw.WriteLine($"  Xếp hạng: {tk.XepHang}");
                        sw.WriteLine();

                        progress += 25;
                        if (progress > 100) progress = 100;
                        this.Invoke(new Action(() => progressBar1.Value = progress));
                        System.Threading.Thread.Sleep(250);
                    }
                }
                this.Invoke(new Action(() =>
                {
                    txtOutput.Clear();
                    txtOutput.AppendText("=== KET QUA THONG KE ===\r\n\r\n");

                    foreach (var tk in thongKe)
                    {
                        txtOutput.AppendText($"Phim: {tk.Ten}\r\n");
                        txtOutput.AppendText($"  Số vé bán: {tk.SoVeBan}\r\n");
                        txtOutput.AppendText($"  Số vé tồn: {tk.SoVeTon}\r\n");
                        txtOutput.AppendText($"  Tỷ lệ bán: {tk.TyLe:F2}%\r\n");
                        txtOutput.AppendText($"  Doanh thu: {tk.DoanhThu:N0} VND\r\n");
                        txtOutput.AppendText($"  Xếp hạng doanh thu: {tk.XepHang}\r\n\r\n");
                    }

                    progressBar1.Value = 100;
                    MessageBox.Show("Đã xuất file thành công!");
                    txtOutput.SelectionStart = 0;
                    txtOutput.ScrollToCaret();
                }));
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi ghi file output5.txt: " + ex.Message);
            }
        }

    }
}
