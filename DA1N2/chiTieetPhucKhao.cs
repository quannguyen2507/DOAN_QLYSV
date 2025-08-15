using DevExpress.XtraEditors;
using DevExpress.XtraRichEdit.Model;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Data.SqlClient;
using System.Drawing;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace DA1N2
{
    public partial class chiTieetPhucKhao : DevExpress.XtraEditors.XtraForm
    {
        public string MaPhieuPK { get; set; }
        private string HT;
        public chiTieetPhucKhao()
        {
            InitializeComponent();
        }
        private void chiTieetPhucKhao_Load(object sender, EventArgs e)
        {
            //MessageBox.Show("_" + MaPhieuPK + "_");
            using (SqlConnection conn = new SqlConnection(phienLV.ConnectionString))
            {
                try
                {
                    conn.Open();
                    string query = @"SELECT pk.[Mã phiếu], sv.[Mã sinh viên], sv.[Họ và tên], hp.[Mã học phần], hp.[Tên môn], sv.[Tên lớp], gv.[Tên giảng viên],
                                    pk.[Loại điểm], pk.[Điểm hiện tại], pk.[Điểm sau phúc khảo], pk.[Email liên hệ], pk.[File đính kèm], pk.[Nội dung] FROM phieuPhucKhao pk
                                    JOIN SinhVien sv ON pk.[Mã sinh viên] = sv.[Mã sinh viên] JOIN lopHocPhan hp ON pk.[Mã học phần] = hp.[Mã học phần]
                                    JOIN GiangVien gv ON hp.[Mã giảng viên] = gv.[Mã giảng viên] WHERE pk.[Mã phiếu] = @MaPhieu";

                    using (SqlCommand cmd = new SqlCommand(query, conn))
                    {
                        cmd.Parameters.AddWithValue("@MaPhieu", MaPhieuPK);

                        using (SqlDataReader reader = cmd.ExecuteReader())
                        {
                            if (reader.Read())
                            {
                                lblMaPhieu.Text = "Mã phiếu y/c phúc khảo: " + reader["Mã phiếu"].ToString();
                                lblMaSinhVien.Text = "Mã sinh viên: " + reader["Mã sinh viên"].ToString();
                                lblTenSinhVien.Text = "Tên sinh viên: " + reader["Họ và tên"].ToString();
                                HT= reader["Họ và tên"].ToString();
                                lblLDN.Text = "Lớp danh nghĩa: " + reader["Tên lớp"].ToString();
                                lblMHP.Text = "Mã học phần: " + reader["Mã học phần"].ToString();
                                lblTenHP.Text = "Tên học phần: " + reader["Tên môn"].ToString();
                                lblGV.Text = "GV giảng dạy: " + reader["Tên giảng viên"].ToString();
                                lblLoaiDiem.Text = "Loại điểm: " + reader["Loại điểm"].ToString();
                                textEdit2.Text= reader["Nội dung"].ToString();
                                if (decimal.TryParse(reader["Điểm hiện tại"]?.ToString(), out decimal diemTruoc))
                                    spinEditDiemTruocPK.Value = diemTruoc;

                                if (decimal.TryParse(reader["Điểm sau phúc khảo"]?.ToString(), out decimal diemSau))
                                    spinEditDiemSauPK.Value = diemSau;

                                txtEmail.Text = reader["Email liên hệ"]?.ToString();
                                if (!reader.IsDBNull(reader.GetOrdinal("File đính kèm")))
                                {
                                    byte[] imgData = (byte[])reader["File đính kèm"];
                                    using (MemoryStream ms = new MemoryStream(imgData))
                                    {
                                        pictureEdit1.Image = Image.FromStream(ms);
                                    }
                                }
                                else
                                {
                                    pictureEdit1.Image = null;
                                }
                            }
                            else
                            {
                                MessageBox.Show("Không tìm thấy dữ liệu với mã phiếu này.");
                            }
                        }
                    }
                }
                catch (Exception ex)
                {
                    MessageBox.Show("Lỗi khi tải chi tiết phiếu phúc khảo: " + ex.Message);
                }
            }
        }

        private void simpleButton1_Click(object sender, EventArgs e)
        {
            string maPhieu = MaPhieuPK;
            string maSV = lblMaSinhVien.Text.Replace("Mã sinh viên: ", "").Trim();
            string maHP = lblMHP.Text.Replace("Mã học phần: ", "").Trim();
            string loaiDiem = lblLoaiDiem.Text.Replace("Loại điểm: ", "").Trim();
            decimal diemSauPK = spinEditDiemSauPK.Value;
            string email = txtEmail.Text.Trim();

            using (SqlConnection conn = new SqlConnection(phienLV.ConnectionString))
            {
                try
                {
                    conn.Open();
                    string queryUpdateDiem = $@"UPDATE diemHocPhan SET [{loaiDiem}] = @DiemSauPK WHERE [Mã sinh viên] = @MaSV AND [Mã học phần] = @MaHP";

                    using (SqlCommand cmdUpdate = new SqlCommand(queryUpdateDiem, conn))
                    {
                        cmdUpdate.Parameters.AddWithValue("@DiemSauPK", diemSauPK);
                        cmdUpdate.Parameters.AddWithValue("@MaSV", maSV);
                        cmdUpdate.Parameters.AddWithValue("@MaHP", maHP);
                        cmdUpdate.ExecuteNonQuery();
                    }

                    string queryUpdatePhieu = @"UPDATE phieuPhucKhao SET [Điểm sau phúc khảo] = @DiemSauPK, [Tình trạng xử lý]=N'Đã xử lý' WHERE [Mã phiếu] = @MaPhieu";

                    using (SqlCommand cmdPhieu = new SqlCommand(queryUpdatePhieu, conn))
                    {
                        cmdPhieu.Parameters.AddWithValue("@DiemSauPK", diemSauPK);
                        cmdPhieu.Parameters.AddWithValue("@MaPhieu", maPhieu);
                        cmdPhieu.ExecuteNonQuery();
                    }

                    if (checkBox1.Checked)
                    {
                        try
                        {
                            if (string.IsNullOrWhiteSpace(email) || !email.Contains("@"))
                            {
                                MessageBox.Show("Email không hợp lệ.");
                                return;
                            }

                            string subject = "Kết quả phúc khảo điểm học phần";
                            string body = $"Hú bro {HT}\n\n" +
                                          $"Sau 3 năm, 4 tháng, 17 tuần, 2 ngày, 5 giờ, 42 phút, 27 giây nỗ lực với nguồn lực của toàn phòng Khảo thí & đảm bảo chất lượng, làm việc quên ăn, suy nghĩ quên thở để kiểm tra lại bài làm và điểm số của bạn." +
                                          $"Hôm nay, chúng tôi hạnh diễn thông báo cho bạn một tin mừng lớn lao.\n Đã có kết quả phúc khảo môn học {lblTenHP.Text.Replace("Tên học phần: ", "")} như sau:\n" +
                                          $"- {lblLoaiDiem.Text.Trim()}\n" +
                                          $"- Điểm trước phúc khảo: {spinEditDiemTruocPK.Value}\n" +
                                          $"- Điểm sau phúc khảo: {diemSauPK}\n\n" +
                                          "Điểm số cuối cùng đã được cập nhật trên trang Kết quả học tập của bạn!\n\n"+
                                          $"Trân trọng, hẹn sớm hẹn gặp bạn tại quán nhậu vào một ngày mùa thu mát mẻ, khi những chiếc lá cuối cùng lả lướt trong làn gió nhẹ nhàng nơi Sapa lặng lẽ có siêu nhân điện quang bị đè dưới ngọn núi nhìn Cậu Vàng đang đánh cờ với Bạch Cốt Tinh, hy vọng một mai sẽ được Tom và Jerry đến cứu.";

                            var client = new System.Net.Mail.SmtpClient("smtp.gmail.com", 587);
                            client.EnableSsl = true;
                            client.Credentials = new System.Net.NetworkCredential("duchuy05102004@gmail.com", "ryni vxod qrnv cjki");

                            var mail = new System.Net.Mail.MailMessage();
                            mail.From = new System.Net.Mail.MailAddress("duchuy05102004@gmail.com", "Phòng Đào tạo Fake");
                            mail.To.Add(email);
                            mail.Subject = subject;
                            mail.Body = body;
                            mail.BodyEncoding = System.Text.Encoding.UTF8;

                            client.Send(mail);
                        }
                        catch (Exception ex)
                        {
                            MessageBox.Show("Không thể gửi email:\n" + ex.Message);
                            return;
                        }
                    }
                }
                catch (Exception ex)
                {
                    MessageBox.Show("Lỗi khi xử lý phúc khảo: " + ex.Message);
                }
            }

            using (SqlConnection conn = new SqlConnection(phienLV.ConnectionString))
            {
                conn.Open();
                string query = @"UPDATE dhp SET [Điểm chuyên cần] = ROUND(CAST(150.0 * hp.[Số tín chỉ]  - 10.0 * (ISNULL(dhp.TietCP, 0) + ISNULL(dhp.TietKP, 0))
                    AS FLOAT) / (15 * hp.[Số tín chỉ]), 2)FROM diemHocPhan dhp JOIN lopHocPhan hp ON dhp.[Mã học phần] = hp.[Mã học phần]
                    WHERE TietCP IS NOT NULL OR TietKP IS NOT NULL;

                    UPDATE dhp  SET [Điểm TB thường kì] = ROUND(CAST(ISNULL(dhp.[Điểm chuyên cần], 0) * hp.[Số tín chỉ]
                    + ISNULL([Điểm hs1-1], 0) + ISNULL([Điểm hs1-2], 0) + ISNULL([Điểm hs1-3], 0) + ISNULL([Điểm hs1-4], 0) 
                    + 2 * (ISNULL([Điểm hs2-1], 0) + ISNULL([Điểm hs2-2], 0) + ISNULL([Điểm hs2-3], 0) + ISNULL([Điểm hs2-4], 0))
                    AS FLOAT)/(hp.[Số tín chỉ] + (CASE WHEN [Điểm hs1-1] IS NOT NULL THEN 1 ELSE 0 END)
                    + (CASE WHEN [Điểm hs1-2] IS NOT NULL THEN 1 ELSE 0 END) + (CASE WHEN [Điểm hs1-3] IS NOT NULL THEN 1 ELSE 0 END)
                    + (CASE WHEN [Điểm hs1-4] IS NOT NULL THEN 1 ELSE 0 END) + 2 * (CASE WHEN [Điểm hs2-1] IS NOT NULL THEN 1 ELSE 0 END)
                    + 2 * (CASE WHEN [Điểm hs2-2] IS NOT NULL THEN 1 ELSE 0 END) + 2 * (CASE WHEN [Điểm hs2-3] IS NOT NULL THEN 1 ELSE 0 END)
                    + 2 * (CASE WHEN [Điểm hs2-4] IS NOT NULL THEN 1 ELSE 0 END) ),2)
                    FROM diemHocPhan dhp JOIN lopHocPhan hp ON dhp.[Mã học phần] = hp.[Mã học phần]
                    WHERE [Điểm chuyên cần] IS NOT NULL AND [Điểm hs1-1] IS NOT NULL AND [Điểm hs1-2] IS NOT NULL AND
                    [Điểm hs2-1] IS NOT NULL AND [Điểm hs2-2] IS NOT NULL;

                    UPDATE diemHocPhan
                    SET [Điểm tổng kết môn] = ROUND([Điểm TB thường kì] * 0.4 + [Điểm thi] * 0.6,2) WHERE 
                    [Điểm TB thường kì] IS NOT NULL AND [Điểm thi] IS NOT NULL;";
                using (SqlCommand cmd = new SqlCommand(query, conn))
                {
                    cmd.ExecuteNonQuery();
                    MessageBox.Show("Kết quả đã được lưu và thông báo tới sinh viên.", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information );
                }
            }
        }
    }
}