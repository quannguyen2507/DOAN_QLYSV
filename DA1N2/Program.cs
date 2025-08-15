using DevExpress.Skins;
using DevExpress.UserSkins;
using DevExpress.XtraWaitForm;
using System;
using System.Collections.Generic;
using System.Data.SqlClient;
using System.Globalization;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using System.Windows.Forms;
//By: NguyenDucHuy

namespace DA1N2
{

    internal static class Program
    {
        /// <summary>
        /// The main entry point for the application.
        /// </summary>
        [STAThread]
        static void Main()
        {
            Application.SetHighDpiMode(HighDpiMode.SystemAware);
            Application.EnableVisualStyles();
            Application.SetCompatibleTextRenderingDefault(false);
            
            CultureInfo culture = new CultureInfo("en-US");
            Thread.CurrentThread.CurrentCulture = culture;
            Thread.CurrentThread.CurrentUICulture = culture;
            //kiểm tra kết nối mặc định, nếu kết nối không được thì mở form để người dunngf nhập chuỗi kết nối mới có  thể kết nối được thì mới  có thể tiếp tục
            var formSplash = new kiemTraKetNoi();
            Application.Run(formSplash);
            if (!formSplash.IsConnected)
            {
                while (true)
                {
                    var nhapForm = new formTestKN();
                    if (nhapForm.ShowDialog() == DialogResult.OK)
                    {
                        if (TestKetNoi(phienLV.ConnectionString))
                            break;
                    }
                    else
                    {
                        MessageBox.Show("Không thể kết nối CSDL. Thoát chương trình.", "Lỗi kết nối", MessageBoxButtons.OK, MessageBoxIcon.Error);
                        return;
                    }
                }
            }
            //khởi chạy form đăng nhập để xác thực tài khoản và phân quyền người dùng, nhớ tài khoản,.... Đây cũng là điểm neo khi đăng xuất ừ chương rình chính
            LoginForm loginForm = new LoginForm();
            do
            {
                phienLV.IsLogoutRequested = false;
                DialogResult result = loginForm.ShowDialog();
                //MessageBox.Show(result.ToString());
                if (result == DialogResult.OK)
                {
                    //MessageBox.Show("ok");
                    if (string.IsNullOrEmpty(phienLV.TypeUser))
                    {
                        MessageBox.Show("Tên đăng nhập hoặc mật khẩu không chính xác!", "Lỗi xác thực", MessageBoxButtons.OK, MessageBoxIcon.Error);
                        phienLV.IsLogoutRequested = true;
                        continue;
                    }
                    if (phienLV.TypeUser == "SV")
                    {
                        FormSV formSV = new FormSV();

                        using (loadDing loadingForm = new loadDing())
                        {
                            loadingForm.StartPosition = FormStartPosition.CenterScreen;

                            Task loadTask = Task.Run(() =>
                            {
                                try
                                {
                                    Thread.Sleep(6000);
                                }
                                catch (Exception ex)
                                {
                                    loadingForm.Invoke(() =>
                                    {
                                        MessageBox.Show("Lỗi khi tải dữ liệu: " + ex.Message);
                                    });
                                }
                                loadingForm.Invoke(() => loadingForm.Close());
                            });
                            loadingForm.ShowDialog();
                        }
                        formSV.ShowDialog();
                    }

                    else if (phienLV.TypeUser == "GV")
                    {
                        FormGV formGV = new FormGV();

                        using (loadDing loadingForm = new loadDing())
                        {
                            loadingForm.StartPosition = FormStartPosition.CenterScreen;

                            Task loadTask = Task.Run(() =>
                            {
                                try
                                {
                                    Thread.Sleep(6000);
                                }
                                catch (Exception ex)
                                {
                                    loadingForm.Invoke(() =>
                                    {
                                        MessageBox.Show("Lỗi khi tải dữ liệu: " + ex.Message);
                                    });
                                }
                                loadingForm.Invoke(() => loadingForm.Close());
                            });
                            loadingForm.ShowDialog();
                        }
                        formGV.ShowDialog();
                    }
                }
                else if (result == DialogResult.No)
                {
                    MessageBox.Show("Tên đăng nhập hoặc mật khẩu không chính xác!", "Lỗi xác thực", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    phienLV.IsLogoutRequested = true;
                    continue;
                }
                else
                {
                    var cf = MessageBox.Show("Thoát khỏi chương trình của TGF?", "Xác nhận", MessageBoxButtons.YesNo, MessageBoxIcon.Question);
                    if (cf == DialogResult.Yes) break;
                    else
                    {
                        phienLV.IsLogoutRequested = true;
                        continue;
                    }
                }
            }
            while (phienLV.IsLogoutRequested);
            //Giải phóng tài nguyên các kiểu
            loginForm.Dispose();

            //hàm kiểm tra kết nối
            static bool TestKetNoi(string connectionString)
            {
                try
                {
                    using (SqlConnection conn = new SqlConnection(connectionString))
                    {
                        conn.Open();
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
}