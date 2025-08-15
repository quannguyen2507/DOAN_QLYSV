using DevExpress.XtraEditors;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Data.SqlClient;
using System.Drawing;
using System.IO;
using System.Linq;
using System.Text;
using System.Text.RegularExpressions;
using System.Threading.Tasks;
using System.Windows.Forms;
using static System.Windows.Forms.VisualStyles.VisualStyleElement.TextBox;

namespace DA1N2
{
    public partial class FormPK : DevExpress.XtraEditors.XtraForm
    {
        string maHP;
        public FormPK()
        {
            InitializeComponent();
            LoadThongtinPK();
        }
        List<string> danhSachDuongDan = new List<string>();
        private void simpleButton3_Click(object sender, EventArgs e)
        {
            OpenFileDialog ofd = new OpenFileDialog();
            ofd.Title = "Chọn ảnh";
            ofd.Filter = "Ảnh (*.jpg;*.jpeg;*.png;*.bmp;*.gif)|*.jpg;*.jpeg;*.png;*.bmp;*.gif";
            ofd.Multiselect = true;

            if (ofd.ShowDialog() == DialogResult.OK)
            {
                danhSachDuongDan = ofd.FileNames.ToList();

                var tenFileChiTiet = danhSachDuongDan.Select(f => Path.GetFileName(f));
                memoEdit2.Text = string.Join("; ", tenFileChiTiet);
            }
        }

        private void radioButton1_CheckedChanged(object sender, EventArgs e)
        {
            if (radioButton1.Checked)
            {
                labelControl8.Enabled = false;
                labelControl9.Enabled = false;
                comboBoxEdit3.Enabled = false;
                spinEdit2.Enabled = false;

                labelControl5.Enabled = true;
                labelControl6.Enabled = true;
                comboBoxEdit2.Enabled = true;
                spinEdit1.Enabled = true;
            }
        }

        private void radioButton2_CheckedChanged(object sender, EventArgs e)
        {
            if (radioButton2.Checked)
            {
                labelControl5.Enabled = false;
                labelControl6.Enabled = false;
                comboBoxEdit2.Enabled = false;
                spinEdit1.Enabled = false;

                labelControl8.Enabled = true;
                labelControl9.Enabled = true;
                comboBoxEdit3.Enabled = true;
                spinEdit2.Enabled = true;
            }
        }

        private void LoadThongtinPK()
        {
            string maSV = phienLV.CodeUser;
            using (SqlConnection conn = new SqlConnection(phienLV.ConnectionString))
            {
                try
                {
                    conn.Open();

                    // 1. Lấy họ tên sinh viên
                    string querySV = "SELECT [Họ và tên] FROM SinhVien WHERE [Mã sinh viên] = @MaSV";
                    SqlCommand cmdSV = new SqlCommand(querySV, conn);
                    cmdSV.Parameters.AddWithValue("@MaSV", maSV);
                    object result = cmdSV.ExecuteScalar();

                    if (result != null)
                    {
                        string hoTen = result.ToString();
                        labelMaSV.Text = "Mã sinh viên: " + maSV;
                        labelHT.Text = "Họ và tên: " + hoTen;
                    }
                    else
                    {
                        labelMaSV.Text = "Mã sinh viên: " + maSV;
                        labelHT.Text = "Họ và tên: (Không tìm thấy)";
                    }

                    string queryMon = @"
                                        SELECT DISTINCT lhp.[Tên môn]
                                        FROM diemHocPhan dhp
                                        JOIN lopHocPhan lhp ON dhp.[Mã học phần] = lhp.[Mã học phần]
                                        WHERE dhp.[Mã sinh viên] = @MaSV";

                    SqlCommand cmdMon = new SqlCommand(queryMon, conn);
                    cmdMon.Parameters.AddWithValue("@MaSV", maSV);
                    SqlDataReader reader = cmdMon.ExecuteReader();

                    comboBoxEdit1.Properties.Items.Clear();

                    while (reader.Read())
                    {
                        comboBoxEdit1.Properties.Items.Add(reader["Tên môn"].ToString());
                    }

                    reader.Close();
                }
                catch (Exception ex)
                {
                    XtraMessageBox.Show("Lỗi khi tải dữ liệu: " + ex.Message);
                }
            }
        }
        


