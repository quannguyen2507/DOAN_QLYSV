using DevExpress.XtraSplashScreen;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Data.SqlClient;
using System.Drawing;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using static System.Windows.Forms.VisualStyles.VisualStyleElement.ProgressBar;

namespace DA1N2
{
    public partial class kiemTraKetNoi : SplashScreen
    {
        public bool IsConnected { get; private set; } = false;

        public kiemTraKetNoi()
        {
            InitializeComponent();
            this.Shown += kiemTraKetNoi_Shown;
        }

        private async void kiemTraKetNoi_Shown(object sender, EventArgs e)
        {
            await Task.Delay(3000);

            IsConnected = await TestKetNoi(phienLV.ConnectionString + " Connect Timeout=3;");

            if (IsConnected)
            {
                MessageBox.Show("Kết nối đến database thành công!",
                    "Results check connect",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Warning);
                await Task.Delay(300);
            }
            else if(!IsConnected)
            {
                MessageBox.Show("Chuỗi kết nối mặc định hiện không khả dụng!",
                    "Results check connect",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Warning);
                await Task.Delay(300);
            }

                this.Close();
        }

        private async Task<bool> TestKetNoi(string chuoi)
        {
            try
            {
                using (var connection = new SqlConnection(chuoi))
                {
                    await connection.OpenAsync();
                    return true;
                }
            }
            catch
            {
                return false;
            }
        }
    }
}