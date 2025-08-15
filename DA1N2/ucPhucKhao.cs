using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace DA1N2
{
    public partial class ucPhucKhao : UserControl
    {
        public ucPhucKhao()
        {
            InitializeComponent();
        }

        public string TieuDe
        {
            get => lblMaPhieu.Text;
            set => lblMaPhieu.Text = "Mã phiếu: " + value;
        }

        public string SinhVien
        {
            get => lblSV.Text;
            set => lblSV.Text = "Mã sinh viên: " + value;
        }

        public string MonHoc
        {
            get => lblMon.Text;
            set => lblMon.Text = "Môn phúc khảo: " + value;
        }
        public string tinhTrang
        {
            get => hyperlinkLabelControl1.Text;
            set => hyperlinkLabelControl1.Text = value;
        }

        private string loaiDiem;
        private string diem;

        public string LoaiDiem
        {
            get => loaiDiem;
            set
            {
                loaiDiem = value;
                UpdateLoaiDiemText();
            }
        }

        public string Diem
        {
            get => diem;
            set
            {
                diem = value;
                UpdateLoaiDiemText();
            }
        }

        private void UpdateLoaiDiemText()
        {
            lblLoaiDiem.Text = $"{loaiDiem}: {diem}";
        }
        
        private void simpleButton1_Click(object sender, EventArgs e)
        {
            if (!string.IsNullOrEmpty(TieuDe))
            {
                string maPhieu = TieuDe.Replace("Mã phiếu: ", "").Trim();
                chiTieetPhucKhao ctpk1 = new chiTieetPhucKhao();
                ctpk1.MaPhieuPK = maPhieu;
                ctpk1.Show();
                foreach (Form openForm in Application.OpenForms)
                {
                    if (openForm is FormThongBao)
                    {
                        openForm.Close();
                        break;
                    }
                }
            }
        }
        
    }

}
