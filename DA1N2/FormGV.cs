using DA1N2;
using DevExpress.CodeParser;
using DevExpress.DataProcessing.InMemoryDataProcessor;
using DevExpress.Utils;
using DevExpress.Xpo.DB.Helpers;
using DevExpress.XtraBars;
using DevExpress.XtraBars.Navigation;
using DevExpress.XtraCharts;
using DevExpress.XtraCharts.Designer.Native;
using DevExpress.XtraCharts.Native;
using DevExpress.XtraEditors;
using DevExpress.XtraEditors.Repository;
using DevExpress.XtraGrid.Views.Grid;
using DevExpress.XtraScheduler;
using DevExpress.XtraScheduler.Drawing;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Data.SqlClient;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Globalization;
using System.IO;
using System.Linq;
using System.Net.Http;
using System.Net.NetworkInformation;
using System.Runtime.InteropServices;
using System.Security.Policy;
using System.Text;
using System.Threading;
using System.Threading.Tasks;
using System.Windows.Forms;
namespace DA1N2
{
    public partial class FormGV : DevExpress.XtraBars.FluentDesignSystem.FluentDesignForm
    {

        public FormGV()
        {
            CultureInfo culture = new CultureInfo("vi-VN");
            Thread.CurrentThread.CurrentCulture = culture;
            Thread.CurrentThread.CurrentUICulture = culture;
            InitializeComponent();
            accordionControl1.CustomDrawElement += AccordionControl1_CustomDrawElement;

        }
        private void AccordionControl1_CustomDrawElement(object sender, DevExpress.XtraBars.Navigation.CustomDrawElementEventArgs e)
        {
            if (accordionControl1.Width <= 80)
            {
                e.Appearance.Font = new Font("Segoe UI", 9F, FontStyle.Regular);
            }
        }

