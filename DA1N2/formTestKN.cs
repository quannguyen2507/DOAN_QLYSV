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
    public partial class formTestKN : DevExpress.XtraEditors.XtraForm
    {
        public formTestKN()
        {
            InitializeComponent();
        }

        private void simpleButton1_Click(object sender, EventArgs e)
        {
            string connectionString = textBox1.Text.Trim();

            if (string.IsNullOrWhiteSpace(connectionString))
            {
                MessageBox.Show("Vui lòng nhập chuỗi kết nối!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            try
            {
                using (SqlConnection conn = new SqlConnection(connectionString))
                {
                    conn.Open();
                    MessageBox.Show("Kết nối thành công!", "Thành công", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    simpleButton2.Enabled = true;
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Kết nối thất bại! Vui lòng kiểm tra lại chuỗi kết nối.\n\nChi tiết: " + ex.Message,
                                "Lỗi kết nối", MessageBoxButtons.OK, MessageBoxIcon.Error);
                simpleButton2.Enabled = false;
            }
        }

        private void simpleButton2_Click(object sender, EventArgs e)
        {
            string connStr = textBox1.Text.Trim();

            if (!string.IsNullOrWhiteSpace(connStr))
            {
                phienLV.ConnectionString = connStr;
                this.DialogResult = DialogResult.OK;
                this.Close();
            }
            else
            {
                MessageBox.Show("Chuỗi kết nối không hợp lệ!", "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
        }
    }
}