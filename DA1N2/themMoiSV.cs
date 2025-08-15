using DevExpress.Xpo.DB.Helpers;
using DevExpress.XtraCharts.Native;
using DevExpress.XtraEditors;
using DevExpress.XtraRichEdit.Model;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Data.SqlClient;
using System.Drawing;
using System.Globalization;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using static System.Windows.Forms.VisualStyles.VisualStyleElement.ProgressBar;

namespace DA1N2
{
    public partial class themMoiSV : DevExpress.XtraEditors.XtraForm
    {
        string maNganh = null;
        string maHoSO = null;
        string maSinhVien = null;
        public themMoiSV()
        {
            InitializeComponent();
            wizardControl1.CancelClick += wizardControl1_CancelClick;
        }

        private void wizardControl1_FinishClick(object sender, CancelEventArgs e)
        {
            this.Close();
        }
        private void wizardControl1_CancelClick(object sender, CancelEventArgs e)
        {
            var result = MessageBox.Show("Bạn có chắc muốn hủy bỏ không?", "Xác nhận", MessageBoxButtons.YesNo, MessageBoxIcon.Question);
            if (result == DialogResult.Yes)
            {
                this.Close();
            }
            else
            {
                e.Cancel = true;
            }
        }

        private void wizardPage2_PageCommit(object sender, EventArgs e)
        {
            if (checkBox1.Checked)
            {
                using (SqlConnection conn = new SqlConnection(phienLV.ConnectionString))
                {
                    try
                    {
                        conn.Open();
                        string query = @"IF NOT EXISTS (SELECT 1 FROM hoSoSinhVien WHERE [Mã sinh viên] = @masv AND [Mã hồ sơ] = @mahs)
                                                BEGIN INSERT INTO hoSoSinhVien ([Mã sinh viên], [Mã hồ sơ], [Tên hồ sơ], [Ngày cập nhật], [Đã nộp]) 
                                                VALUES (@masv, @mahs, @tenHS, @ngayCN, @daNop)END";

                        using (SqlCommand cmd = new SqlCommand(query, conn))
                        {
                            cmd.Parameters.Add("@masv", SqlDbType.NVarChar, 50).Value = maSinhVien;
                            cmd.Parameters.Add("@mahs", SqlDbType.NVarChar, 50).Value = maHoSO;
                            cmd.Parameters.Add("@tenHS", SqlDbType.NVarChar, 50).Value = "Hồ sơ sinh viên";
                            cmd.Parameters.Add("@ngayCN", SqlDbType.DateTime).Value = DateTime.Now;
                            cmd.Parameters.Add("@daNop", SqlDbType.Bit).Value = true;

                            cmd.ExecuteNonQuery();
                        }
                    }
                    catch (Exception ex)
                    {
                        MessageBox.Show(ex.ToString());
                    }
                }
            }
        }
        public static string ChuyenTiengVietSangKhongDau(string input)
        {
            if (string.IsNullOrEmpty(input)) return input;

            string normalized = input.Normalize(NormalizationForm.FormD);

            StringBuilder sb = new StringBuilder();

            foreach (char c in normalized)
            {
                UnicodeCategory uc = CharUnicodeInfo.GetUnicodeCategory(c);
                if (uc != UnicodeCategory.NonSpacingMark)
                {
                    sb.Append(c);
                }
            }
            return sb.ToString().Normalize(NormalizationForm.FormC);
        }
        private void themMoiSV_Load(object sender, EventArgs e)
        {
            //MessageBox.Show(ChuyenTiengVietSangKhongDau("Huyền"));
            cbbNganhHoc.Properties.Items.Clear();
            using (SqlConnection conn = new SqlConnection(phienLV.ConnectionString))
            {
                try
                {
                    conn.Open();
                    string querry = "Select [Tên ngành] from chuyenNganh;";
                    using (SqlCommand cmd = new SqlCommand(querry, conn))
                    {
                        using (SqlDataReader reader = cmd.ExecuteReader())
                        {
                            while (reader.Read())
                            {
                                string isIT = reader["Tên ngành"]?.ToString();
                                if (!string.IsNullOrWhiteSpace(isIT))
                                {
                                    cbbNganhHoc.Properties.Items.Add(isIT);
                                }
                            }
                        }
                    }
                    string query2 = "SELECT COUNT(*) FROM sinhVien;";
                    using (SqlCommand cmd1 = new SqlCommand(query2, conn))
                    {
                        maHoSO = "HSSV22H20" + cmd1.ExecuteScalar().ToString();
                        if (maHoSO != null)
                        {
                            labelControl30.Text = "Mã hồ sơ sinh viên: " + maHoSO.ToString();
                        }
                    }
                }
                catch { }
            }
            if (cbbNganhHoc.Properties.Items.Count > 0 && !cbbNganhHoc.Properties.Items.Contains(cbbNganhHoc.Text))
            {
                cbbNganhHoc.SelectedIndex = 0;
            }
        }

