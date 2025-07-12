using DevExpress.Skins;
using DevExpress.UserSkins;
using DevExpress.XtraWaitForm;
using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using System.Windows.Forms;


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
            Application.EnableVisualStyles();
            Application.SetCompatibleTextRenderingDefault(false);
            CultureInfo culture = new CultureInfo("en-US");
            Thread.CurrentThread.CurrentCulture = culture;
            Thread.CurrentThread.CurrentUICulture = culture;

            //Application.Run(new FormSV());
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
                                    Thread.Sleep(3000);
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
                                    Thread.Sleep(3000);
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
                    var cf = MessageBox.Show("Thoát khỏi chương trình?", "Xác nhận", MessageBoxButtons.YesNo, MessageBoxIcon.Question);
                    if (cf == DialogResult.Yes) break;
                    else
                    {
                        phienLV.IsLogoutRequested = true;
                        continue;
                    }
                }
            }
            while (phienLV.IsLogoutRequested);
            //Giải phóng
            loginForm.Dispose();
        }
    }
}