        public async void FormGV_Load(object sender, EventArgs e)
        {
            if (phienLV.TypeUser == "GV")
            {
                lblMGV.Text = "Giảng viên: " + phienLV.CodeUser;
                //string connectionString = "Server=TUGEND-FAKAS\\TGF_SQLSEVER;Database=dataNCKH2;User Id=sa;Password=Huy@0865567532;";

                using (SqlConnection conn = new SqlConnection(phienLV.ConnectionString))
                {
                    try
                    {
                        conn.Open();

                        string query = "SELECT [Ảnh], [Tên giảng viên], [Học vị] FROM giangVien WHERE [Mã giảng viên] = @MaGV";

                        using (SqlCommand cmd = new SqlCommand(query, conn))
                        {
                            cmd.Parameters.AddWithValue("@MaGV", phienLV.CodeUser);

                            using (SqlDataReader reader = cmd.ExecuteReader())
                            {
                                if (reader.Read())
                                {
                                    string hoTen = reader["Tên giảng viên"]?.ToString();
                                    string trinh =
                                    lblName.Text = "Họ tên: " + hoTen;
                                    lblTrinh.Text = "Trình độ: " + reader["Học vị"]?.ToString();
                                    if (reader["Ảnh"] != DBNull.Value)
                                    {
                                        byte[] imageData = (byte[])reader["Ảnh"];

                                        using (MemoryStream ms = new MemoryStream(imageData))
                                        {
                                            Image img = Image.FromStream(ms);
                                            avaUser.Properties.SizeMode = DevExpress.XtraEditors.Controls.PictureSizeMode.Squeeze;
                                            avaUser.Image = img;
                                            //avaUser.Image = Image.FromFile("D:\\DCIM\\taiNguyenDoAn1\\LTK_Oanh.png");
                                            //avaInHomme.Image = Image.FromFile("D:\\DCIM\\taiNguyenDoAn1\\LTK_Oanh.png");
                                            //avaHome.Image = Image.FromFile("D:\\DCIM\\taiNguyenDoAn1\\LTK_Oanh.png");
                                        }
                                    }
                                    else
                                    {
                                        avaUser.EditValue = null;
                                    }
                                }
                                else
                                {
                                    lblName.Text = "Giấu kỹ quá, k thấy";
                                    avaUser.EditValue = null;
                                }
                            }
                        }
                    }
                    catch (Exception ex)
                    {
                        MessageBox.Show("Lỗi khi truy vấn tên và ảnh giảng viên: " + ex.Message);
                    }
                }
            }
            elementTrangChu.Tag = pageTrangChu;
            elementIn4.Tag = pageThongTin;
            elementUpdateProfile.Tag = pageUpdateThongTin;
            elementStatusProfile.Tag = pageTrangThaiHoSo;
            elementUpdateProfileBC.Tag = pageUpdateHoSo;
            elementDSLopHP.Tag = pageDSLopHP;//
            elementDSLopCV.Tag = pageDSLopCoVan;//
            elementTT.Tag = pageTuongTac;
            elementTraCuu.Tag = pageTraCuu;//
            elementLichDay.Tag = pageLichDay;
            elementDeCuong.Tag = pageQLDeCuong;
            elementYCTDLich.Tag = pageYCThayDoiLich;
            elementNCKH.Tag = pageNCKH;
            elementHDKhoa.Tag = pageCuocThiHD;
            elementHDCLB.Tag = pageCLB;
            elementThiDua.Tag = pageThiDuaKhenThuong;
            elementDuAnKhac.Tag = pageDuAnKhac;
            elementTTLHphong.Tag = pageLH;
            elemenGopY.Tag = pageGopY;
            elementHopThu.Tag = PageHopThuPhanHoi;
            elementQLDiem.Tag = pageQLDiem;
            if (await IsNetworkAvailable())
            {
                barButtonItem2.ImageOptions.Image = Properties.Resources.bolocalization_16x16;
                barButtonItem2.Caption = "Trạng thái: Đang kết nối";
            }
            else
            {
                barButtonItem2.ImageOptions.Image = Properties.Resources.warning_16x16;
                barButtonItem2.Caption = "Trạng thái: Mất kết nối";
            }
            showTT();

            schedulerControl1.Start = DateTime.Today;
            //AddAppointment("Đồ án 1\nLớp: DHTI16A5HN-67514\nTiết: 4-6\nPhòng HA9-308\nGiảng viên: Lê T.K.Oanh", new DateTime(2025, 7, 14, 9, 30, 0), new DateTime(2025, 7, 14, 11, 55, 0), 1);
            //AddAppointment("Chủ nghĩa xã hội khoa học\nLớp: DHTI16A5HN-4217\nTiết: 7-9\nPhòng HA9-308\nGiảng viên: Trần Thị Hương", new DateTime(2025, 7, 14, 12, 30, 0), new DateTime(2025, 7, 14, 14, 55, 0), 2);
            //AddAppointment("Học sâu\nLớp: DHTI16A5HN-3271\nTiết: 4-6\nPhòng HA9-308\nGiảng viên: Bùi Văn Tân", new DateTime(2025, 7, 15, 14, 0, 0), new DateTime(2025, 7, 15, 15, 30, 0), 3);
            //AddAppointment("Chủ nghĩa xã hội khoa học\nLớp: DHTI16A5HN-4217\nTiết: 1-3\nPhòng HA9-308\nGiảng viên: Trần Thị Hương", new DateTime(2025, 7, 16, 7, 0, 0), new DateTime(2025, 7, 16, 9, 25, 0), 3);
            //AddAppointment("Học sâu\nLớp: DHTI16A5HN-3271\nTiết: 4-6\nPhòng HA9-308\nGiảng viên: Bùi Văn Tân", new DateTime(2025, 7, 16, 9, 30, 0), new DateTime(2025, 7, 16, 11, 55, 0), 3);
            //AddAppointment("Đồ án 1\nLớp: DHTI16A5HN-67514\nTiết: 1-3\nPhòng HA9-308\nGiảng viên: Lê T.K.Oanh", new DateTime(2025, 7, 17, 7, 0, 0), new DateTime(2025, 7, 17, 9, 25, 0), 3);
            //AddAppointment("Học sâu\nLớp: DHTI16A5HN-3271\nTiết: 4-6\nPhòng HA9-308\nGiảng viên: Bùi Văn Tân", new DateTime(2025, 7, 17, 9, 30, 0), new DateTime(2025, 7, 17, 11, 55, 0), 3);
            //AddAppointment("Đồ án 1\nLớp: DHTI16A5HN-67514\nTiết: 4-6\nPhòng HA9-308\nGiảng viên: Lê T.K.Oanh", new DateTime(2025, 7, 18, 9, 30, 0), new DateTime(2025, 7, 18, 11, 55, 0), 3);
            AddAppointment(
        "Đồ án 1", "DHTI16A5HN-67514", "4-6", "HA9-308", "Lê T.K.Oanh",
        new DateTime(2025, 7, 14, 9, 30, 0), new DateTime(2025, 7, 14, 11, 55, 0), 1);

            AddAppointment(
                "Chủ nghĩa xã hội khoa học", "DHTI16A5HN-4217", "7-9", "HA9-308", "Trần Thị Hương",
                new DateTime(2025, 7, 14, 12, 30, 0), new DateTime(2025, 7, 14, 14, 55, 0), 2);

            AddAppointment(
                "Học sâu", "DHTI16A5HN-3271", "4-6", "HA9-308", "Bùi Văn Tân",
                new DateTime(2025, 7, 15, 14, 0, 0), new DateTime(2025, 7, 15, 15, 30, 0), 3);

            AddAppointment(
                "Chủ nghĩa xã hội khoa học", "DHTI16A5HN-4217", "1-3", "HA9-308", "Trần Thị Hương",
                new DateTime(2025, 7, 16, 7, 0, 0), new DateTime(2025, 7, 16, 9, 25, 0), 3);

            AddAppointment(
                "Học sâu", "DHTI16A5HN-3271", "4-6", "HA9-308", "Bùi Văn Tân",
                new DateTime(2025, 7, 16, 9, 30, 0), new DateTime(2025, 7, 16, 11, 55, 0), 3);

            AddAppointment(
                "Đồ án 1", "DHTI16A5HN-67514", "1-3", "HA9-308", "Lê T.K.Oanh",
                new DateTime(2025, 7, 17, 7, 0, 0), new DateTime(2025, 7, 17, 9, 25, 0), 3);

            AddAppointment(
                "Học sâu", "DHTI16A5HN-3271", "4-6", "HA9-308", "Bùi Văn Tân",
                new DateTime(2025, 7, 17, 9, 30, 0), new DateTime(2025, 7, 17, 11, 55, 0), 3);

            AddAppointment(
                "Đồ án 1", "DHTI16A5HN-67514", "4-6", "HA9-308", "Lê T.K.Oanh",
                new DateTime(2025, 7, 18, 9, 30, 0), new DateTime(2025, 7, 18, 11, 55, 0), 3);
            timer1.Interval = 3000;
            timer1.Start();
        }
        private void AddAppointment(string monHoc, string lop, string tiet, string phong, string giangVien,
                            DateTime start, DateTime end, int labelId)
        {
            Appointment apt = schedulerDataStorage1.Appointments.CreateAppointment(AppointmentType.Normal);
            
            apt.Description = $"Lớpkkkk: {lop}\nTiết: {tiet}\nPhòng: {phong}\nGiảng viên: {giangVien}";
            string fullText = $"{monHoc}      \nLớp: {lop}        \nTiết: {tiet}\nPhòng: {phong}\nGiảng viên: {giangVien}";

            apt.Subject = fullText;


            apt.Start = start;
            apt.End = end;
            apt.LabelKey = labelId;

            schedulerDataStorage1.Appointments.Add(apt);
        }
       


