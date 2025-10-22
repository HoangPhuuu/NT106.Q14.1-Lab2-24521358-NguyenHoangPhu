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
    public partial class Bai7 : Form
    {
        public Bai7()
        {
            InitializeComponent();
            LoadRootDrives();
        }

        // Hàm tải các ổ đĩa gốc (C:\, D:\, E:\,...)
        private void LoadRootDrives()
        {
            treeView1.Nodes.Clear();
            foreach (DriveInfo drive in DriveInfo.GetDrives())
            {
                TreeNode node = new TreeNode(drive.Name);
                node.Tag = drive.Name;
                node.Nodes.Add("..."); // đánh dấu có thể mở rộng
                treeView1.Nodes.Add(node);
            }
        }

        // Khi mở rộng 1 node → nạp thư mục con
        private void treeView1_BeforeExpand(object sender, TreeViewCancelEventArgs e)
        {
            try
            {
                TreeNode node = e.Node;
                node.Nodes.Clear();

                string path = node.Tag.ToString();

                // Thư mục con
                string[] dirs = Directory.GetDirectories(path);
                foreach (string dir in dirs)
                {
                    TreeNode child = new TreeNode(Path.GetFileName(dir));
                    child.Tag = dir;
                    child.Nodes.Add("...");
                    node.Nodes.Add(child);
                }

                // File con
                string[] files = Directory.GetFiles(path);
                foreach (string file in files)
                {
                    TreeNode child = new TreeNode(Path.GetFileName(file));
                    child.Tag = file;
                    node.Nodes.Add(child);
                }
            }
            catch { }
        }

        // Khi nhấp chọn file/thư mục
        private void treeView1_AfterSelect(object sender, TreeViewEventArgs e)
        {
            string path = e.Node.Tag.ToString();

            if (File.Exists(path))
            {
                ShowFileContent(path);
            }
        }

        // Khi nhấp đúp vào thư mục → mở node
        private void treeView1_NodeMouseDoubleClick(object sender, TreeNodeMouseClickEventArgs e)
        {
            string path = e.Node.Tag.ToString();
            if (Directory.Exists(path))
            {
                e.Node.Expand();
            }
        }

        //  Hiển thị nội dung file
        private void ShowFileContent(string path)
        {
            try
            {

                pictureBox1.Visible = false;
                txtContent.Visible = true;
                txtContent.Clear();

                string ext = Path.GetExtension(path).ToLower();

                // Nếu là ảnh
                if (ext == ".jpg" || ext == ".jpeg" || ext == ".png" || ext == ".bmp" || ext == ".gif" || ext == ".tiff")
                {
                    pictureBox1.Visible = true;
                    txtContent.Visible = false;

                    if (pictureBox1.Image != null)
                    {
                        pictureBox1.Image.Dispose();
                        pictureBox1.Image = null;
                    }

                    pictureBox1.Image = Image.FromFile(path);
                }
                // Nếu là file văn bản
                else if (IsTextFile(ext))
                {
                    txtContent.Visible = true;
                    pictureBox1.Visible = false;

                    txtContent.Text = File.ReadAllText(path);
                }
                // Còn lại mở bằng ứng dụng mặc định
                else
                {
                    txtContent.Text = $"[Mở file bằng ứng dụng mặc định...]";
                    System.Diagnostics.Process.Start(path);
                }
            }
            catch (Exception ex)
            {
                txtContent.Text = "Lỗi khi mở file: " + ex.Message;
            }
        }

        // Hàm phụ để nhận biết file text
        private bool IsTextFile(string ext)
        {
            string[] textExt = {
        ".txt", ".csv", ".log", ".xml", ".json", ".html", ".htm",
        ".css", ".js", ".cs", ".cpp", ".h", ".java", ".sql", ".ini"
    };
            return Array.Exists(textExt, e => e == ext);
        }

    }
}