        private void cbbNganhHoc_SelectedIndexChanged(object sender, EventArgs e)
        {
            string tenNganh = cbbNganhHoc.Text.Trim();
            using (SqlConnection conn = new SqlConnection(phienLV.ConnectionString))
            {
                try
                {
                    conn.Open();
                    string query = "SELECT [Mã ngành], [Thuộc khoa] FROM chuyenNganh WHERE [Tên ngành] = @tenNganh;";
                    using (SqlCommand cmd = new SqlCommand(query, conn))
                    {
                        cmd.Parameters.AddWithValue("@tenNganh", tenNganh);
                        using (SqlDataReader reader = cmd.ExecuteReader())
                        {
                            if (reader.Read())
                            {
                                maNganh = reader["Mã ngành"].ToString();
                                string thuocKhoa = reader["Thuộc khoa"].ToString();

                                lblMaNganh.Text = "Mã ngành*: " + maNganh;
                                lblThuocKhoa.Text = "Thuộc khoa: " + thuocKhoa;
                            }
                            else
                            {
                                MessageBox.Show("Không tìm thấy ngành phù hợp.");
                            }
                        }
                    }
                }
                catch (Exception ex)
                {
                    MessageBox.Show("Lỗi truy vấn: " + ex.Message);
                }
            }
            if (!string.IsNullOrEmpty(cbbKhoaHoc.Text.Trim()))
            {
                string khoaHoc = cbbKhoaHoc.Text.Trim();
                cbbLopDuKien.Properties.Items.Clear();
                using (SqlConnection conn = new SqlConnection(phienLV.ConnectionString))
                {
                    try
                    {
                        conn.Open();
                        string querry = "SELECT [Tên lớp] FROM [lopDanhNghia] where [Mã chuyên ngành] = @MCN and [Khóa]= @k";
                        using (SqlCommand cmd = new SqlCommand(querry, conn))
                        {
                            cmd.Parameters.AddWithValue("@MCN", maNganh);
                            cmd.Parameters.AddWithValue("@k", khoaHoc);
                            using (SqlDataReader reader = cmd.ExecuteReader())
                            {
                                while (reader.Read())
                                {
                                    cbbLopDuKien.Properties.Items.Add(reader["Tên lớp"].ToString());
                                }
                            }
                        }
                    }
                    catch { }
                }
                if (cbbLopDuKien.Properties.Items.Count > 0 && !cbbLopDuKien.Properties.Items.Contains(cbbLopDuKien.Text))
                {
                    cbbLopDuKien.SelectedIndex = 0;
                }
            }
        }
        private void cbbKhoaHoc_SelectedIndexChanged(object sender, EventArgs e)
        {
            string khoaHoc = cbbKhoaHoc.Text.Trim();
            cbbLopDuKien.Properties.Items.Clear();
            if(!string.IsNullOrEmpty(maNganh) && !string.IsNullOrEmpty(khoaHoc))
            {
                using (SqlConnection conn = new SqlConnection(phienLV.ConnectionString))
                {
                    try
                    {
                        conn.Open();
                        string querry = "SELECT [Tên lớp] FROM [lopDanhNghia] where [Mã chuyên ngành] = @MCN and [Khóa]= @k";
                        using (SqlCommand cmd = new SqlCommand(querry, conn))
                        {
                            cmd.Parameters.AddWithValue("@MCN", maNganh);
                            cmd.Parameters.AddWithValue("@k", khoaHoc);
                            using (SqlDataReader reader = cmd.ExecuteReader())
                            {
                                while (reader.Read())
                                {
                                    cbbLopDuKien.Properties.Items.Add(reader["Tên lớp"].ToString());
                                }
                            }
                        }
                    }
                    catch { }
                }
                if (cbbLopDuKien.Properties.Items.Count > 0 && !cbbLopDuKien.Properties.Items.Contains(cbbLopDuKien.Text))
                {
                    cbbLopDuKien.SelectedIndex = 0;
                }
            }
        }
        