        private bool _isFirstShown = true;
        private void FormGV_Shown(object sender, EventArgs e)
        {
            if (_isFirstShown)
            {
                _isFirstShown = false;
                MessageBox.Show("Đăng nhập thành công với tư cách Giảng viên!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
            cbbSLCV.Properties.Items.Clear();
            foreach (string lop in phienLV.DanhSachLopDanhNghia)
            {
                cbbSLCV.Properties.Items.Add(lop);
            }
            if (cbbSLCV.Properties.Items.Count > 0)
            {
                cbbSLCV.SelectedIndex = 0;
            }
            cbbLHP.Properties.Items.Clear();
            foreach (string lop in phienLV.DanhSachLopHocPhan)
            {
                cbbLHP.Properties.Items.Add(lop);
            }
            if (cbbLHP.Properties.Items.Count > 0)
            {
                cbbLHP.SelectedIndex = 0;
            }
        }
        //public void LoadData()
        //{
        //    Thread.Sleep(3000);
        //}
        private void showTT()
        {
            DataTable dt = new DataTable();
            dt.Columns.Add("colBDT");
            dt.Columns.Add("colNDT");
            dt.Columns.Add("colCN");
            dt.Columns.Add("colNTN");
            dt.Rows.Add("Đại học", "Đại học xây dựng", "Công nghệ phần mềm", 2019);
            dt.Rows.Add("Thạc sĩ", "Đại học CMC", "Công nghệ phần cứng", 2012);
            gridControl1.DataSource = dt;
            gridView1.OptionsBehavior.Editable = false;
            gridView1.OptionsView.ShowIndicator = false;
            gridView1.OptionsSelection.EnableAppearanceFocusedCell = false;
            gridView1.OptionsSelection.EnableAppearanceFocusedRow = false;
            gridView1.OptionsSelection.MultiSelect = false;
            DataTable dt1 = new DataTable();
            dt1.Columns.Add("colLT");
            dt1.Columns.Add("colCC");
            dt1.Columns.Add("colND");
            dt1.Columns.Add("colXL");
            dt1.Rows.Add("Ngoại ngữ", "Ielts", "All", 6.5);
            dt1.Rows.Add("Tin học", "MOS", "Office", "Pass");
            gridControl2.DataSource = dt1;
            gridView2.OptionsBehavior.Editable = false;
            gridView2.OptionsView.ShowIndicator = false;
            gridView2.OptionsSelection.EnableAppearanceFocusedCell = false;
            gridView2.OptionsSelection.EnableAppearanceFocusedRow = false;
            gridView2.OptionsSelection.MultiSelect = false;

            DataTable dt2 = new DataTable();
            dt2.Columns.Add("collSTT");
            dt2.Columns.Add("colTime");
            dt2.Columns.Add("colViTRi");
            dt2.Columns.Add("colLV");
            dt2.Columns.Add("colCQ");
            dt2.Rows.Add("01", "2011-2014", "Bác sĩ", "Nha khoa", "Bệnh viện Xanh Pôn");
            dt2.Rows.Add("02", "2014-2017", "Thỉnh giảng", "Lập trình cơ bản", "UNETI");
            dt2.Rows.Add("03", "2017-2026", "Giảng viên", "Nhập môn hacker", "UNETI");
            dt2.Rows.Add("04", "", "", "", "");
            gridControl3.DataSource = dt2;
            gridView3.OptionsBehavior.Editable = false;
            gridView3.OptionsView.ShowIndicator = false;
            gridView3.OptionsSelection.EnableAppearanceFocusedCell = false;
            gridView3.OptionsSelection.EnableAppearanceFocusedRow = false;
            gridView3.OptionsSelection.MultiSelect = false;

            DataTable dt3 = new DataTable();
            dt3.Columns.Add("colSTT");
            dt3.Columns.Add("colTenBaiBao");
            dt3.Columns.Add("colTG");
            dt3.Columns.Add("colNCB");
            dt3.Columns.Add("colNACB");
            dt3.Rows.Add("01", "Hệ thống chiếm quyền điều khiển vũ khí hạt nhân trên mọi tọa độ địa cầu", "Tác giả", "Diễn đàn kín không ai biết theo link trên", "2030");
            dt3.Rows.Add("02", "Công nghệ du hành đa vũ trụ ", "Đồng sáng tác", "Tạp chí dải ngân hà", "2090");
            dt3.Rows.Add("03", "Kỹ năng điều khiển quỹ đạo hệ mặt trời nâng cao cho người mới bắt đầu", "Trùm cuối", "Diễn đàn nội tại con người", "2042");
            dt3.Rows.Add("04", "Nhật ký khám phá thế giới lượng tử cùng Ant Man", "Tác giả", "Báo xuyên lục địa", "2027");
            dt3.Rows.Add("05", "Hành trình thỉnh kinh cùng Đường Tăng dưới góc nhìn của Người Sắt", "Người pịa", "Tạp chí lá cải", "2034");
            dt3.Rows.Add("06", "", "", "", "");
            gridControl4.DataSource = dt3;
            gridView4.OptionsBehavior.Editable = false;
            gridView4.OptionsView.ShowIndicator = false;
            gridView4.OptionsSelection.EnableAppearanceFocusedCell = false;
            gridView4.OptionsSelection.EnableAppearanceFocusedRow = false;
            gridView4.OptionsSelection.MultiSelect = false;
            gridView4.OptionsView.RowAutoHeight = true;
            RepositoryItemMemoEdit memoEdit = new RepositoryItemMemoEdit();
            memoEdit.WordWrap = true;
            gridControl4.RepositoryItems.Add(memoEdit);
            gridView4.Columns["colSTT"].ColumnEdit = memoEdit;
            gridView4.Columns["colTenBaiBao"].ColumnEdit = memoEdit;
            gridView4.Columns["colTG"].ColumnEdit = memoEdit;
            gridView4.Columns["colNCB"].ColumnEdit = memoEdit;
            gridView4.Columns["colNACB"].ColumnEdit = memoEdit;

            DataTable dt4 = new DataTable();
            dt4.Columns.Add("colSTTs");
            dt4.Columns.Add("colTenSach");
            dt4.Columns.Add("colCB");
            dt4.Columns.Add("colNXB");
            dt4.Columns.Add("colNACBS");
            dt4.Rows.Add("01", "Nhập môn lập trình", "Chủ biên", "Thiếu niên", "2022");
            dt4.Rows.Add("02", "Ngôn ngữ lập trình Chat-GPT", "Thành viên", "Thời đại", "2024");
            dt4.Rows.Add("03", "", "", "", "");
            gridControl5.DataSource = dt4;
            gridView5.OptionsBehavior.Editable = false;
            gridView5.OptionsView.ShowIndicator = false;
            gridView5.OptionsSelection.EnableAppearanceFocusedCell = false;
            gridView5.OptionsSelection.EnableAppearanceFocusedRow = false;
            gridView5.OptionsSelection.MultiSelect = false;

            DataTable dt5 = new DataTable();
            dt5.Columns.Add("colSTTNC");
            dt5.Columns.Add("colTenDeTai");
            dt5.Columns.Add("colVaiTroNC");
            dt5.Columns.Add("colCoSo");
            dt5.Columns.Add("colNAHT");
            dt5.Rows.Add("01", "Ứng dụng mạng nơron học sâu trên đồ thị trọng số để đo lường độ tương tự của các thuật ngữ y tế", "Chủ nhiệm", "UNETI", "2024");
            dt5.Rows.Add("02", "Phát hiện nội dung sao chép trong tài liệu song ngữ Anh-Việt theo tiếp cận học sâu", "Chủ nhiệm", "UNETI", "2023");
            dt5.Rows.Add("03", "", "", "", "");
            gridControl6.DataSource = dt5;
            gridView6.OptionsBehavior.Editable = false;
            gridView6.OptionsView.ShowIndicator = false;
            gridView6.OptionsSelection.EnableAppearanceFocusedCell = false;
            gridView6.OptionsSelection.EnableAppearanceFocusedRow = false;
            gridView6.OptionsSelection.MultiSelect = false;
            gridView6.OptionsView.RowAutoHeight = true;
            RepositoryItemMemoEdit memoEdit1 = new RepositoryItemMemoEdit();
            memoEdit1.WordWrap = true;
            gridControl4.RepositoryItems.Add(memoEdit1);
            gridView6.Columns["colSTTNC"].ColumnEdit = memoEdit1;
            gridView6.Columns["colTenDeTai"].ColumnEdit = memoEdit1;
            gridView6.Columns["colVaiTroNC"].ColumnEdit = memoEdit1;
            gridView6.Columns["colCoSo"].ColumnEdit = memoEdit1;
            gridView6.Columns["colNAHT"].ColumnEdit = memoEdit1;

            panel1.Size = new Size(400, 34);
            panel1.BackColor = Color.White;
            panel1.Padding = new Padding(0);
            panel1.BorderStyle = BorderStyle.None;

            GraphicsPath path = new GraphicsPath();
            int radius = 18;
            Rectangle rect = new Rectangle(0, 0, panel1.Width, panel1.Height);
            path.AddArc(rect.X, rect.Y, radius, radius, 180, 90);
            path.AddArc(rect.Right - radius, rect.Y, radius, radius, 270, 90);
            path.AddArc(rect.Right - radius, rect.Bottom - radius, radius, radius, 0, 90);
            path.AddArc(rect.X, rect.Bottom - radius, radius, radius, 90, 90);
            path.CloseAllFigures();
            panel1.Region = new Region(path);

            searchControl1.Size = new Size(340, 26);
            searchControl1.Location = new Point(0, 4);
            searchControl1.Properties.NullValuePrompt = "🔍 Tìm kiếm nhanh thông tin...";
            searchControl1.Properties.NullValuePromptShowForEmptyValue = true;
            searchControl1.Properties.ShowClearButton = true;
            searchControl1.Properties.BorderStyle = DevExpress.XtraEditors.Controls.BorderStyles.NoBorder;
            searchControl1.Font = new Font("Segoe UI", 10);
            searchControl1.BackColor = Color.White;

            simpleButton1.Size = new Size(50, 26);
            GraphicsPath btnPath = new GraphicsPath();
            int btnRadius = 15;
            Rectangle btnRect = new Rectangle(0, 0, simpleButton1.Width, simpleButton1.Height);

            btnPath.AddArc(btnRect.X, btnRect.Y, btnRadius, btnRadius, 180, 90);
            btnPath.AddArc(btnRect.Right - btnRadius, btnRect.Y, btnRadius, btnRadius, 270, 90);
            btnPath.AddArc(btnRect.Right - btnRadius, btnRect.Bottom - btnRadius, btnRadius, btnRadius, 0, 90);
            btnPath.AddArc(btnRect.X, btnRect.Bottom - btnRadius, btnRadius, btnRadius, 90, 90);
            btnPath.CloseAllFigures();

            simpleButton1.Region = new Region(btnPath);
            simpleButton1.Location = new Point(340, 4);
            simpleButton1.Text = "🔍";
            simpleButton1.Font = new Font("Segoe UI", 10);
            simpleButton1.Appearance.BackColor = Color.LightSkyBlue;
            simpleButton1.Appearance.ForeColor = Color.White;
            simpleButton1.Appearance.Options.UseBackColor = true;
            simpleButton1.Appearance.Options.UseForeColor = true;
            simpleButton1.LookAndFeel.Style = DevExpress.LookAndFeel.LookAndFeelStyle.UltraFlat;
            simpleButton1.LookAndFeel.UseDefaultLookAndFeel = false;

            if (!panel1.Controls.Contains(searchControl1))
                panel1.Controls.Add(searchControl1);
            if (!panel1.Controls.Contains(simpleButton1))
                panel1.Controls.Add(simpleButton1);

            panel1.Left = (this.ClientSize.Width - panel1.Width) / 2;
            this.Resize += (s, ev) =>
            {
                panel1.Left = (this.ClientSize.Width - panel1.Width) / 2;
            };
            panel1.Top = 15;

            Dictionary<LinkLabel, string> mapLinks = new()
            {
                { linkminhKhai, "https://www.google.com/maps/embed?pb=!1m18!1m12!1m3!1d3724.9235761780233!2d105.86297007494115!3d20.995700380645342!2m3!1f0!2f0!3f0!3m2!1i1024!2i768!4f13.1!3m3!1m2!1s0x3135ac05404c1b1d%3A0xd865d467337f19d0!2zVHLGsOG7nW5nIMSQ4bqhaSBI4buNYyBLaW5oIFThur8gS-G7uSBUaHXhuq10IEPDtG5nIE5naGnhu4dw!5e0!3m2!1svi!2s!4v1751558001851!5m2!1svi!2s" },
                { linkmyXa, " https://www.google.com/maps/embed?pb=!1m18!1m12!1m3!1d3739.330910376523!2d106.13991127492403!3d20.410459381088668!2m3!1f0!2f0!3f0!3m2!1i1024!2i768!4f13.1!3m3!1m2!1s0x3135de11b4f526e1%3A0xd74ef2d6116aa872!2zVHLGsOG7nW5nIMSQ4bqhaSBo4buNYyBLaW5oIHThur8gLSBL4bu5IHRodeG6rXQgQ8O0bmcgbmdoaeG7h3AgLSBDxqEgc-G7nyAyIE5hbSDEkOG7i25o!5e0!3m2!1svi!2s!4v1751558033603!5m2!1svi!2s" },
                { linklinhNam, "https://www.google.com/maps/embed?pb=!1m18!1m12!1m3!1d3725.308390899031!2d105.87334587494061!3d20.98027168065691!2m3!1f0!2f0!3f0!3m2!1i1024!2i768!4f13.1!3m3!1m2!1s0x3135ad8325fe9061%3A0x17cc9e09d9270e15!2sUneti%20L%C4%A9nh%20Nam!5e0!3m2!1svi!2s!4v1751558075667!5m2!1svi!2s" },
                //{ linklinhNam,  },
                { linktranHD, "https://www.google.com/maps/embed?pb=!1m18!1m12!1m3!1d3738.852037540213!2d106.16673947850188!3d20.430169232273037!2m3!1f0!2f0!3f0!3m2!1i1024!2i768!4f13.1!3m3!1m2!1s0x3135e74fb0d4850d%3A0xee26ae56afef40f!2zMzUzIFRy4bqnbiBIxrBuZyDEkOG6oW8sIEPhu61hIELhuq9jLCBOYW0gxJDhu4tuaCwgVmnhu4d0IE5hbQ!5e0!3m2!1svi!2s!4v1751558101447!5m2!1svi!2s" }
            };
            foreach (var kvp in mapLinks)
            {
                kvp.Key.LinkColor = Color.Blue;
                kvp.Key.VisitedLinkColor = Color.Purple;
                kvp.Key.ActiveLinkColor = Color.Red;

                kvp.Key.LinkClicked += (s, e) =>
                {
                    var linkLabel = s as LinkLabel;
                    if (linkLabel != null && mapLinks.TryGetValue(linkLabel, out string url))
                    {
                        ShowMap(url);
                    }
                };
            }
            ShowMap(mapLinks[linklinhNam]);

            int tietDaDay = 56;
            int tongSoTiet = 63;
            int tietChuaDay = tongSoTiet - tietDaDay;
            Series series = new Series("Tiến trình giảng dạy", ViewType.Doughnut);
            series.Points.Add(new SeriesPoint("Đã dạy", tietDaDay));
            series.Points.Add(new SeriesPoint("Chưa dạy", tietChuaDay));

            chartControl1.Series.Clear();
            chartControl1.Series.Add(series);

            series.Points[0].Color = Color.SkyBlue;
            series.Points[1].Color = Color.LightCoral;
            chartControl1.Legend.Visibility = DevExpress.Utils.DefaultBoolean.False;

            series.LabelsVisibility = DevExpress.Utils.DefaultBoolean.True;
            if (series.Label is PieSeriesLabel pieLabel)
            {
                pieLabel.Position = PieSeriesLabelPosition.Inside;
                pieLabel.TextPattern = "{VP:p0}";
                pieLabel.Font = new Font("Segoe UI", 10, FontStyle.Bold);
            }

            if (series.View is DoughnutSeriesView view)
            {
                view.HoleRadiusPercent = 40;
            }

            using (SqlConnection conn = new SqlConnection(phienLV.ConnectionString))
            {
                try
                {
                    conn.Open();
                    string query = "SELECT [Ảnh], [Tên giảng viên], [Học vị], [Ngày sinh],[Email], [Số điện thoại],[Khoa viện],[Phòng ban],[Chức vụ],[Học hàm] FROM giangVien WHERE [Mã giảng viên] = @MaGV";
                    using (SqlCommand cmd = new SqlCommand(query, conn))
                    {
                        cmd.Parameters.AddWithValue("@MaGV", phienLV.CodeUser);

                        using (SqlDataReader reader = cmd.ExecuteReader())
                        {
                            if (reader.Read())
                            {
                                lblHomeName.Text += reader["Tên giảng viên"]?.ToString();
                                lblDetailName.Text += reader["Tên giảng viên"]?.ToString(); ;
                                lblHomeNgaySinh.Text += reader["Ngày sinh"]?.ToString();
                                lblDetailNgaySinh.Text += reader["Ngày sinh"]?.ToString();
                                lblHomeHocHam.Text += reader["Học hàm"]?.ToString();
                                lblDetailHocHam.Text += reader["Học hàm"]?.ToString();
                                lblHomeHocVi.Text += reader["Học vị"]?.ToString();
                                lblDetailHocVi.Text += reader["Học vị"]?.ToString();
                                lblHomeChucVu.Text += reader["Chức vụ"]?.ToString();
                                lblHomePhongBan.Text += reader["Phòng ban"]?.ToString();
                                lblHomeEmail.Text += reader["Email"]?.ToString();
                                lblDetailEmail.Text += reader["Email"]?.ToString();
                                lblDetailSDT.Text += reader["Số điện thoại"]?.ToString();
                                lblHomeKhoa.Text += reader["Khoa viện"]?.ToString();
                                if (!(reader.IsDBNull(reader.GetOrdinal("Học hàm"))))
                                {
                                    labelControl41.Text += "2015";
                                    labelControl9.Text += "2015";
                                }
                                if (!(reader.IsDBNull(reader.GetOrdinal("Học vị"))))
                                {
                                    labelControl40.Text += "2018";
                                    labelControl10.Text += "2018";
                                }
                                if (reader.IsDBNull(reader.GetOrdinal("Phòng ban")))
                                {
                                    simpleButton6.Enabled = false;
                                    checkQuyenQT.Enabled = false;
                                }
                                //MessageBox.Show(reader["Phòng ban"].ToString());
                                if (reader["Ảnh"] != DBNull.Value)
                                {
                                    byte[] imageData = (byte[])reader["Ảnh"];

                                    using (MemoryStream ms = new MemoryStream(imageData))
                                    {
                                        Image img = Image.FromStream(ms);
                                        //avaUser.Image = Image.FromFile("D:\\DCIM\\taiNguyenDoAn1\\LTK_Oanh.png");
                                        //avaInHomme.Image = Image.FromFile("D:\\DCIM\\taiNguyenDoAn1\\LTK_Oanh.png");
                                        //avaHome.Image = Image.FromFile("D:\\DCIM\\taiNguyenDoAn1\\LTK_Oanh.png");
                                        avaInHome.Image = img;
                                        avaHome.Image = img;
                                    }
                                }
                                else
                                {
                                    avaUser.EditValue = null;
                                }
                            }
                            else
                            {
                                lblName.Text = "Giấu kỹ quá, k thấy";
                                avaUser.EditValue = null;
                            }
                        }
                    }
                    string query1 = "SELECT [Tên lớp] FROM lopDanhNghia WHERE [Mã giảng viên] = @MaGV";
                    using (SqlCommand cmd1 = new SqlCommand(query1, conn))
                    {
                        cmd1.Parameters.AddWithValue("@MaGV", phienLV.CodeUser);

                        using (SqlDataReader reader1 = cmd1.ExecuteReader())
                        {
                            while (reader1.Read())
                            {
                                string tenLop = reader1["Tên lớp"]?.ToString();
                                if (!string.IsNullOrWhiteSpace(tenLop))
                                {
                                    phienLV.DanhSachLopDanhNghia.Add(tenLop);
                                }
                            }
                        }
                        lblHomeCV.Text += phienLV.DanhSachLopDanhNghia.Count.ToString();
                    }

                    string query2 = "SELECT DISTINCT [Tên môn], [Mã học phần] FROM lopHocPhan WHERE [Mã giảng viên] = @MaGV";
                    using (SqlCommand cmd2 = new SqlCommand(query2, conn))
                    {
                        cmd2.Parameters.AddWithValue("@MaGV", phienLV.CodeUser);

                        using (SqlDataReader reader2 = cmd2.ExecuteReader())
                        {
                            int dtt = 0;
                            while (reader2.Read())
                            {
                                string tenMon = reader2["Tên môn"]?.ToString();
                                string MaHP = reader2["Mã học phần"]?.ToString();

                                if (!string.IsNullOrWhiteSpace(tenMon))
                                {
                                    if (dtt != 0) lblHomeBM.Text += "             -" + tenMon;
                                    else lblHomeBM.Text += " -" + tenMon;
                                    if (!string.IsNullOrWhiteSpace(MaHP)) phienLV.DanhSachLopHocPhan.Add(MaHP);
                                    dtt += 1;
                                }
                            }
                        }
                    }

                }
                catch (Exception ex)
                {
                    MessageBox.Show("Lỗi khi truy vấn tên và ảnh giảng viên: " + ex.Message);
                }
            }
        }
        private async void ShowMap(string embedUrl)
        {
            if (webView2.CoreWebView2 == null)
            {
                await webView2.EnsureCoreWebView2Async();
            }

            string html = $@"
        <html>
        <head><meta http-equiv='X-UA-Compatible' content='IE=edge'></head>
        <body style='margin:0;padding:0;border:1;'>
            <iframe 
                src='{embedUrl}' 
                width='100%' 
                height='100%' 
                style='border:1;' 
                allowfullscreen='' 
                loading='lazy' 
                referrerpolicy='no-referrer-when-downgrade'>
            </iframe>
        </body>
        </html>";

            webView2.NavigateToString(html);
        }


        public async Task<bool> IsNetworkAvailable()
        {
            try
            {
                using (var client = new HttpClient())
                {
                    client.Timeout = TimeSpan.FromSeconds(5);
                    using (var response = await client.GetAsync("http://www.google.com"))
                    {
                        return response.IsSuccessStatusCode;
                    }
                }
            }
            catch
            {
                return false;
            }
        }
        private void timer1_Tick(object sender, EventArgs e)
        {
            UpdateNetworkStatus();
        }

        private async void UpdateNetworkStatus()
        {
            if (await IsNetworkAvailable())
            {
                barButtonItem2.ImageOptions.Image = Properties.Resources.bolocalization_16x16;
                barButtonItem2.Caption = "Trạng thái: Đang kết nối";
            }
            else
            {
                barButtonItem2.ImageOptions.Image = Properties.Resources.warning_16x16;
                barButtonItem2.Caption = "Trạng thái: Mất kết nối";
            }
        }

        private void dieuHuongTrangClick(object sender, DevExpress.XtraBars.Navigation.SelectedElementChangedEventArgs e)
        {
            if (e.Element?.Tag is NavigationPage targetPage)
            {
                navigationFrame2.SelectedPage = targetPage;
                accordionControl1.OptionsMinimizing.State = DevExpress.XtraBars.Navigation.AccordionControlState.Minimized;
                if (targetPage == pageDSLopCoVan)
                {
                    if (!phienLV.DanhSachLopDanhNghia.Any())
                    {
                        MessageBox.Show("Bạn không có thông tin lớp cố vấn!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    }
                    else
                    {

                    }
                }
            }
        }
        private void simpleButton2_Click(object sender, EventArgs e)
        {
            //navigationFrame2.SelectedPage = pageDSLopHP;
            accordionControl1.SelectedElement = elementDSLopHP;
            accordionControl1.OptionsMinimizing.State = DevExpress.XtraBars.Navigation.AccordionControlState.Minimized;
        }

        private void simpleButton3_Click(object sender, EventArgs e)
        {
            //navigationFrame2.SelectedPage = pageDSLopCoVan;
            accordionControl1.SelectedElement = elementDSLopCV;
            accordionControl1.OptionsMinimizing.State = DevExpress.XtraBars.Navigation.AccordionControlState.Minimized;
            if (!phienLV.DanhSachLopDanhNghia.Any())
            {
                MessageBox.Show("Bạn không có thông tin lớp cố vấn!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
        }
        private void simpleButton4_Click(object sender, EventArgs e)
        {
            //navigationFrame2.SelectedPage = pageLichDay;
            accordionControl1.SelectedElement = elementLichDay;
            accordionControl1.OptionsMinimizing.State = DevExpress.XtraBars.Navigation.AccordionControlState.Minimized;
        }
        private void simpleButton5_Click(object sender, EventArgs e)
        {
            //navigationFrame2.SelectedPage = PageHopThuPhanHoi;
            accordionControl1.SelectedElement = elementHopThu;
            accordionControl1.OptionsMinimizing.State = DevExpress.XtraBars.Navigation.AccordionControlState.Minimized;
        }
        private void simpleButton6_Click(object sender, EventArgs e)
        {
            pheDuyetCuaBro FormPD = new pheDuyetCuaBro();
            FormPD.ShowDialog();
        }
        private void checkQuyenQT_EditValueChanged(object sender, EventArgs e)
        {
            if (checkQuyenQT.Checked)
            {
                using (SqlConnection conn = new SqlConnection(phienLV.ConnectionString))
                {
                    try
                    {
                        conn.Open();
                        String queryLoad = "SELECT distinct [Tên lớp]  FROM [lopDanhNghia]";
                        using (SqlCommand cmd1 = new SqlCommand(queryLoad, conn))
                        {
                            using (SqlDataReader reader1 = cmd1.ExecuteReader())
                            {

                                while (reader1.Read())
                                {
                                    string tenLop = reader1["Tên lớp"]?.ToString();
                                    if (!string.IsNullOrWhiteSpace(tenLop))
                                    {
                                        cbbSLCV.Properties.Items.Add(tenLop);
                                    }
                                }
                            }
                        }
                    }
                    catch (Exception ex) { MessageBox.Show("lỗi: " + ex.ToString()); }
                }
            }
            else if (!checkQuyenQT.Checked)
            {
                cbbSLCV.Properties.Items.Clear();
                foreach (string lop in phienLV.DanhSachLopDanhNghia)
                {
                    cbbSLCV.Properties.Items.Add(lop);
                }
            }
            if (cbbSLCV.Properties.Items.Count > 0 && !cbbSLCV.Properties.Items.Contains(cbbSLCV.Text))
            {
                cbbSLCV.SelectedIndex = 0;
            }
        }
        private void cbbSLCV_SelectedIndexChanged(object sender, EventArgs e)
        {
            string lopDaChon = cbbSLCV.SelectedItem?.ToString()?.Trim();
            if (string.IsNullOrEmpty(lopDaChon)) return;
            using (SqlConnection conn = new SqlConnection(phienLV.ConnectionString))
            {
                try
                {
                    conn.Open();
                    string queryLoadDSCV = "Select * from sinhVien where [Tên lớp] = @tenlop";
                    using (SqlCommand cmd = new SqlCommand(queryLoadDSCV, conn))
                    {
                        cmd.Parameters.AddWithValue("@tenlop", lopDaChon);
                        using (SqlDataAdapter adapter = new SqlDataAdapter(cmd))
                        {
                            DataTable dt = new DataTable();
                            adapter.Fill(dt);
                            //if (dt.Rows.Count == 0)
                            //{
                            //    MessageBox.Show("Không có sinh viên nào thuộc lớp: " + lopDaChon);
                            //}
                            DataTable dtCustom = new DataTable();
                            dtCustom.Columns.Add("STT", typeof(int));
                            dtCustom.Columns.Add("Mã sinh viên", typeof(string));
                            dtCustom.Columns.Add("Họ và tên", typeof(string));
                            dtCustom.Columns.Add("Giới tính", typeof(string));
                            dtCustom.Columns.Add("Quê quán", typeof(string));
                            dtCustom.Columns.Add("Ngày sinh", typeof(DateTime));
                            dtCustom.Columns.Add("Trạng thái", typeof(string));
                            int stt = 1;
                            foreach (DataRow row in dt.Rows)
                            {
                                //MessageBox.Show(row["Ngày sinh"].GetType().ToString());
                                dtCustom.Rows.Add(
                                    stt++,
                                    row["Mã sinh viên"],
                                    row["Họ và tên"],
                                    row["Giới tính"],
                                    row["Quê quán"],
                                    row["Ngày sinh"],
                                    row["Trạng thái"]
                                );
                            }
                            gridDSLCV.DataSource = dtCustom;
                            //gridDSLCV.MainView.PopulateColumns();
                            //(gridDSLCV.MainView as GridView)?.BestFitColumns();
                        }
                    }
                }
                catch (Exception ex)
                {
                    MessageBox.Show("Lỗi khi tải danh sách sinh viên: " + ex.Message);
                }
            }
        }

        private void gridView7_FocusedRowChanged(object sender, DevExpress.XtraGrid.Views.Base.FocusedRowChangedEventArgs e)
        {
            groupControl5.Visible = true;
            labelControl19.Visible = true;
            GridView view = sender as GridView;
            if (view == null || e.FocusedRowHandle < 0) return;
            DataRow row = view.GetDataRow(e.FocusedRowHandle);
            if (row == null) return;
            lblCTMSV.ResetText();
            lblCTMSV.Text = "Mã sinh viên: " + row["Mã sinh viên"]?.ToString();
            lblCTHT.ResetText();
            lblCTHT.Text = "Họ và tên: " + row["Họ và tên"]?.ToString();
            lblCTGT.ResetText();
            lblCTGT.Text = "Giới tính: " + row["Giới tính"]?.ToString();
            lblCTTrangThai.ResetText();
            lblCTTrangThai.Text = "Trạng thái: " + row["Trạng thái"]?.ToString();
            NDHuyNgaySinh.Text = "Ngày sinh: " + Convert.ToDateTime(row["Ngày sinh"]).ToString("dd/MM/yyyy");
            using (SqlConnection conn = new SqlConnection(phienLV.ConnectionString))
            {
                try
                {
                    conn.Open();
                    string maNganh = "";

                    using (SqlCommand cmd = new SqlCommand("SELECT [Tên lớp], [Mã ngành] FROM sinhVien WHERE [Mã sinh viên] = @MSV", conn))
                    {
                        cmd.Parameters.AddWithValue("@MSV", row["Mã sinh viên"]?.ToString());
                        using (SqlDataReader reader = cmd.ExecuteReader())
                        {
                            if (reader.Read())
                            {
                                lblCTLDN.Text = "Lớp danh nghĩa: " + reader["Tên lớp"]?.ToString();
                                maNganh = reader["Mã ngành"]?.ToString();
                            }
                        }
                    }
                    if (!string.IsNullOrEmpty(maNganh))
                    {
                        using (SqlCommand cmd2 = new SqlCommand("SELECT [Tên ngành] FROM chuyenNganh WHERE [Mã ngành] = @Mnganh", conn))
                        {
                            cmd2.Parameters.AddWithValue("@Mnganh", maNganh);
                            using (SqlDataReader reader2 = cmd2.ExecuteReader())
                            {
                                if (reader2.Read())
                                {
                                    string tenNganh = reader2["Tên ngành"]?.ToString();
                                    lblCTKhoa.Text = "Khoa: " + tenNganh;
                                    lblCTNganh.Text = "Ngành: " + tenNganh;
                                }
                            }
                        }
                    }
                }
                catch (Exception ex)
                {
                    MessageBox.Show("Lỗi khi tải dữ liệu: " + ex.Message);
                }
            }
        }


        private void checkEdit1_CheckedChanged(object sender, EventArgs e)
        {
            if (checkEdit1.Checked)
            {
                using (SqlConnection conn = new SqlConnection(phienLV.ConnectionString))
                {
                    try
                    {
                        conn.Open();
                        String queryLoad = "SELECT [Mã học phần],[Tên môn] FROM [lopHocPhan] where [Mã giảng viên] = @mgv";
                        using (SqlCommand cmd1 = new SqlCommand(queryLoad, conn))
                        {
                            cmd1.Parameters.AddWithValue("@mgv", phienLV.CodeUser);
                            using (SqlDataReader reader1 = cmd1.ExecuteReader())
                            {

                                while (reader1.Read())
                                {
                                    string tenLop = reader1["Mã học phần"]?.ToString() + " - " + reader1["Tên môn"]?.ToString();
                                    if (!string.IsNullOrWhiteSpace(tenLop))
                                    {
                                        cbbLHP.Properties.Items.Add(tenLop);
                                    }
                                }
                            }
                        }
                    }
                    catch (Exception ex) { MessageBox.Show("lỗi: " + ex.ToString()); }
                }
            }
            else if (!checkEdit1.Checked)
            {
                cbbSLCV.Properties.Items.Clear();
                foreach (string lop in phienLV.DanhSachLopHocPhan)
                {
                    cbbSLCV.Properties.Items.Add(lop);
                }
            }
            if (cbbSLCV.Properties.Items.Count > 0 && !cbbSLCV.Properties.Items.Contains(cbbSLCV.Text))
            {
                cbbSLCV.SelectedIndex = 0;
            }
        }
        private void dangXuatClick(object sender, EventArgs e)
        {
            DialogResult result = MessageBox.Show("Bạn có chắc chắn muốn đăng xuất?", "Đăng xuất", MessageBoxButtons.YesNo, MessageBoxIcon.Question);
            if (result == DialogResult.Yes)
            {
                phienLV.IsLogoutRequested = true;
                this.Close();
            }
        }

        private void iconFB_Click(object sender, EventArgs e)
        {
            String url = "https://www.facebook.com/Daihoc.uneti/?locale=vi_VN";
            webView2.CoreWebView2.Navigate(url);
        }

        private void iconYT_Click(object sender, EventArgs e)
        {

            //String url = "https://www.youtube.com/?app=desktop&hl=vi";
            //String url = "https://youtu.be/3wrBc2ut-ko?si=KaP7ZqMAGeb_GFV9";
            //webView2.CoreWebView2.Navigate(url);
            webView2.Source = new Uri("https://www.youtube.com/embed/3wrBc2ut-ko?autoplay=1&vq=hd1080");
        }

        private void iconW_DoubleClick(object sender, EventArgs e)
        {
            //ShowMap("https://id.zalo.me/account");
            webView2.CoreWebView2.Navigate("https://id.zalo.me/account");
        }

        private void FormGV_FormClosed(object sender, FormClosedEventArgs e)
        {
            //MessageBox.Show("FormGV_FormClosed");
        }

        private void FormGV_FormClosing(object sender, FormClosingEventArgs e)
        {
            var rs = MessageBox.Show("Xác nhận thoát chương trình?", "Confirm", MessageBoxButtons.YesNo);
        }

        private void cbbLHP_SelectedIndexChanged(object sender, EventArgs e)
        {

        }
        private void LoadDSLHP()
        {

        }

        
    }
}
