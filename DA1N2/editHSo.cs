using DevExpress.XtraEditors;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Data.SqlClient;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace DA1N2
{
    public partial class editHSo : DevExpress.XtraEditors.XtraForm
    {
        public string MaSinhVien { get; set; }
        public editHSo()
        {
            InitializeComponent();
        }

        private void simpleButton1_Click(object sender, EventArgs e)
        {
            if (gridView1.FocusedRowHandle < 0)
            {
                MessageBox.Show("Chọn hồ sơ cần cập nhật", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            string maHoSo = txtMHS.Text;
            string tenHoSo = txtTHS.Text;
            DateTime ngayCapNhat = dateNgayNop.DateTime;
            bool batBuoc = rdbBB.Checked;
            bool daNop = true;

            using (SqlConnection conn = new SqlConnection(phienLV.ConnectionString))
            {
                try
                {
                    conn.Open();
                    string query = @"UPDATE hoSoSinhVien 
                           SET [Tên hồ sơ] = @ths, 
                               [Ngày cập nhật] = @ncn, 
                               [Bắt buộc] = @bb, 
                               [Đã nộp] = @dn
                           WHERE [Mã hồ sơ] = @mhs AND [Mã sinh viên] = @msv";

                    using (SqlCommand cmd = new SqlCommand(query, conn))
                    {
                        cmd.Parameters.AddWithValue("@ths", tenHoSo);
                        cmd.Parameters.AddWithValue("@ncn", ngayCapNhat);
                        cmd.Parameters.AddWithValue("@bb", batBuoc);
                        cmd.Parameters.AddWithValue("@dn", daNop);
                        cmd.Parameters.AddWithValue("@mhs", maHoSo);
                        cmd.Parameters.AddWithValue("@msv", MaSinhVien);

                        int result = cmd.ExecuteNonQuery();
                        if (result > 0)
                        {
                            MessageBox.Show("Cập nhật hồ sơ thành công!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);
                            editHSo_Load(null, null);
                        }
                        else
                        {
                            MessageBox.Show("Kiểm tra lại thông tin cần sửa rồi thử lại, OK!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Error);
                        }
                    }
                }
                catch (Exception ex)
                {
                    MessageBox.Show("Lỗi khi cập nhật hồ sơ: " + ex.Message, "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
        }

        private void editHSo_Load(object sender, EventArgs e)
        {
            lblMSV.Text = "Mã sinh viên: " + MaSinhVien;
            using (SqlConnection conn = new SqlConnection(phienLV.ConnectionString))
            {
                try
                {
                    conn.Open();
                    string query1 = @"select * FROM hoSoSinhVien where [Mã sinh viên] = @msv";
                    using (SqlCommand cmd1 = new SqlCommand(query1, conn))
                    {

                        cmd1.Parameters.AddWithValue("@msv", MaSinhVien);
                        using (SqlDataAdapter adapter = new SqlDataAdapter(cmd1))
                        {
                            DataTable dt = new DataTable();
                            adapter.Fill(dt);
                            //MessageBox.Show("Số dòng dữ liệu: " + dt.Rows.Count);
                            DataTable dtCustom = new DataTable();
                            dtCustom.Columns.Add("stt", typeof(int));
                            dtCustom.Columns.Add("mhs", typeof(string));
                            dtCustom.Columns.Add("ths", typeof(string));
                            dtCustom.Columns.Add("ncn", typeof(DateTime));
                            dtCustom.Columns.Add("bb", typeof(bool));
                            dtCustom.Columns.Add("dn", typeof(bool));
                            int stt = 1;
                            foreach (DataRow row in dt.Rows)
                            {

                                dtCustom.Rows.Add(
                                    stt++,
                                    row["Mã hồ sơ"],
                                    row["Tên hồ sơ"],
                                    row["Ngày cập nhật"],
                                    row["Bắt buộc"],
                                    row["Đã nộp"]
                                );
                            }
                            gridControl1.DataSource = dtCustom;
                            gridView1.OptionsBehavior.Editable = false;
                        }
                    }
                }
                catch (Exception ex) { MessageBox.Show(ex.ToString()); }
            }
        }

        private void gridView1_FocusedRowChanged(object sender, DevExpress.XtraGrid.Views.Base.FocusedRowChangedEventArgs e)
        {
            if (gridView1.FocusedRowHandle >= 0)
            {
                string maHoSo = gridView1.GetRowCellValue(gridView1.FocusedRowHandle, "mhs")?.ToString();
                string tenHoSo = gridView1.GetRowCellValue(gridView1.FocusedRowHandle, "ths")?.ToString();
                DateTime? ngayCapNhat = gridView1.GetRowCellValue(gridView1.FocusedRowHandle, "ncn") as DateTime?;
                bool? batBuoc = gridView1.GetRowCellValue(gridView1.FocusedRowHandle, "bb") as bool?;
                bool? daNop = gridView1.GetRowCellValue(gridView1.FocusedRowHandle, "dn") as bool?;

                txtMHS.Text = maHoSo;
                txtTHS.Text = tenHoSo;
                dateNgayNop.DateTime = ngayCapNhat.Value;
                if (batBuoc.HasValue) rdbBB.Checked = batBuoc.Value;
                else rdbUbb.Checked = true;
            }
        }

        private void simpleButton2_Click(object sender, EventArgs e)
        {
            //Xóa bỏ hồ sơ
            if (gridView1.FocusedRowHandle < 0)
            {
                MessageBox.Show("Vui lòng chọn hồ sơ cần xóa", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            string maHoSo = txtMHS.Text;

            // Xác nhận trước khi xóa
            if (MessageBox.Show("Bạn có chắc chắn muốn xóa hồ sơ này?", "Xác nhận",
                MessageBoxButtons.YesNo, MessageBoxIcon.Question) == DialogResult.No)
            {
                return;
            }

            using (SqlConnection conn = new SqlConnection(phienLV.ConnectionString))
            {
                try
                {
                    conn.Open();
                    string query = @"DELETE FROM hoSoSinhVien 
                           WHERE [Mã hồ sơ] = @mhs AND [Mã sinh viên] = @msv";

                    using (SqlCommand cmd = new SqlCommand(query, conn))
                    {
                        cmd.Parameters.AddWithValue("@mhs", maHoSo);
                        cmd.Parameters.AddWithValue("@msv", MaSinhVien);

                        int result = cmd.ExecuteNonQuery();
                        if (result > 0)
                        {
                            MessageBox.Show("Xóa hồ sơ thành công!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);
                            editHSo_Load(null, null);
                            txtMHS.Text = "";
                            txtTHS.Text = "";
                            dateNgayNop.DateTime = DateTime.Now;
                            rdbUbb.Checked = true;
                        }
                        else
                        {
                            MessageBox.Show("Xóa hồ sơ thất bại!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Error);
                        }
                    }
                }
                catch (Exception ex)
                {
                    MessageBox.Show("Lỗi khi xóa hồ sơ: " + ex.Message, "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
        }

        private void simpleButton3_Click(object sender, EventArgs e)
        {
            try
            {
                if (string.IsNullOrWhiteSpace(txtTHS.Text))
                {
                    MessageBox.Show("Vui lòng nhập tên hồ sơ", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    txtTHS.Focus();
                    return;
                }

                string maHoSoMoi = GenerateNewProfileCode();

                using (SqlConnection conn = new SqlConnection(phienLV.ConnectionString))
                {
                    conn.Open();
                    string query = @"INSERT INTO hoSoSinhVien 
                            ([Mã sinh viên], [Mã hồ sơ], [Tên hồ sơ], [Ngày cập nhật], [Bắt buộc], [Đã nộp])
                            VALUES (@msv, @mhs, @ths, @ncn, @bb, @dn)";

                    using (SqlCommand cmd = new SqlCommand(query, conn))
                    {
                        cmd.Parameters.AddWithValue("@msv", MaSinhVien);
                        cmd.Parameters.AddWithValue("@mhs", maHoSoMoi);
                        cmd.Parameters.AddWithValue("@ths", txtTHS.Text);
                        cmd.Parameters.AddWithValue("@ncn", dateNgayNop.DateTime);
                        cmd.Parameters.AddWithValue("@bb", rdbBB.Checked);
                        cmd.Parameters.AddWithValue("@dn", true);

                        int result = cmd.ExecuteNonQuery();
                        if (result > 0)
                        {
                            MessageBox.Show("Thêm hồ sơ mới thành công!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);
                            editHSo_Load(null, null);
                            txtMHS.Text = "";
                            txtTHS.Text = "";
                            dateNgayNop.DateTime = DateTime.Now;
                            rdbUbb.Checked = true;
                        }
                        else
                        {
                            MessageBox.Show("Thêm hồ sơ thất bại!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Error);
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi khi thêm hồ sơ: " + ex.Message, "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private string GenerateNewProfileCode()
        {
            string lastCode = "";
            using (SqlConnection conn = new SqlConnection(phienLV.ConnectionString))
            {
                conn.Open();
                string query = @"SELECT TOP 1 [Mã hồ sơ] FROM hoSoSinhVien 
                        WHERE [Mã sinh viên] = @msv
                        ORDER BY [Mã hồ sơ] DESC";

                using (SqlCommand cmd = new SqlCommand(query, conn))
                {
                    cmd.Parameters.AddWithValue("@msv", MaSinhVien);
                    object result = cmd.ExecuteScalar();
                    if (result != null)
                    {
                        lastCode = result.ToString();
                    }
                }
            }

            if (string.IsNullOrEmpty(lastCode))
            {
                return "HS001";
            }
            else
            {
                string prefix = "HS";
                string numberStr = lastCode.Substring(prefix.Length);
                if (int.TryParse(numberStr, out int number))
                {
                    return prefix + (number + 1).ToString("D3");
                }
                return prefix + "001";
            }
        }

        private void simpleButton4_Click(object sender, EventArgs e)
        {
            txtMHS.Text = "";
            txtTHS.Text = "";
            dateNgayNop.DateTime = DateTime.Now;
            rdbUbb.Checked = true;
        }
    }
}