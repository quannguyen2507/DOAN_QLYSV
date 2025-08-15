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
    public partial class xoaSoSinhVien : DevExpress.XtraEditors.XtraForm
    {
        public string MaSinhVien { get; set; }
        public xoaSoSinhVien()
        {
            InitializeComponent();
        }

        private void simpleButton2_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private void simpleButton1_Click(object sender, EventArgs e)
        {
            using (SqlConnection conn = new SqlConnection(phienLV.ConnectionString))
            {
                try
                {
                    conn.Open();
                    //MessageBox.Show("_" + MaSinhVien + "_");
                    string sql = @"delete from sinhVien WHERE [Mã sinh viên] = @MSV";
                    using (SqlCommand cmd = new SqlCommand(sql, conn))
                    {
                        cmd.Parameters.AddWithValue("@MSV", MaSinhVien);
                        cmd.ExecuteNonQuery();
                    }
                    MessageBox.Show("Đã xóa sinh viên thành công!", "Thông báo");
                    this.Close();
                }
                catch (Exception ex)
                {
                    MessageBox.Show(ex.ToString());
                }
            }
        }

        private void comboBoxEdit1_SelectedIndexChanged(object sender, EventArgs e)
        {
            comboBoxEdit2.Properties.Items.Clear();
            string selectedReason = comboBoxEdit1.SelectedItem.ToString();
            switch (selectedReason)
            {
                case "Kết quả học tập kém":
                    comboBoxEdit2.Properties.Items.Add("Số lần cảnh báo học tập vượt quá giới hạn cho phép");
                    comboBoxEdit2.Properties.Items.Add("Điểm trung bình năm học hoặc điểm trung bình tích lũy không đạt yêu cầu");
                    comboBoxEdit2.Properties.Items.Add("Thời gian học tập vượt quá quy định của nhà trường");
                    break;

                case "Vi phạm kỷ luật":
                    comboBoxEdit2.Properties.Items.Add("Gian lận trong thi cử");
                    comboBoxEdit2.Properties.Items.Add("Sử dụng văn bằng, chứng chỉ giả");
                    comboBoxEdit2.Properties.Items.Add("Xúc phạm nhân phẩm, danh dự, xâm phạm thân thể giảng viên, cán bộ, nhân viên, sinh viên khác");
                    comboBoxEdit2.Properties.Items.Add("Tham gia tệ nạn xã hội, gây rối an ninh trật tự trong và ngoài trường");
                    comboBoxEdit2.Properties.Items.Add("Vi phạm pháp luật");
                    comboBoxEdit2.Properties.Items.Add("Vi phạm các quy định khác của nhà trường");
                    comboBoxEdit2.Properties.Items.Add("Sinh viên đã đi bóc lịch");
                    break;

                case "Buộc thôi học":
                    comboBoxEdit2.Properties.Items.Add("Nợ học phí, đòi mãi không chịu đóng");
                    comboBoxEdit2.Properties.Items.Add("Buộc thôi học vĩnh viễn");
                    break;

                case "Lý do khác":
                    comboBoxEdit2.Properties.Items.Add("Lý do cá nhân");
                    comboBoxEdit2.Properties.Items.Add("Lý do sức khỏe");
                    comboBoxEdit2.Properties.Items.Add("Lý do gia đình");
                    break;
            }

            if (comboBoxEdit2.Properties.Items.Count > 0)
            {
                comboBoxEdit2.SelectedIndex = 0;
            }
        }

        private void xoaSoSinhVien_Shown(object sender, EventArgs e)
        {
            lblMSV.Text += " " + MaSinhVien;
        }
    }
}
