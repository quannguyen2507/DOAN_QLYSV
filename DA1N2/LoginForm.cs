using DevExpress.Mvvm.Native;
using DevExpress.XtraEditors;
using DevExpress.XtraRichEdit.Import.Doc;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Data.SqlClient;
using System.Drawing;
using System.Linq;
using System.Runtime.CompilerServices;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace DA1N2
{
    public partial class LoginForm : DevExpress.XtraEditors.XtraForm
    {
        int isAuthenticated = 0;
        public LoginForm()
        {
            InitializeComponent();
        }
        //Xác thực thông tin đăng nhập của người dùng nhập
        private int xacThuc(string username, string password)
        {
            isAuthenticated = 0;
            using (SqlConnection conn = new SqlConnection(phienLV.ConnectionString))
            {
                string query = "";
                SqlCommand cmd = null;

                if (!(typ.SelectedItem).Equals("Đối tượng"))
                {
                    string userType = typ.SelectedItem.ToString();
                    if (userType == "Sinh viên")
                    {
                        //MessageBox.Show(userType);
                        phienLV.TypeUser = "SV";
                        query = "SELECT COUNT(*) FROM sinhVien WHERE [Mã sinh viên] = @username AND [Mật khẩu] = @password";
                    }
                    else if (userType == "Giảng viên")
                    {
                        //MessageBox.Show(userType);
                        phienLV.TypeUser = "GV";
                        query = "SELECT COUNT(*) FROM giangVien WHERE [Mã giảng viên] = @username AND [Mật khẩu] = @password";
                    }

                    if (!string.IsNullOrEmpty(query))
                    {
                        cmd = new SqlCommand(query, conn);
                        cmd.Parameters.AddWithValue("@username", username);
                        cmd.Parameters.AddWithValue("@password", password);
                        //MessageBox.Show(":" + username + "_" + password);
                        conn.Open();
                        int count = (int)cmd.ExecuteScalar();
                        conn.Close();

                        if (count > 0)
                        {
                            isAuthenticated = 1;
                            phienLV.CodeUser = username;
                            phienLV.PassUser = password;
                        }
                        //MessageBox.Show(query);
                    }
                }
                else
                {
                    isAuthenticated = 2;
                    MessageBox.Show("Chọn loại tài khoản trước khi đăng nhập.", "Cảnh báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                }
            }
            return isAuthenticated;
        }
        //private void simpleButton1_Click(object sender, EventArgs e)
        //{
        //    int kqxt = 0;
        //    string username = userIn.Text.Trim();
        //    string password = passIn.Text;
        //    if (username.Length == 0 || password.Length == 0)
        //    {
        //        MessageBox.Show("Trường tên đăng nhập và mật khẩu không được trống!", "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Warning);
        //        return;
        //    }
        //    else
        //    {
        //        kqxt = xacThuc(username, password);
        //        if (kqxt == 1)
        //        {
        //            //MessageBox.Show("Đúng");
        //            if (toggleSwitch1.IsOn)
        //            {
        //                phienLV.RMBCode = username;
        //                phienLV.RMBPass = password;
        //            }
        //            else
        //            {
        //                phienLV.RMBCode = null;
        //                phienLV.RMBPass = null;
        //            }

        //            this.DialogResult = DialogResult.OK;
        //            this.Close();
        //        }
        //        else if (kqxt == 0)
        //        {
        //            //MessageBox.Show("Tên đăng nhập hoặc mật khẩu không đúng!", "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
        //            this.DialogResult = DialogResult.No;
        //            this.Close();
        //        }
        //    }

        //}
        //Xử lý sự kiện khi click đăng nhập: Xác thực, nhớ tài khoản,..
        private void simpleButton1_Click(object sender, EventArgs e)
        {
            int kqxt = 0;
            string username = userIn.Text.Trim();
            string password = passIn.Text;

            if (username.Length == 0 || password.Length == 0)
            {
                MessageBox.Show("Trường tên đăng nhập và mật khẩu không được trống!", "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            kqxt = xacThuc(username, password);
            if (kqxt == 1)
            {
                if (toggleSwitch1.IsOn)
                {
                    Properties.Settings.Default.SavedUsername = username;
                    Properties.Settings.Default.SavedPassword = Convert.ToBase64String(Encoding.UTF8.GetBytes(password));
                    Properties.Settings.Default.RememberMe = true;
                    Properties.Settings.Default.Save();
                    phienLV.RMBType = typ.SelectedItem?.ToString();
                }
                else
                {
                    Properties.Settings.Default.SavedUsername = "";
                    Properties.Settings.Default.SavedPassword = "";
                    Properties.Settings.Default.RememberMe = false;
                    Properties.Settings.Default.Save();
                    phienLV.RMBType = null;
                }

                this.DialogResult = DialogResult.OK;
                this.Close();
            }
            else if (kqxt == 0)
            {
                this.DialogResult = DialogResult.No;
                this.Close();
            }
        }
        //Logic ẩn hiển mật khkaaur
        private void checkEdit1_CheckedChanged(object sender, EventArgs e)
        {
            if (checkEdit1.Checked)
            {
                passIn.Properties.PasswordChar = '\0';
            }
            else
            {
                passIn.Properties.PasswordChar = '*';
            }
        }
        private void typ_SelectedValueChanged(object sender, EventArgs e)
        {
            //if (typ.SelectedItem.ToString().Equals("Sinh viên"))
            //{
            //    userIn.Text = "22103100252";
            //    passIn.Text = "Tan@0252";
            //}
        }

        private void LoginForm_Load(object sender, EventArgs e)
        {
            passIn.Properties.PasswordChar = '*';
            if (Properties.Settings.Default.RememberMe)
            {
                userIn.Text = Properties.Settings.Default.SavedUsername;
                passIn.Text = Encoding.UTF8.GetString(Convert.FromBase64String(Properties.Settings.Default.SavedPassword));
                toggleSwitch1.IsOn = true;
                if (!string.IsNullOrEmpty(phienLV.RMBType))
                {
                    typ.SelectedItem = phienLV.RMBType;
                }
            }
            else
            {
                toggleSwitch1.IsOn = false;
            }
        }
    }
}