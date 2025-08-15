using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Data.SqlClient;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace DA1N2
{
    public partial class FormThongBao : Form
    {
        public FormThongBao()
        {
            InitializeComponent();
            this.FormBorderStyle = FormBorderStyle.None;
            this.BackColor = Color.LimeGreen;
            this.TransparencyKey = Color.LimeGreen;
            this.StartPosition = FormStartPosition.Manual;
        }
        //Vẽ lại form để thõa mãn yêu cầu người dùng
        protected override void OnPaint(PaintEventArgs e)
        {
            base.OnPaint(e);

            Graphics g = e.Graphics;
            g.SmoothingMode = SmoothingMode.AntiAlias;

            int width = this.Width;
            int height = this.Height - 20;

            GraphicsPath path = new GraphicsPath();
            int radius = 20;
            Rectangle rect = new Rectangle(0, 0, width, height);
            path.AddArc(rect.X, rect.Y, radius, radius, 180, 90);
            path.AddArc(rect.Right - radius, rect.Y, radius, radius, 270, 90);
            path.AddArc(rect.Right - radius, rect.Bottom - radius, radius, radius, 0, 90);
            path.AddArc(rect.X, rect.Bottom - radius, radius, radius, 90, 90);
            path.CloseFigure();

            Point[] triangle = {
            new Point((width / 2 - 10) -80, height),
            new Point((width / 2 + 10) -80, height),
            new Point((width / 2) - 80, height + 20)
        };

            using (Brush b = new SolidBrush(Color.Teal))
            {
                g.FillPath(b, path);
                g.FillPolygon(b, triangle);
            }
        }
        //LOad các thông tin yêu cầu và add vào theo từng item như đã thiết kế trong ucPhucKhao
        private void FormThongBao_Load(object sender, EventArgs e)
        {
            //var tb1 = new ucPhucKhao
            //{
            //    TieuDe = "Phúc khảo điểm",
            //    SinhVien = "Nguyễn Đức Huy",
            //    MonHoc = "Hệ điều hành"
            //};
            //flowLayoutPanelThongBao.Controls.Add(tb1);

            //// Thêm thêm vài cái để test cuộn
            //var tb2 = new ucPhucKhao
            //{
            //    TieuDe = "Thông báo mới",
            //    SinhVien = "Lê Văn A",
            //    MonHoc = "Cấu trúc dữ liệu"
            //};
            //flowLayoutPanelThongBao.Controls.Add(tb2);


            string query = @"SELECT [Mã phiếu], [Mã sinh viên], [Môn], [Loại điểm], [Điểm hiện tại], [Tình trạng xử lý] FROM phieuPhucKhao";

            using (SqlConnection conn = new SqlConnection(phienLV.ConnectionString))
            {
                conn.Open();
                SqlCommand cmd = new SqlCommand(query, conn);
                SqlDataReader reader = cmd.ExecuteReader();
                while (reader.Read())
                {
                    ucPhucKhao uc = new ucPhucKhao
                    {
                        TieuDe = reader["Mã phiếu"].ToString(),
                        SinhVien = reader["Mã sinh viên"].ToString(),
                        MonHoc = reader["Môn"].ToString(),
                        LoaiDiem = reader["Loại điểm"].ToString(),
                        Diem = reader["Điểm hiện tại"].ToString(),
                        tinhTrang= reader["Tình trạng xử lý"].ToString()
                    };
                    flowLayoutPanelThongBao.Controls.Add(uc);
                }
                reader.Close();
            }
        }
    }
}
