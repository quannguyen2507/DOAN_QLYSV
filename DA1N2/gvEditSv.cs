using DevExpress.XtraEditors;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Data.SqlClient;
using System.Drawing;
using System.Globalization;
using System.Linq;
using System.Security.RightsManagement;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace DA1N2
{
    public partial class gvEditSv : DevExpress.XtraEditors.XtraForm
    {
        private string manganh;
        public string MaSinhVien { get; set; }
        public gvEditSv()
        {
            InitializeComponent();
        }

        private void gvEditSv_Load(object sender, EventArgs e)
        {
            labMSV.Text = "Mã sinh viên: " + MaSinhVien;
            using (SqlConnection conn = new SqlConnection(phienLV.ConnectionString))
            {
                string query = @"SELECT sv.[Mã sinh viên], sv.[Họ và tên], sv.[Giới tính], sv.[Ngày sinh], sv.[Quê quán], sv.[Tên lớp],sv.[Trạng thái],
                        ld.[Khóa], cn.[Tên ngành], cn.[Thuộc khoa] FROM sinhVien sv JOIN lopDanhNghia ld ON sv.[Tên lớp] = ld.[Tên lớp]
                        JOIN chuyenNganh cn ON ld.[Mã chuyên ngành] = cn.[Mã ngành] WHERE sv.[Mã sinh viên] = @maSV";

                SqlCommand cmd = new SqlCommand(query, conn);
                cmd.Parameters.AddWithValue("@maSV", MaSinhVien);

                conn.Open();
                SqlDataReader reader = cmd.ExecuteReader();

                if (reader.Read())
                {
                    cbbKhoaHoc.SelectedItem = reader["Khóa"].ToString();
                    cbbKhoa.SelectedItem = reader["Thuộc khoa"].ToString();
                    cbbChuyenNganh.SelectedItem = reader["Tên ngành"].ToString();
                    cbbLDN.SelectedItem = reader["Tên lớp"].ToString();
                    txtHoVaTen.Text = reader["Họ và tên"].ToString();
                    cbbGioiTinh.SelectedItem = reader["Giới tính"].ToString();
                    txtEmail.Text = taoEmail(reader["Họ và tên"].ToString(), reader["Tên lớp"].ToString());
                    dateNgaySinh.DateTime = (DateTime)reader["Ngày sinh"];
                    cbbQueQuan.SelectedItem = reader["Quê quán"].ToString();
                    cbbTrangThai.SelectedItem = reader["Trạng thái"].ToString();
                }

                reader.Close();
            }
        }
        string taoEmail(string ten, string lop)
        {
            if (string.IsNullOrWhiteSpace(ten)) return "";

            string[] parts = ten.Trim().Split(' ');

            string normalized = parts[parts.Length - 1].Normalize(NormalizationForm.FormD);

            StringBuilder sb = new StringBuilder();

            foreach (char c in normalized)
            {
                UnicodeCategory uc = CharUnicodeInfo.GetUnicodeCategory(c);
                if (uc != UnicodeCategory.NonSpacingMark)
                {
                    sb.Append(c);
                }
            }
            return (sb.ToString().Normalize(NormalizationForm.FormC) + "." + lop + "@sv.uneti.edu.vn");
        }

        private void checkButton2_CheckedChanged(object sender, EventArgs e)
        {
            this.Close();
        }

        private void cbbKhoaHoc_SelectedValueChanged(object sender, EventArgs e)
        {
            int khoa;
            int.TryParse(cbbKhoaHoc.Text.Trim(), out khoa);
            switch (khoa)
            {
                case 15:
                    txtNienKhoa.Text = "2021-2025";
                    break;
                case 16:
                    txtNienKhoa.Text = "2022-2026";
                    break;
                case 17:
                    txtNienKhoa.Text = "2023-2027";
                    break;
                case 18:
                    txtNienKhoa.Text = "2024-2028";
                    break;
            }
        }

        private void cbbKhoa_SelectedIndexChanged(object sender, EventArgs e)
        {
            cbbChuyenNganh.Properties.Items.Clear();
            cbbLDN.Text = "";
            cbbChuyenNganh.Text = "";
            string KhoaDC = cbbKhoa.Text.Trim();
            using (SqlConnection conn = new SqlConnection(phienLV.ConnectionString))
            {
                try
                {
                    conn.Open();
                    string querry = @"select [Tên ngành],[Mã ngành] FROM [chuyenNganh] where [Thuộc khoa] like @khoa";
                    using (SqlCommand cmd1 = new SqlCommand(querry, conn))
                    {
                        cmd1.Parameters.AddWithValue("@khoa", KhoaDC);
                        using (SqlDataReader reader1 = cmd1.ExecuteReader())
                        {

                            while (reader1.Read())
                            {
                                string tennganh = reader1["Tên ngành"]?.ToString();
                                if (!string.IsNullOrWhiteSpace(tennganh))
                                {
                                    cbbChuyenNganh.Properties.Items.Add(tennganh);
                                }
                            }
                        }
                    }
                }
                catch
                {

                }
            }
        }

        private void cbbChuyenNganh_SelectedIndexChanged(object sender, EventArgs e)
        {
            cbbLDN.Text = "";
            cbbLDN.Properties.Items.Clear();
            string nganhDC = cbbChuyenNganh.Text.Trim();
            if (string.IsNullOrEmpty(cbbKhoaHoc.Text.Trim()))
            {
                MessageBox.Show("Chọn khóa học trước khi chọn chuyên ngành!");
                cbbChuyenNganh.SelectedItem = null;
            }
            else
            {
                string khoaHoc = cbbKhoaHoc.Text.Trim();
                using (SqlConnection conn = new SqlConnection(phienLV.ConnectionString))
                {
                    try
                    {
                        conn.Open();
                        string querry = @"SELECT l.[Tên lớp], c.[Mã ngành] FROM chuyenNganh c JOIN lopDanhNghia l ON c.[Mã ngành] = l.[Mã chuyên ngành] WHERE  c.[Tên ngành] = @nganh and l.[Khóa] = @khoa";
                        //MessageBox.Show(nganhDC);
                        using (SqlCommand cmd1 = new SqlCommand(querry, conn))
                        {
                            cmd1.Parameters.AddWithValue("@nganh", nganhDC);
                            cmd1.Parameters.AddWithValue("@khoa", khoaHoc);
                            using (SqlDataReader reader1 = cmd1.ExecuteReader())
                            {
                                bool cf = true;
                                while (reader1.Read())
                                {
                                    if (cf) manganh = reader1["Mã ngành"]?.ToString();
                                    string lopDN = reader1["Tên lớp"]?.ToString();
                                    if (!string.IsNullOrWhiteSpace(lopDN))
                                    {
                                        cbbLDN.Properties.Items.Add(lopDN);
                                    }
                                    cf = false;
                                }
                            }
                        }
                    }
                    catch
                    {

                    }
                }
            }
        }

        private void cbbLDN_SelectedIndexChanged(object sender, EventArgs e)
        {
            txtEmail.Text = taoEmail(txtHoVaTen.Text.Trim(), cbbLDN.Text.Trim());
        }

        private void simpleButton1_Click(object sender, EventArgs e)
        {
            if (!string.IsNullOrWhiteSpace(cbbLDN.Text.Trim()) && !string.IsNullOrWhiteSpace(txtHoVaTen.Text.Trim()) && !string.IsNullOrWhiteSpace(cbbGioiTinh.Text.Trim())
                && dateNgaySinh.EditValue != null && dateNgaySinh.EditValue is DateTime && !string.IsNullOrWhiteSpace(cbbQueQuan.Text.Trim()) && !string.IsNullOrWhiteSpace(cbbTrangThai.Text.Trim()))
            {
                string tenLop = cbbLDN.Text.Trim();
                string hoTen = txtHoVaTen.Text.Trim();
                string gioiTinh = cbbGioiTinh.Text.Trim();
                DateTime ngayS = dateNgaySinh.DateTime;
                string queQuan = cbbQueQuan.Text.Trim();
                string trangThai = cbbTrangThai.Text.Trim();
                using (SqlConnection conn = new SqlConnection(phienLV.ConnectionString))
                {
                    try
                    {
                        conn.Open();
                        string sql = @"UPDATE sinhVien SET [Họ và tên] = @hvt, [Giới tính] = @gt, [Quê quán] = @qq,
                    [Ngày sinh] = @ns, [Tên lớp] = @tl, [Mã ngành] = @mn, [Trạng thái] = @tt
                    WHERE [Mã sinh viên] = @MSV";
                        using (SqlCommand cmd = new SqlCommand(sql, conn))
                        {
                            cmd.Parameters.AddWithValue("@MSV", MaSinhVien);
                            cmd.Parameters.AddWithValue("@hvt", hoTen);
                            cmd.Parameters.AddWithValue("@gt", gioiTinh);
                            cmd.Parameters.AddWithValue("@qq", queQuan);
                            cmd.Parameters.AddWithValue("@ns", ngayS);
                            cmd.Parameters.AddWithValue("@tl", tenLop);
                            cmd.Parameters.AddWithValue("@mn", manganh);
                            cmd.Parameters.AddWithValue("@tt", trangThai);
                            int soLuong=cmd.ExecuteNonQuery();
                            if (soLuong > 0)
                            {
                                MessageBox.Show("Cập nhật thông tin SV thành công!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);
                            }
                        }
                        
                    }
                    catch (Exception ex)
                    {
                        MessageBox.Show(ex.ToString());
                    }
                }
            }
            else
            {
                MessageBox.Show("Các trường có dấu (*) là bắt buộc, điền đầy đủ và đúng định dạng các thông tin trên để tiếp tục!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
        }

        private void simpleButton2_Click(object sender, EventArgs e)
        {
            this.Close();
        }
    }
}