        private void comboBoxEdit1_SelectedIndexChanged(object sender, EventArgs e)
        {
            string maSV = phienLV.CodeUser;
            string tenMon = comboBoxEdit1.Text;

            if (string.IsNullOrEmpty(maSV) || string.IsNullOrEmpty(tenMon))
                return;

            using (SqlConnection conn = new SqlConnection(phienLV.ConnectionString))
            {
                try
                {
                    conn.Open();

                    string queryMaHP = @"SELECT TOP 1 lhp.[Mã học phần]
                            FROM lopHocPhan lhp
                            JOIN diemHocPhan dhp ON dhp.[Mã học phần] = lhp.[Mã học phần]
                            WHERE dhp.[Mã sinh viên] = @MaSV AND lhp.[Tên môn] = @TenMon";

                    SqlCommand cmdMaHP = new SqlCommand(queryMaHP, conn);
                    cmdMaHP.Parameters.AddWithValue("@MaSV", maSV);
                    cmdMaHP.Parameters.AddWithValue("@TenMon", tenMon);

                    object maHPObj = cmdMaHP.ExecuteScalar();
                    if (maHPObj == null)
                    {
                        XtraMessageBox.Show("Không tìm thấy học phần tương ứng.");
                        return;
                    }
                    else
                    {
                         maHP= maHPObj.ToString();
                        //MessageBox.Show(maHP);
                    }

                    if (radioButton1.Checked)
                    {
                        string queryDiemThi = @"
                    SELECT [Điểm thi]
                    FROM diemHocPhan
                    WHERE [Mã sinh viên] = @MaSV AND [Mã học phần] = @MaHP";

                        SqlCommand cmdDiemThi = new SqlCommand(queryDiemThi, conn);
                        cmdDiemThi.Parameters.AddWithValue("@MaSV", maSV);
                        cmdDiemThi.Parameters.AddWithValue("@MaHP", maHP);

                        object diemThiObj = cmdDiemThi.ExecuteScalar();
                        if (diemThiObj != null && diemThiObj != DBNull.Value)
                            spinEdit1.Value = Convert.ToDecimal(diemThiObj);
                        else
                            spinEdit1.Value = 0;
                    }

                    else if (radioButton2.Checked)
                    {
                        string cotDiem = comboBoxEdit3.Text;

                        if (string.IsNullOrEmpty(cotDiem))
                        {
                            XtraMessageBox.Show("Vui lòng chọn loại điểm quá trình.");
                            return;
                        }

                        string queryDiemQT = $@"
                    SELECT [{cotDiem}]
                    FROM diemHocPhan
                    WHERE [Mã sinh viên] = @MaSV AND [Mã học phần] = @MaHP";

                        SqlCommand cmdDiemQT = new SqlCommand(queryDiemQT, conn);
                        cmdDiemQT.Parameters.AddWithValue("@MaSV", maSV);
                        cmdDiemQT.Parameters.AddWithValue("@MaHP", maHP);

                        object diemQTObj = cmdDiemQT.ExecuteScalar();
                        if (diemQTObj != null && diemQTObj != DBNull.Value)
                            spinEdit2.Value = Convert.ToDecimal(diemQTObj);
                        else
                            spinEdit2.Value = 0;
                    }
                }
                catch (Exception ex)
                {
                    XtraMessageBox.Show("Lỗi khi tải điểm: " + ex.Message);
                }
            }
        }