        private void cbbLopDuKien_SelectedIndexChanged(object sender, EventArgs e)
        {
            string tenLop = cbbLopDuKien.Text.Trim();
            if (!string.IsNullOrEmpty(maNganh) & !string.IsNullOrEmpty(maHoSO) & !string.IsNullOrEmpty(tenLop))
            {
                using (SqlConnection conn = new SqlConnection(phienLV.ConnectionString))
                {
                    try
                    {
                        conn.Open();
                        string query = "SELECT count (*) FROM sinhVien where [Tên lớp] = @tenLop";
                        using (SqlCommand cmd1 = new SqlCommand(query, conn))
                        {
                            cmd1.Parameters.AddWithValue("@tenLop", tenLop);
                            int soLuong = Convert.ToInt32(cmd1.ExecuteScalar());
                            string sttInLop = soLuong.ToString("D2");
                            if (maHoSO != null)
                            {
                                maSinhVien = "22" + maNganh + sttInLop;
                                txtMSV.Text = maSinhVien;
                            }
                        }
                    }
                    catch
                    {

                    }
                }
            }
        }

        private void wizardControl1_NextClick(object sender, DevExpress.XtraWizard.WizardCommandButtonClickEventArgs e)
        {
            if (wizardControl1.SelectedPage == wizardPage1)
            {
                if (string.IsNullOrWhiteSpace(txtHoVaTenDem.Text) ||
                    string.IsNullOrWhiteSpace(txtTen.Text) ||
                    string.IsNullOrWhiteSpace(dateNgaySinh.Text) ||
                    string.IsNullOrWhiteSpace(cbbGioiTinh.Text) ||
                    string.IsNullOrWhiteSpace(cbbTinh.Text))
                {
                    MessageBox.Show("Vui lòng nhập đầy đủ các trường bắt buộc.", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    e.Handled = true;
                }
            }
            if (wizardControl1.SelectedPage == wizardPage2)
            {
                if (string.IsNullOrWhiteSpace(cbbLopDuKien.Text) ||
                    string.IsNullOrWhiteSpace(cbbNganhHoc.Text) ||
                    string.IsNullOrWhiteSpace(cbbKhoaHoc.Text))
                {
                    MessageBox.Show("Vui lòng nhập đầy đủ các trường bắt buộc.", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    e.Handled = true;
                }
                else
                {
                    string nganhHoc = cbbNganhHoc.Text.Trim();
                    string hoTen = txtHoVaTenDem.Text.Trim() + " " + txtTen.Text.Trim();
                    DateTime ngayS = dateNgaySinh.DateTime;
                    string gioiTinhS = cbbGioiTinh.Text.Trim();
                    string queQuanS = cbbTinh.Text.Trim();
                    string tenLop = cbbLopDuKien.Text.Trim();
                    try
                    {
                        using (SqlConnection conn = new SqlConnection(phienLV.ConnectionString))
                        {
                            conn.Open();
                            string querry = @"INSERT INTO sinhVien
                     VALUES (@masv, @hoten, @gioitinh, @quequan, @ngaysinh, @lop, @manganh, @matkhau, @trangthai)";
                            using (SqlCommand cmd = new SqlCommand(querry, conn))
                            {
                                cmd.Parameters.AddWithValue("@masv", maSinhVien);
                                cmd.Parameters.AddWithValue("@hoten", hoTen);
                                cmd.Parameters.AddWithValue("@gioitinh", gioiTinhS);
                                cmd.Parameters.AddWithValue("@quequan", queQuanS);
                                cmd.Parameters.AddWithValue("@ngaysinh", ngayS);
                                cmd.Parameters.AddWithValue("@lop", tenLop);
                                cmd.Parameters.AddWithValue("@manganh", maNganh);
                                cmd.Parameters.AddWithValue("@matkhau", ChuyenTiengVietSangKhongDau(txtTen.Text.Trim()) + "@" + maSinhVien.Substring(maSinhVien.Length - 4));
                                cmd.Parameters.AddWithValue("@trangthai", "Tân sinh viên");
                                cmd.ExecuteNonQuery();
                            }
                        }
                    }
                    catch (Exception ex)
                    {
                        MessageBox.Show(ex.ToString());
                    }
                }
            }
        }
    }
}