        private void comboBoxEdit3_SelectedIndexChanged(object sender, EventArgs e)
        {
            string maSV = phienLV.CodeUser;
            string tenMon = comboBoxEdit1.Text;

            if (string.IsNullOrEmpty(maSV) || string.IsNullOrEmpty(tenMon))
                return;

            using (SqlConnection conn = new SqlConnection(phienLV.ConnectionString))
            {
                try
                {
                    conn.Open();

                    string queryMaHP = @"SELECT TOP 1 lhp.[Mã học phần]
                            FROM lopHocPhan lhp
                            JOIN diemHocPhan dhp ON dhp.[Mã học phần] = lhp.[Mã học phần]
                            WHERE dhp.[Mã sinh viên] = @MaSV AND lhp.[Tên môn] = @TenMon";

                    SqlCommand cmdMaHP = new SqlCommand(queryMaHP, conn);
                    cmdMaHP.Parameters.AddWithValue("@MaSV", maSV);
                    cmdMaHP.Parameters.AddWithValue("@TenMon", tenMon);

                    object maHPObj = cmdMaHP.ExecuteScalar();
                    if (maHPObj == null)
                    {
                        XtraMessageBox.Show("Không tìm thấy học phần tương ứng.");
                        return;
                    }

                    string maHP = maHPObj.ToString();


                    string cotDiem = comboBoxEdit3.Text;

                    if (string.IsNullOrEmpty(cotDiem))
                    {
                        XtraMessageBox.Show("Vui lòng chọn loại điểm quá trình.");
                        return;
                    }

                    string queryDiemQT = $@"
                    SELECT [{cotDiem}]
                    FROM diemHocPhan
                    WHERE [Mã sinh viên] = @MaSV AND [Mã học phần] = @MaHP";

                    SqlCommand cmdDiemQT = new SqlCommand(queryDiemQT, conn);
                    cmdDiemQT.Parameters.AddWithValue("@MaSV", maSV);
                    cmdDiemQT.Parameters.AddWithValue("@MaHP", maHP);

                    object diemQTObj = cmdDiemQT.ExecuteScalar();
                    if (diemQTObj != null && diemQTObj != DBNull.Value)
                        spinEdit2.Value = Convert.ToDecimal(diemQTObj);
                    else
                        spinEdit2.Value = 0;
                }
                catch (Exception ex)
                {
                    XtraMessageBox.Show("Lỗi khi tải điểm: " + ex.Message);
                }
            }
        }
        bool IsValidEmail(string email)
        {
            if (string.IsNullOrWhiteSpace(email))
                return false;
            string pattern = @"^[^@\s]+@[^@\s]+\.[^@\s]+$";
            return Regex.IsMatch(email, pattern, RegexOptions.IgnoreCase);
        }
        private void simpleButton1_Click(object sender, EventArgs e)
        {
            string maSV = phienLV.CodeUser;
            string tenMon = comboBoxEdit1.Text.Trim();
            string tieuDe = "Yêu cầu phúc khảo điểm";
            string loaiDiem = radioButton1.Checked ? "Điểm thi" : comboBoxEdit3.Text.Trim();
            decimal diemHienTai = radioButton1.Checked ? spinEdit1.Value : spinEdit2.Value;
            string lyDo = memoEdit1.Text.Trim();
            string email = txtEmail.Text.Trim();
            string diemSauPK = "";
            DateTime ngayGui = DateTime.Now;
            string tinhTrang = "Chờ xử lý";

            byte[] fileDinhKem = null;

            if (danhSachDuongDan != null && danhSachDuongDan.Count > 0)
            {
                using (MemoryStream ms = new MemoryStream())
                {
                    foreach (string path in danhSachDuongDan)
                    {
                        byte[] fileBytes = File.ReadAllBytes(path);
                        ms.Write(fileBytes, 0, fileBytes.Length);
                        ms.WriteByte(13);
                    }
                    fileDinhKem = ms.ToArray();
                }
            }
            if (!string.IsNullOrEmpty(tenMon)  || !IsValidEmail(email) || diemHienTai == 0 || diemHienTai==null)
            {
                using (SqlConnection conn = new SqlConnection(phienLV.ConnectionString))
                {
                    try
                    {
                        conn.Open();
                        string queryCount = "SELECT COUNT(*) FROM phieuPhucKhao";
                        SqlCommand cmdCount = new SqlCommand(queryCount, conn);
                        int soPhieu = (int)cmdCount.ExecuteScalar();
                        string maPhieu = "PK" + (soPhieu + 1).ToString("D4");

                        string query = @"
            INSERT INTO phieuPhucKhao 
            ([Mã phiếu], [Mã sinh viên],[Đối tượng nhận], [Mã học phần], [Môn], [Tiêu đề], [Nội dung], [Loại điểm], [Điểm hiện tại],
             [File đính kèm], [Email liên hệ], [Điểm sau phúc khảo], [Ngày gửi], [Tình trạng xử lý])
            VALUES 
            (@MaPhieu, @MaSV, @phongBan, @mhp, @TenMon, @TieuDe, @LyDo, @LoaiDiem, @DiemHT,
             @FileDinhKem, @Email, @DiemSauPK, @NgayGui, @TinhTrang)";

                        SqlCommand cmd = new SqlCommand(query, conn);
                        cmd.Parameters.AddWithValue("@MaPhieu", maPhieu);
                        cmd.Parameters.AddWithValue("@MaSV", maSV);
                        cmd.Parameters.AddWithValue("@phongBan", "Phòng khảo thí & DBCL");
                        cmd.Parameters.AddWithValue("@mhp", maHP);
                        cmd.Parameters.AddWithValue("@TenMon", tenMon);
                        cmd.Parameters.AddWithValue("@TieuDe", tieuDe);
                        cmd.Parameters.AddWithValue("@LyDo", lyDo);
                        cmd.Parameters.AddWithValue("@LoaiDiem", loaiDiem);
                        cmd.Parameters.AddWithValue("@DiemHT", diemHienTai);
                        cmd.Parameters.Add("@FileDinhKem", SqlDbType.VarBinary).Value = (object)fileDinhKem ?? DBNull.Value;
                        cmd.Parameters.AddWithValue("@Email", string.IsNullOrEmpty(email) ? (object)DBNull.Value : email);
                        cmd.Parameters.AddWithValue("@DiemSauPK", string.IsNullOrEmpty(diemSauPK) ? (object)DBNull.Value : diemSauPK);
                        cmd.Parameters.AddWithValue("@NgayGui", ngayGui);
                        cmd.Parameters.AddWithValue("@TinhTrang", tinhTrang);


                        int rows = cmd.ExecuteNonQuery();
                        if (rows > 0)
                        {
                            XtraMessageBox.Show("Gửi yêu cầu phúc khảo thành công!");
                            this.Close();
                        }
                        else
                        {
                            XtraMessageBox.Show("Không thể gửi yêu cầu. Vui lòng thử lại.");
                        }
                    }
                    catch (Exception ex)
                    {
                        XtraMessageBox.Show("Lỗi khi gửi yêu cầu: " + ex.Message);
                    }
                }
            }
            else
            {
                MessageBox.Show("Nhập các thông tin hợp lệ và thử lại");
            }
        }
    }
}