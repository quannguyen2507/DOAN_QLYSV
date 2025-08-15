using DA1N2;
using DevExpress.CodeParser;
using DevExpress.DataAccess.Sql;
using DevExpress.DataProcessing.InMemoryDataProcessor;
using DevExpress.Diagram.Core.Native.Generation;
using DevExpress.Mvvm.Native;
using DevExpress.PivotGrid.OLAP.Mdx;
using DevExpress.Utils;
using DevExpress.Xpo.DB.Helpers;
using DevExpress.XtraBars;
using DevExpress.XtraBars.Navigation;
using DevExpress.XtraCharts;
using DevExpress.XtraCharts.Designer.Native;
using DevExpress.XtraCharts.Native;
using DevExpress.XtraEditors;
using DevExpress.XtraEditors.Repository;
using DevExpress.XtraGrid.Columns;
using DevExpress.XtraGrid.Views.BandedGrid;
using DevExpress.XtraGrid.Views.Grid;
using DevExpress.XtraScheduler;
using DevExpress.XtraScheduler.Drawing;
using DevExpress.XtraScheduler.Xml;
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
using System.Windows.Controls.Primitives;
using System.Windows.Forms;
using static DevExpress.Utils.Drawing.Helpers.NativeMethods;
namespace DA1N2
{
    public partial class FormGV : DevExpress.XtraBars.FluentDesignSystem.FluentDesignForm
    {
        private FormThongBao currentThongBaoForm;
        private List<string> danhSachCotBiKhoa = new List<string>();
        public FormGV()
        {
            CultureInfo culture = new CultureInfo("vi-VN");
            Thread.CurrentThread.CurrentCulture = culture;
            Thread.CurrentThread.CurrentUICulture = culture;
            InitializeComponent();
            accordionControl1.CustomDrawElement += AccordionControl1_CustomDrawElement;

        }
        //Vẽ lại các item giả trong menu
        private void AccordionControl1_CustomDrawElement(object sender, DevExpress.XtraBars.Navigation.CustomDrawElementEventArgs e)
        {
            if (accordionControl1.Width <= 80)
            {
                e.Appearance.Font = new Font("Segoe UI", 9F, FontStyle.Regular);
            }
        }
        //Tải các thông tin tương ứng với người dùng
        public async void FormGV_Load(object sender, EventArgs e)
        {
            if (phienLV.TypeUser == "GV")
            {
                lblMGV.Text = "Giảng viên: " + phienLV.CodeUser;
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

            //schedulerControl1.Start = new DateTime(2025, 6, 30);
            schedulerControl1.Start = DateTime.Today;
            DateTime week1 = new DateTime(2025, 7, 14);
            DateTime week2 = week1.AddDays(7);
            DateTime week3 = week1.AddDays(14);
            DateTime recurrenceEnd = new DateTime(2025, 8, 31);

            AddRecurringAppointment("Đồ án 1", "DHTI16A5HN-67514", "4-6", "HA9-308", "Lê T.K.Oanh",
                DayOfWeek.Monday, new TimeSpan(9, 30, 0), new TimeSpan(11, 55, 0), week1, recurrenceEnd, 1);//1_đỏ

            AddRecurringAppointment("Chủ nghĩa xã hội khoa học", "DHTI16A5HN-4217", "7-9", "HA9-308", "Trần Thị Hương",
                DayOfWeek.Monday, new TimeSpan(12, 30, 0), new TimeSpan(14, 55, 0), week1, recurrenceEnd, 3);//3_lục

            AddRecurringAppointment("Học sâu", "DHTI16A5HN-3271", "2-4", "HA9-308", "Bùi Văn Tân",
                DayOfWeek.Tuesday, new TimeSpan(7, 50, 0), new TimeSpan(10, 15, 0), week1, recurrenceEnd, 2);//2_lam

            AddRecurringAppointment("Chủ nghĩa xã hội khoa học", "DHTI16A5HN-4217", "1-3", "HA9-308", "Trần Thị Hương",
                DayOfWeek.Wednesday, new TimeSpan(7, 0, 0), new TimeSpan(9, 25, 0), week1, recurrenceEnd, 3);//4_cam nhạt

            AddRecurringAppointment("Học sâu", "DHTI16A5HN-3271", "8-10", "HA9-308", "Bùi Văn Tân",
                DayOfWeek.Wednesday, new TimeSpan(13, 20, 0), new TimeSpan(15, 45, 0), week1, recurrenceEnd, 2);

            AddRecurringAppointment("Đồ án 1", "DHTI16A5HN-67514", "1-3", "HA9-308", "Lê T.K.Oanh",
                DayOfWeek.Thursday, new TimeSpan(7, 0, 0), new TimeSpan(9, 25, 0), week1, recurrenceEnd, 1);

            AddRecurringAppointment("Học sâu", "DHTI16A5HN-3271", "10-12", "HA9-308", "Vũ Anh Tuấn",
                DayOfWeek.Thursday, new TimeSpan(15, 00, 0), new TimeSpan(17, 25, 0), week1, recurrenceEnd, 8);

            AddRecurringAppointment("Đồ án 1", "DHTI16A5HN-67514", "4-6", "HA9-308", "Lê T.K.Oanh",
                DayOfWeek.Friday, new TimeSpan(9, 30, 0), new TimeSpan(11, 55, 0), week1, recurrenceEnd, 1);//8_chàm

            timer1.Start();
            KTAV();
        }
        //Hàm thêm các buổi học vào lịch
        private void AddRecurringAppointment(string monHoc, string lop, string tiet, string phong, string giangVien,
    DayOfWeek thu, TimeSpan startTime, TimeSpan endTime, DateTime recurrenceStartDate, DateTime recurrenceEndDate, int labelId)
        {
            DateTime startDate = recurrenceStartDate.Date;

            while (startDate.DayOfWeek != thu)
                startDate = startDate.AddDays(1);

            DateTime start = startDate.Date + startTime;
            DateTime end = startDate.Date + endTime;

            Appointment apt = schedulerDataStorage1.Appointments.CreateAppointment(AppointmentType.Pattern);

            apt.Subject = $"{monHoc} \nLớp: {lop}";
            apt.Location = phong;
            apt.Description = $"Tiết: {tiet}\nPhòng: {phong}\nGiảng viên: {giangVien}";
            apt.Start = start;
            apt.End = end;
            apt.LabelKey = labelId;


            RecurrenceInfo recInfo = new RecurrenceInfo
            {
                Type = RecurrenceType.Weekly,
                Periodicity = 1,
                Range = RecurrenceRange.EndByDate,
                Start = start,
                End = end,
                WeekDays = ConvertToWeekDays(thu)
            };

            recInfo.End = recurrenceEndDate;

            apt.RecurrenceInfo.Assign(recInfo);
            schedulerDataStorage1.Appointments.Add(apt);
        }


        WeekDays ConvertToWeekDays(DayOfWeek day)
        {
            return day switch
            {
                DayOfWeek.Monday => WeekDays.Monday,
                DayOfWeek.Tuesday => WeekDays.Tuesday,
                DayOfWeek.Wednesday => WeekDays.Wednesday,
                DayOfWeek.Thursday => WeekDays.Thursday,
                DayOfWeek.Friday => WeekDays.Friday,
                DayOfWeek.Saturday => WeekDays.Saturday,
                DayOfWeek.Sunday => WeekDays.Sunday,
                _ => WeekDays.Monday
            };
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
            cbbDiemHP.Properties.Items.Clear();
            foreach (string lop in phienLV.DanhSachLopHocPhan)
            {
                cbbLHP.Properties.Items.Add(lop);
                cbbDiemHP.Properties.Items.Add(lop);
            }
            if (cbbLHP.Properties.Items.Count > 0)
            {
                cbbLHP.SelectedIndex = 0;
            }
            if (cbbDiemHP.Properties.Items.Count > 0)
            {
                cbbDiemHP.SelectedIndex = 0;
            }

        }
        //Kiểm tra phòng ban chức vụ để  phân quyền cấp 2 cho giảng viên, giới hạn các quyền ngoài phạm vi của người  dùng
        private void KTAV()
        {
            String phongBan = null;
            using (SqlConnection conn = new SqlConnection(phienLV.ConnectionString))
            {
                try
                {
                    conn.Open();
                    string query = "select [Phòng ban] FROM giangVien WHERE [Mã giảng viên] = @MaGV";
                    using (SqlCommand cmd = new SqlCommand(query, conn))
                    {
                        cmd.Parameters.AddWithValue("@MaGV", phienLV.CodeUser);

                        using (SqlDataReader reader = cmd.ExecuteReader())
                        {
                            if (reader.Read())
                            {
                                phongBan = reader["Phòng ban"]?.ToString();

                            }
                            else
                            {

                            }
                        }
                    }
                }
                catch (Exception ex)
                {
                    MessageBox.Show("Lỗi " + ex.Message);
                }
            }
            //MessageBox.Show("Phòng ban: " + phongBan);
            if (string.IsNullOrWhiteSpace(phongBan))
            {
                checkEdit2.Enabled = false;
                checkEdit1.Enabled = false;
                checkQuyenQT.Enabled = false;
                simpleButton7.Enabled = false;
                simpleButton8.Enabled = false;
                simpleButton10.Enabled = false;
            }
            else if (phongBan.Equals("Phòng khảo thí & DBCL"))
            {
                checkEdit2.Enabled = true;
                checkEdit1.Enabled = false;
                checkQuyenQT.Enabled = false;

            }
            else if (phongBan.Equals("Chính trị-công tác SV"))
            {
                checkEdit1.Enabled = true;
                checkQuyenQT.Enabled = true;
                checkEdit2.Enabled = false;
                simpleButton32.Enabled = true;
            }
        }
        //Hiển thị thông tin người dùng  là giảng viên lên form, lưu các thông tin như danh sách lớp học của họ vào dữ liệu cục bộ để tiện xử lý về sau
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
                                if (reader["Ngày sinh"] != DBNull.Value)
                                {
                                    DateTime ngaySinh = (DateTime)reader["Ngày sinh"];
                                    lblHomeNgaySinh.Text += " " + ngaySinh.ToString("dd/MM/yyyy");
                                    lblDetailNgaySinh.Text += " " + ngaySinh.ToString("dd/MM/yyyy");
                                }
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
                                        avaIHome.Image = img;
                                        avaShome.Image = img;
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

                        using (
                            SqlDataReader reader2 = cmd2.ExecuteReader())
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
        //Hàm hiển thị bản đồ tương ứng và mặc định là cơ sở dạng dạy chính của giảng viên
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
        //Hàm kiểm tra  internet có  đang có sẵn không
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
        //Cạp nhật thông tin trạng thái mạng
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
        //Xử lý tác vụ điều hướng trên menu
        private void dieuHuongTrangClick(object sender, DevExpress.XtraBars.Navigation.SelectedElementChangedEventArgs e)
        {
            if (e.Element?.Tag is NavigationPage targetPage)
            {
                if (currentThongBaoForm != null && !currentThongBaoForm.IsDisposed && currentThongBaoForm.Visible)
                {
                    currentThongBaoForm.Hide();
                    currentThongBaoForm.Dispose();
                }
                navigationFrame2.SelectedPage = targetPage;
                accordionControl1.OptionsMinimizing.State = DevExpress.XtraBars.Navigation.AccordionControlState.Minimized;
                if (targetPage == pageDSLopCoVan)
                {
                    if (!phienLV.DanhSachLopDanhNghia.Any())
                    {
                        MessageBox.Show("Bạn không có thông tin lớp cố vấn!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    }
                }
                else if (targetPage == pageDSLopHP)
                {
                    if (!phienLV.DanhSachLopHocPhan.Any())
                    {
                        MessageBox.Show("Bạn không có thông tin lớp giảng dạy!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    }
                }
                if (targetPage != pageTrangChu)
                {
                    //webView2.Source = new Uri("https://www.youtube.com/embed/3wrBc2ut-ko?autoplay=1&vq=hd1080");
                    //await webView2.EnsureCoreWebView2Async();
                    //webView2.CoreWebView2.Navigate("about:blank");
                    ShowMap("https://www.google.com/maps/embed?pb=!1m18!1m12!1m3!1d3725.308390899031!2d105.87334587494061!3d20.98027168065691!2m3!1f0!2f0!3f0!3m2!1i1024!2i768!4f13.1!3m3!1m2!1s0x3135ad8325fe9061%3A0x17cc9e09d9270e15!2sUneti%20L%C4%A9nh%20Nam!5e0!3m2!1svi!2s!4v1751558075667!5m2!1svi!2s");

                }
            }
        }
        //Xử lý điều hướng nhanh ở trang chủ
        private void simpleButton2_Click(object sender, EventArgs e)
        {
            accordionControl1.SelectedElement = elementDSLopHP;
            accordionControl1.OptionsMinimizing.State = DevExpress.XtraBars.Navigation.AccordionControlState.Minimized;
        }

        private void simpleButton3_Click(object sender, EventArgs e)
        {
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
        //Mở bảng thông báo
        private void simpleButton6_Click(object sender, EventArgs e)
        {
            if (currentThongBaoForm != null && !currentThongBaoForm.IsDisposed)
            {
                if (currentThongBaoForm.Visible)
                {
                    currentThongBaoForm.Hide();
                    currentThongBaoForm.Dispose();
                }
                else
                {
                    currentThongBaoForm.Show();
                }
                return;
            }

            currentThongBaoForm = new FormThongBao();
            this.AddOwnedForm(currentThongBaoForm);
            currentThongBaoForm.Size = new Size(570, 370);

            Point location = this.PointToScreen(simpleButton6.Location);
            location.Y += simpleButton6.Height - (320 + 20);
            location.X += 15 - 50;
            currentThongBaoForm.Location = location;

            currentThongBaoForm.FormClosed += (s, args) =>
            {
                currentThongBaoForm = null;
            };

            currentThongBaoForm.Show();
        }
        private void simpleButton15_Click(object sender, EventArgs e)
        {
            //QLDiem
            accordionControl1.SelectedElement = elementQLDiem;
            accordionControl1.OptionsMinimizing.State = DevExpress.XtraBars.Navigation.AccordionControlState.Minimized;
        }
        //Thay đổi quyền quản trị ở trang lớp danh nghĩa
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
                simpleButton7.Enabled = true;
                simpleButton8.Enabled = true;
                simpleButton10.Enabled = true;

                simpleButton9.Enabled = false;
                simpleButton11.Enabled = false;
                simpleButton12.Enabled = false;
            }
            else if (!checkQuyenQT.Checked)
            {
                cbbSLCV.Properties.Items.Clear();
                foreach (string lop in phienLV.DanhSachLopDanhNghia)
                {
                    cbbSLCV.Properties.Items.Add(lop);
                }
                simpleButton7.Enabled = false;
                simpleButton8.Enabled = false;
                simpleButton10.Enabled = false;

                simpleButton9.Enabled = true;
                simpleButton11.Enabled = true;
                simpleButton12.Enabled = true;
            }
            if (cbbSLCV.Properties.Items.Count > 0 && !cbbSLCV.Properties.Items.Contains(cbbSLCV.Text))
            {
                cbbSLCV.SelectedIndex = 0;
            }
        }
        //Hiển thị thông tin danh sách lớp danh nghĩa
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
        //Hamf resher để làm mới dannh sách
        private void simpleButton33_Click(object sender, EventArgs e)
        {
            cbbSLCV_SelectedIndexChanged(sender, e);
        }
        //Hàm hiển thị thông tin chi tiết của sinh viên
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

        //Thay đổi quyền người dùng ở trang lớp học phần
        private void checkEdit1_CheckedChanged(object sender, EventArgs e)
        {
            if (checkEdit1.Checked)
            {
                using (SqlConnection conn = new SqlConnection(phienLV.ConnectionString))
                {
                    try
                    {
                        conn.Open();
                        String queryLoad = "SELECT [Mã học phần],[Tên môn] FROM [lopHocPhan]";
                        using (SqlCommand cmd1 = new SqlCommand(queryLoad, conn))
                        {
                            using (SqlDataReader reader1 = cmd1.ExecuteReader())
                            {

                                while (reader1.Read())
                                {
                                    string tenLop = reader1["Mã học phần"]?.ToString();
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
        //Hiển thị danh sách lớp học phần, vẽ biểu đồ và đánh dấu lại khi họn lớp trong cbb
        private void cbbLHP_SelectedIndexChanged(object sender, EventArgs e)
        {
            int siSo = 0;
            string lopDaChon = cbbLHP.SelectedItem?.ToString()?.Trim();
            if (string.IsNullOrEmpty(lopDaChon)) return;
            using (SqlConnection conn = new SqlConnection(phienLV.ConnectionString))
            {
                try
                {
                    conn.Open();
                    string queryLoadDSCV = "SELECT  sv.[Mã sinh viên], sv.[Họ và tên], sv.[Giới tính], sv.[Quê quán], sv.[Ngày sinh], sv.[Tên lớp], sv.[Mã ngành], sv.[Trạng thái] FROM diemHocPhan dhp JOIN sinhVien sv ON dhp.[Mã sinh viên] = sv.[Mã sinh viên] WHERE dhp.[Mã học phần] = @mhp;";
                    using (SqlCommand cmd = new SqlCommand(queryLoadDSCV, conn))
                    {
                        cmd.Parameters.AddWithValue("@mhp", lopDaChon);
                        using (SqlDataAdapter adapter = new SqlDataAdapter(cmd))
                        {
                            DataTable dt = new DataTable();
                            adapter.Fill(dt);
                            DataTable dtCustom = new DataTable();
                            dtCustom.Columns.Add("STT", typeof(int));
                            dtCustom.Columns.Add("MSV", typeof(string));
                            dtCustom.Columns.Add("HVT", typeof(string));
                            dtCustom.Columns.Add("GT", typeof(string));
                            dtCustom.Columns.Add("QQ", typeof(string));
                            dtCustom.Columns.Add("NS", typeof(DateTime));
                            dtCustom.Columns.Add("CP", typeof(bool));
                            dtCustom.Columns.Add("KP", typeof(bool));
                            dtCustom.Columns.Add("GC", typeof(string));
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
                                    false,
                                    false,
                                    ""
                                );
                            }
                            siSo = stt;
                            gridDSLHP.DataSource = dtCustom;
                            gridView9.CellValueChanged -= gridView9_CellValueChanged;
                            gridView9.CellValueChanged += gridView9_CellValueChanged;
                            gridView9.Columns["STT"].OptionsColumn.AllowEdit = false;
                            gridView9.Columns["MSV"].OptionsColumn.AllowEdit = false;
                            gridView9.Columns["HVT"].OptionsColumn.AllowEdit = false;
                            gridView9.Columns["GT"].OptionsColumn.AllowEdit = false;
                            gridView9.Columns["QQ"].OptionsColumn.AllowEdit = false;
                            gridView9.Columns["NS"].OptionsColumn.AllowEdit = false;
                            lblSiSoLHP.Text = "Sĩ số: " + siSo;
                        }
                    }
                    String querryLoad = "SELECT  lhp.[Tên môn], lhp.[Số tín chỉ], lhp.[Học kì], gv.[Tên giảng viên], cn.[Thuộc khoa], lhp.[Mã ngành] FROM lopHocPhan lhp JOIN giangVien gv ON lhp.[Mã giảng viên] = gv.[Mã giảng viên] JOIN chuyenNganh cn ON lhp.[Mã ngành] = cn.[Mã ngành] WHERE lhp.[Mã học phần] = @maHocPhan;";
                    using (SqlCommand cmd = new SqlCommand(querryLoad, conn))
                    {
                        cmd.Parameters.AddWithValue("@maHocPhan", lopDaChon);
                        try
                        {
                            using (SqlDataReader reader = cmd.ExecuteReader())
                            {
                                if (reader.Read())
                                {
                                    lblTenMonHP.Text = "Tên môn: " + reader["Tên môn"].ToString();
                                    lblSTCHP.Text = "Số tín chỉ: " + reader["Số tín chỉ"].ToString();
                                    lblHKHP.Text = "Học kỳ: " + reader["Học kì"].ToString();
                                    lblTGVHP.Text = "Giảng viên: " + reader["Tên giảng viên"].ToString();
                                    lblKhoaHP.Text = "Thuộc khoa: " + reader["Thuộc khoa"].ToString();
                                    lblMaNganhHP.Text = "Mã ngành: " + reader["Mã ngành"].ToString();
                                }
                                else
                                {
                                    MessageBox.Show("Không tìm thấy học phần có mã: " + lopDaChon);
                                }
                            }
                        }
                        catch (Exception ex)
                        {
                            MessageBox.Show("Lỗi khi truy vấn: " + ex.Message);
                        }
                    }
                }
                catch (Exception ex)
                {
                    MessageBox.Show("Lỗi khi tải danh sách sinh viên: " + ex.Message);
                }
            }
            VeBieuDoXepLoai(lopDaChon);

        }
        //Hàm vẽ biểu đồ kqht của lớp đó sơ với các lớp khác
        private void VeBieuDoXepLoai(string maHPChon)
        {
            List<string> danhSachMaHP = phienLV.DanhSachLopHocPhan;
            if (danhSachMaHP == null || danhSachMaHP.Count == 0)
                return;

            chartControl2.Series.Clear();
            chartControl2.CustomDrawSeriesPoint -= ChartControl2_CustomDrawSeriesPoint;
            chartControl2.CustomDrawSeriesPoint += ChartControl2_CustomDrawSeriesPoint;

            Series seriesTB = new Series("Trung bình", ViewType.StackedBar);
            Series seriesKha = new Series("Khá", ViewType.StackedBar);
            Series seriesGioi = new Series("Giỏi", ViewType.StackedBar);

            ((StackedBarSeriesView)seriesTB.View).Color = Color.Orange;
            ((StackedBarSeriesView)seriesKha.View).Color = Color.LightBlue;
            ((StackedBarSeriesView)seriesGioi.View).Color = Color.MediumSeaGreen;

            using (SqlConnection conn = new SqlConnection(phienLV.ConnectionString))
            {
                conn.Open();
                foreach (string maHP in danhSachMaHP)
                {
                    string query = @"
                SELECT 
                    lhp.[Mã học phần],
                    SUM(CASE WHEN dhp.[Điểm tổng kết môn] BETWEEN 5 AND 6.4 THEN 1 ELSE 0 END) AS [Trung bình],
                    SUM(CASE WHEN dhp.[Điểm tổng kết môn] BETWEEN 6.5 AND 7.9 THEN 1 ELSE 0 END) AS [Khá],
                    SUM(CASE WHEN dhp.[Điểm tổng kết môn] BETWEEN 8 AND 10 THEN 1 ELSE 0 END) AS [Giỏi]
                FROM lopHocPhan lhp
                LEFT JOIN diemHocPhan dhp ON lhp.[Mã học phần] = dhp.[Mã học phần]
                WHERE lhp.[Mã học phần] = @maHP
                GROUP BY lhp.[Mã học phần]";

                    SqlCommand cmd = new SqlCommand(query, conn);
                    cmd.Parameters.AddWithValue("@maHP", maHP);
                    SqlDataReader reader = cmd.ExecuteReader();

                    if (reader.Read())
                    {
                        string maLHP = reader["Mã học phần"].ToString();
                        double tb = Convert.ToDouble(reader["Trung bình"]);
                        double kha = Convert.ToDouble(reader["Khá"]);
                        double gioi = Convert.ToDouble(reader["Giỏi"]);
                        double tong = tb + kha + gioi;

                        string labelTB = tb >= 5 ? $"{Math.Round(tb * 100 / tong)}%" : null;
                        string labelKha = kha >= 5 ? $"{Math.Round(kha * 100 / tong)}%" : null;
                        string labelGioi = gioi >= 5 ? $"{Math.Round(gioi * 100 / tong)}%" : null;

                        SeriesPoint p1 = new SeriesPoint(maLHP, tb) { Tag = labelTB };
                        SeriesPoint p2 = new SeriesPoint(maLHP, kha) { Tag = labelKha };
                        SeriesPoint p3 = new SeriesPoint(maLHP, gioi) { Tag = labelGioi };

                        if (maHP == maHPChon)
                        {
                            p1.Color = Color.DarkOrange;
                            p2.Color = Color.DodgerBlue;
                            p3.Color = Color.DarkGreen;
                        }

                        seriesTB.Points.Add(p1);
                        seriesKha.Points.Add(p2);
                        seriesGioi.Points.Add(p3);
                    }

                    reader.Close();
                }
            }

            chartControl2.Series.AddRange(new[] { seriesTB, seriesKha, seriesGioi });

            foreach (Series s in chartControl2.Series)
            {
                StackedBarSeriesLabel label = s.Label as StackedBarSeriesLabel;
                if (label != null)
                {
                    //label.Visible = true;
                    label.TextPattern = "";
                    label.ResolveOverlappingMode = ResolveOverlappingMode.Default;
                }
            }

            XYDiagram diagram = chartControl2.Diagram as XYDiagram;
            if (diagram != null)
            {
                diagram.AxisX.Title.Text = "Mã lớp học phần";
                diagram.AxisY.Title.Text = "Số lượng sinh viên";
                diagram.AxisX.Title.Visibility = DevExpress.Utils.DefaultBoolean.True;
                diagram.AxisY.Title.Visibility = DevExpress.Utils.DefaultBoolean.True;
            }

            chartControl2.Titles.Clear();
            chartControl2.Titles.Add(new ChartTitle()
            {
                Text = "So sánh xếp loại theo lớp học phần"
            });
            chartControl2.Legend.Visibility = DevExpress.Utils.DefaultBoolean.True;
        }
        private void ChartControl2_CustomDrawSeriesPoint(object sender, CustomDrawSeriesPointEventArgs e)
        {
            if (e.SeriesPoint.Tag is string label && !string.IsNullOrEmpty(label))
            {
                e.LabelText = label;
            }
            else
            {
                e.LabelText = "";
            }
        }


        //Logic ràng buộc điểm danh vắng
        private void gridView9_CellValueChanged(object sender, DevExpress.XtraGrid.Views.Base.CellValueChangedEventArgs e)
        {
            if (e.Column.FieldName == "CP")
            {
                bool cp = Convert.ToBoolean(gridView9.GetRowCellValue(e.RowHandle, "CP"));
                if (cp)
                {
                    gridView9.SetRowCellValue(e.RowHandle, "KP", false);
                }
            }
            else if (e.Column.FieldName == "KP")
            {
                bool kp = Convert.ToBoolean(gridView9.GetRowCellValue(e.RowHandle, "KP"));
                if (kp)
                {
                    gridView9.SetRowCellValue(e.RowHandle, "CP", false);
                }
            }
        }
        //Nút đăng cuất
        private void dangXuatClick(object sender, EventArgs e)
        {
            DialogResult result = MessageBox.Show("Bạn có chắc chắn muốn đăng xuất?", "Đăng xuất", MessageBoxButtons.YesNo, MessageBoxIcon.Question);
            if (result == DialogResult.Yes)
            {
                phienLV.IsLogoutRequested = true;
                this.Close();
            }
        }
        //Các  icon link ở trang chủ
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
            //DialogResult rs = MessageBox.Show("Xác nhận thoát chương trình?", "Confirm", MessageBoxButtons.YesNo);
            //if()

        }
        //Quyền quản trị điểm, khóa/mở cột điểm
        private void checkEdit2_CheckedChanged(object sender, EventArgs e)
        {
            if (checkEdit2.Checked)
            {
                using (SqlConnection conn = new SqlConnection(phienLV.ConnectionString))
                {
                    try
                    {
                        conn.Open();
                        String queryLoad = "SELECT [Mã học phần],[Tên môn] FROM [lopHocPhan]";
                        using (SqlCommand cmd1 = new SqlCommand(queryLoad, conn))
                        {
                            using (SqlDataReader reader1 = cmd1.ExecuteReader())
                            {
                                while (reader1.Read())
                                {
                                    string tenLop = reader1["Mã học phần"]?.ToString();
                                    if (!string.IsNullOrWhiteSpace(tenLop))
                                    {
                                        cbbDiemHP.Properties.Items.Add(tenLop);
                                    }
                                }
                            }
                        }
                    }
                    catch (Exception ex) { MessageBox.Show("lỗi: " + ex.ToString()); }
                }
                btnLUL.Enabled = true;
                checkedComboBoxEdit3.Enabled = true;
            }
            else if (!checkEdit2.Checked)
            {
                cbbDiemHP.Properties.Items.Clear();
                foreach (string lop in phienLV.DanhSachLopHocPhan)
                {
                    cbbDiemHP.Properties.Items.Add(lop);
                }
                btnLUL.Enabled = false;
                checkedComboBoxEdit3.Enabled = false;
            }
            if (cbbDiemHP.Properties.Items.Count > 0 && !cbbDiemHP.Properties.Items.Contains(cbbDiemHP.Text))
            {
                cbbDiemHP.SelectedIndex = 0;
            }
        }
        //Xử lý điểm danh và tính điểm chuyên cần
        private void simpleButton24_Click(object sender, EventArgs e)
        {
            int soTinChi = 0;
            String maHocPhan = cbbDiemHP.Text;
            using (SqlConnection conn = new SqlConnection(phienLV.ConnectionString))
            {
                conn.Open();
                string sqlSoTC = "SELECT [Số tín chỉ] FROM lopHocPhan WHERE [Mã học phần] = @mhp";
                using (SqlCommand cmd = new SqlCommand(sqlSoTC, conn))
                {
                    cmd.Parameters.AddWithValue("@mhp", maHocPhan);
                    object result = cmd.ExecuteScalar();
                    soTinChi = result != null ? Convert.ToInt32(result) : 0;
                }
            }
            using (SqlConnection conn = new SqlConnection(phienLV.ConnectionString))
            {
                conn.Open();

                for (int i = 0; i < gridView9.RowCount; i++)
                {
                    string maSV = gridView9.GetRowCellValue(i, "MSV")?.ToString();
                    bool cp = Convert.ToBoolean(gridView9.GetRowCellValue(i, "CP"));
                    bool kp = Convert.ToBoolean(gridView9.GetRowCellValue(i, "KP"));
                    if (cp || kp)
                    {
                        //MessageBox.Show(maSV + "   " + cp + "   " + kp);
                        string updateQuery = "";

                        if (cp)
                        {
                            updateQuery = "update diemHocPhan set TietCP = TietCP + @SoTC where[Mã sinh viên] = @MaSV AND[Mã học phần] = @MaHP";
                        }
                        else if (kp)
                        {
                            updateQuery = "update diemHocPhan set TietKP = TietKP + @SoTC where[Mã sinh viên] = @MaSV AND[Mã học phần] = @MaHP";
                        }

                        using (SqlCommand cmd = new SqlCommand(updateQuery, conn))
                        {
                            cmd.Parameters.AddWithValue("@SoTC", soTinChi);
                            cmd.Parameters.AddWithValue("@MaSV", maSV);
                            cmd.Parameters.AddWithValue("@MaHP", maHocPhan);
                            cmd.ExecuteNonQuery();
                        }
                    }
                }
            }
            CapNhatDiemTuDong();
            MessageBox.Show("Đã lưu thông tin điểm danh");
        }
        //Hiển thị danh sách lớp học phần cùng kết quả hocj tập để quản lý
        private void cbbDiemHP_SelectedValueChanged(object sender, EventArgs e)
        {
            moKhoaDiem();
            string lopDaChon = cbbDiemHP.SelectedItem?.ToString()?.Trim();
            if (string.IsNullOrEmpty(lopDaChon)) return;
            using (SqlConnection conn = new SqlConnection(phienLV.ConnectionString))
            {
                try
                {
                    conn.Open();
                    string query = @"SELECT sv.[Mã sinh viên], sv.[Họ và tên], sv.[Giới tính], sv.[Ngày sinh], sv.[Quê quán], sv.[Tên lớp], sv.[Mã ngành], dhp.[Điểm chuyên cần],
                    dhp.[Điểm hs1-1], dhp.[Điểm hs1-2], dhp.[Điểm hs1-3], dhp.[Điểm hs1-4], dhp.[Điểm hs2-1], dhp.[Điểm hs2-2], dhp.[Điểm hs2-3],
                    dhp.[Điểm hs2-4], dhp.[Điểm TB thường kì], dhp.[Điểm thi], dhp.[Điểm tổng kết môn] FROM diemHocPhan dhp
                    JOIN sinhVien sv ON dhp.[Mã sinh viên] = sv.[Mã sinh viên] WHERE dhp.[Mã học phần] = @mhp;";

                    using (SqlCommand cmd = new SqlCommand(query, conn))
                    {
                        cmd.Parameters.AddWithValue("@mhp", lopDaChon);

                        using (SqlDataAdapter adapter = new SqlDataAdapter(cmd))
                        {
                            DataTable dt = new DataTable();
                            adapter.Fill(dt);

                            DataTable dtCustom = new DataTable();
                            dtCustom.Columns.Add("STT", typeof(int));
                            dtCustom.Columns.Add("MSV", typeof(string));
                            dtCustom.Columns.Add("HVT", typeof(string));
                            dtCustom.Columns.Add("GT", typeof(string));
                            dtCustom.Columns.Add("NS", typeof(DateTime));
                            dtCustom.Columns.Add("Dhs11", typeof(float));
                            dtCustom.Columns.Add("Dhs12", typeof(float));
                            dtCustom.Columns.Add("Dhs13", typeof(float));
                            dtCustom.Columns.Add("Dhs14", typeof(float));
                            dtCustom.Columns.Add("Dhs21", typeof(float));
                            dtCustom.Columns.Add("Dhs22", typeof(float));
                            dtCustom.Columns.Add("Dhs23", typeof(float));
                            dtCustom.Columns.Add("Dhs24", typeof(float));
                            dtCustom.Columns.Add("TBTK", typeof(float));
                            dtCustom.Columns.Add("DT", typeof(float));
                            dtCustom.Columns.Add("TBM", typeof(float));
                            dtCustom.Columns.Add("DG", typeof(string));
                            dtCustom.Columns.Add("XL", typeof(string));
                            dtCustom.Columns.Add("GC", typeof(string));

                            int stt = 1;
                            foreach (DataRow row in dt.Rows)
                            {
                                float diemTTK = row["Điểm TB thường kì"] != DBNull.Value ? Convert.ToSingle(row["Điểm TB thường kì"]) : -1;
                                string danhGia = "";
                                if (diemTTK >= 0)
                                {
                                    if (diemTTK >= 5)
                                        danhGia = "Được dự thi ✅";
                                    else
                                        danhGia = "Không được dự thi❌";
                                }
                                float diemTBM = row["Điểm tổng kết môn"] != DBNull.Value ? Convert.ToSingle(row["Điểm tổng kết môn"]) : -1;
                                string xepLoai = "";
                                if (diemTBM >= 0)
                                {
                                    if (diemTBM >= 9) xepLoai = "Xuất sắc";
                                    else if (diemTBM >= 8 & diemTBM < 9) xepLoai = "Tốt";
                                    else if (diemTBM >= 7 & diemTBM < 8) xepLoai = "Khá";
                                    else if (diemTTK >= 5 & diemTBM < 7) xepLoai = "Trung bình";
                                    else xepLoai = "Yếu";
                                }
                                dtCustom.Rows.Add(
                                    stt++,
                                    row["Mã sinh viên"],
                                    row["Họ và tên"],
                                    row["Giới tính"],
                                    row["Ngày sinh"],
                                    TryParseOrDbNull(row["Điểm hs1-1"]),
                                    TryParseOrDbNull(row["Điểm hs1-2"]),
                                    TryParseOrDbNull(row["Điểm hs1-3"]),
                                    TryParseOrDbNull(row["Điểm hs1-4"]),
                                    TryParseOrDbNull(row["Điểm hs2-1"]),
                                    TryParseOrDbNull(row["Điểm hs2-2"]),
                                    TryParseOrDbNull(row["Điểm hs2-3"]),
                                    TryParseOrDbNull(row["Điểm hs2-4"]),
                                    TryParseOrDbNull(row["Điểm TB thường kì"]),
                                    TryParseOrDbNull(row["Điểm thi"]),
                                    TryParseOrDbNull(row["Điểm tổng kết môn"]),
                                    danhGia,
                                    xepLoai,
                                    ""
                                );
                            }
                            gridControlNhapDiem.DataSource = dtCustom;
                            //gridControlNhapDiem.MainView.PopulateColumns();
                            bandedGridView2.Columns["STT"].OptionsColumn.AllowEdit = false;
                            bandedGridView2.Columns["MSV"].OptionsColumn.AllowEdit = false;
                            bandedGridView2.Columns["HVT"].OptionsColumn.AllowEdit = false;
                            bandedGridView2.Columns["GT"].OptionsColumn.AllowEdit = false;
                            bandedGridView2.Columns["NS"].OptionsColumn.AllowEdit = false;
                            bandedGridView2.Columns["TBTK"].OptionsColumn.AllowEdit = false;
                            bandedGridView2.Columns["DT"].OptionsColumn.AllowEdit = false;
                            bandedGridView2.Columns["TBM"].OptionsColumn.AllowEdit = false;
                            bandedGridView2.Columns["DG"].OptionsColumn.AllowEdit = false;
                            bandedGridView2.Columns["XL"].OptionsColumn.AllowEdit = false;
                            dt.AcceptChanges();
                            dtCustom.AcceptChanges();
                        }
                    }
                }
                catch (Exception ex)
                {
                    MessageBox.Show("Lỗi khi tải danh sách sinh viên: " + ex.Message);
                }
            }

            khoaDiem(lopDaChon);
        }
        object TryParseOrDbNull(object value)
        {
            return float.TryParse(value?.ToString(), out float result) ? (object)result : DBNull.Value;
        }
        //Hàm xử lý thao tác khóa chỉnh sửa điểm
        private void khoaDiem(String mhp)
        {
            using (SqlConnection conn = new SqlConnection(phienLV.ConnectionString))
            {
                conn.Open();
                //List<String> dsDiemKhoa = new List<string>();
                //string querry = "Select * form QTDiem where [Mã học phần]  = @MHP";
                SqlCommand cmd = new SqlCommand("Select * from QTDiem where [Mã học phần]  = @MHP", conn);
                cmd.Parameters.AddWithValue("@MHP", mhp);
                SqlDataReader reader = cmd.ExecuteReader();
                danhSachCotBiKhoa.Clear();
                if (reader.Read())
                {
                    bandedGridView2.CellValueChanged -= gridView9_CellValueChanged;
                    checkedComboBoxEdit3.Properties.Items.Clear();
                    for (int i = 0; i < reader.FieldCount; i++)
                    {
                        string columnName = reader.GetName(i);
                        if (columnName.StartsWith("Dhs"))
                        {
                            object val = reader[columnName];
                            bool isLocked = val != DBNull.Value && Convert.ToBoolean(val);
                            checkedComboBoxEdit3.Properties.Items.Add(columnName, isLocked);
                            if (!isLocked)
                            {
                                bandedGridView2.Columns[columnName].AppearanceHeader.BackColor = Color.LightGray;
                                bandedGridView2.Columns[columnName].AppearanceHeader.ForeColor = Color.DarkSlateGray;
                            }
                            if (isLocked)
                            {
                                //MessageBox.Show(columnName);
                                danhSachCotBiKhoa.Add(columnName);
                                bandedGridView2.Columns[columnName].OptionsColumn.AllowEdit = false;
                                bandedGridView2.Columns[columnName].AppearanceHeader.BackColor = Color.DarkCyan;
                                bandedGridView2.Columns[columnName].AppearanceHeader.ForeColor = Color.Transparent;
                            }
                        }
                    }
                    bandedGridView2.CellValueChanged += gridView9_CellValueChanged;
                }
            }
        }
        //Ngược với  hàm trên
        private void moKhoaDiem()
        {
            bandedGridView2.Columns["Dhs11"].OptionsColumn.AllowEdit = true;
            bandedGridView2.Columns["Dhs12"].OptionsColumn.AllowEdit = true;
            bandedGridView2.Columns["Dhs13"].OptionsColumn.AllowEdit = true;
            bandedGridView2.Columns["Dhs14"].OptionsColumn.AllowEdit = true;
            bandedGridView2.Columns["Dhs21"].OptionsColumn.AllowEdit = true;
            bandedGridView2.Columns["Dhs22"].OptionsColumn.AllowEdit = true;
            bandedGridView2.Columns["Dhs23"].OptionsColumn.AllowEdit = true;
            bandedGridView2.Columns["Dhs24"].OptionsColumn.AllowEdit = true;
        }
        //Nút reset ở trang kết quả học tập
        private void simpleButton29_Click(object sender, EventArgs e)
        {
            cbbDiemHP_SelectedValueChanged(sender, e);
        }
        //Hàm xử lý (mở)khóa cột điểm
        private void btnLUL_Click(object sender, EventArgs e)
        {
            string mhp = cbbDiemHP.Text;
            using (SqlConnection conn = new SqlConnection(phienLV.ConnectionString))
            {
                conn.Open();
                for (int i = 0; i < checkedComboBoxEdit3.Properties.Items.Count; i++)
                {
                    var item = checkedComboBoxEdit3.Properties.Items[i];
                    string columnName = item.Value?.ToString();

                    if (!string.IsNullOrEmpty(columnName) && (columnName.StartsWith("Dhs")))
                    {
                        bool isChecked = item.CheckState == CheckState.Checked;
                        string sql = $"UPDATE QTDiem SET [{columnName}] = @value WHERE [Mã học phần] = @MHP";

                        using (SqlCommand cmd = new SqlCommand(sql, conn))
                        {
                            cmd.Parameters.AddWithValue("@value", isChecked ? 1 : 0);
                            cmd.Parameters.AddWithValue("@MHP", mhp);
                            cmd.ExecuteNonQuery();
                        }
                    }
                }
            }
            cbbDiemHP_SelectedValueChanged(sender, e);
        }
        //Hàm cập nhật điểm
        private void simpleButton30_Click(object sender, EventArgs e)
        {
            int soLuongCapNhat = 0;
            HashSet<string> danhSachCot = new HashSet<string>();
            HashSet<int> hangCapNhat = new HashSet<int>();

            for (int i = 0; i < bandedGridView2.RowCount; i++)
            {
                var row = bandedGridView2.GetDataRow(i);
                if (row == null) continue;

                foreach (GridColumn col in bandedGridView2.Columns)
                {
                    if (!col.OptionsColumn.AllowEdit || col.FieldName.StartsWith("GC"))
                        continue;

                    object giaTriHienTai = row[col.FieldName];

                    bool khacNhau = false;

                    if (row.HasVersion(DataRowVersion.Original))
                    {
                        object giaTriGoc = row[col.FieldName, DataRowVersion.Original];

                        if (giaTriGoc == DBNull.Value && giaTriHienTai == DBNull.Value)
                        {
                            khacNhau = false;
                        }
                        else if (giaTriGoc == DBNull.Value || giaTriHienTai == DBNull.Value)
                        {
                            khacNhau = true;
                        }
                        else
                        {
                            string goc = Convert.ToString(giaTriGoc)?.Trim();
                            string moi = Convert.ToString(giaTriHienTai)?.Trim();
                            khacNhau = goc != moi;
                        }
                    }
                    else
                    {
                        if (giaTriHienTai != DBNull.Value && !string.IsNullOrWhiteSpace(Convert.ToString(giaTriHienTai)))
                        {
                            khacNhau = true;
                        }
                    }

                    if (khacNhau)
                    {
                        hangCapNhat.Add(i);
                        danhSachCot.Add(col.FieldName);
                    }
                }
            }

            soLuongCapNhat = hangCapNhat.Count;

            MessageBox.Show($"Số dòng bị thay đổi: {soLuongCapNhat}\nSố cột bị thay đổi: {danhSachCot.Count}");

            if (soLuongCapNhat > 0)
            {
                var cf = MessageBox.Show($"Xác nhận lưu các cập nhật điểm hiện tại?\n {string.Join("; ", danhSachCot)}", "Xác nhận", MessageBoxButtons.YesNo, MessageBoxIcon.Warning);
                string mhp = cbbDiemHP.SelectedItem?.ToString()?.Trim();
                if (string.IsNullOrEmpty(mhp)) return;
                if (cf == DialogResult.Yes)
                {
                    using (SqlConnection conn = new SqlConnection(phienLV.ConnectionString))
                    {
                        conn.Open();

                        for (int i = 0; i < bandedGridView2.RowCount; i++)
                        {
                            string maSV = bandedGridView2.GetRowCellValue(i, "MSV")?.ToString();
                            if (string.IsNullOrEmpty(maSV)) continue;

                            string sql = @"UPDATE diemHocPhan SET [Điểm hs1-1] = @Dhs11, [Điểm hs1-2] = @Dhs12, [Điểm hs1-3] = @Dhs13,
                                [Điểm hs1-4] = @Dhs14, [Điểm hs2-1] = @Dhs21, [Điểm hs2-2] = @Dhs22, [Điểm hs2-3] = @Dhs23,
                                [Điểm hs2-4] = @Dhs24, [Điểm thi] = @DT WHERE [Mã sinh viên] = @MSV AND [Mã học phần] = @MHP";

                            using (SqlCommand cmd = new SqlCommand(sql, conn))
                            {
                                cmd.Parameters.AddWithValue("@MSV", maSV);
                                cmd.Parameters.AddWithValue("@MHP", mhp);
                                cmd.Parameters.Add("@Dhs11", SqlDbType.Float).Value = GetNullableFloat(i, "Dhs11") ?? (object)DBNull.Value;
                                cmd.Parameters.Add("@Dhs12", SqlDbType.Float).Value = GetNullableFloat(i, "Dhs12") ?? (object)DBNull.Value;
                                cmd.Parameters.Add("@Dhs13", SqlDbType.Float).Value = GetNullableFloat(i, "Dhs13") ?? (object)DBNull.Value;
                                cmd.Parameters.Add("@Dhs14", SqlDbType.Float).Value = GetNullableFloat(i, "Dhs14") ?? (object)DBNull.Value;
                                cmd.Parameters.Add("@Dhs21", SqlDbType.Float).Value = GetNullableFloat(i, "Dhs21") ?? (object)DBNull.Value;
                                cmd.Parameters.Add("@Dhs22", SqlDbType.Float).Value = GetNullableFloat(i, "Dhs22") ?? (object)DBNull.Value;
                                cmd.Parameters.Add("@Dhs23", SqlDbType.Float).Value = GetNullableFloat(i, "Dhs23") ?? (object)DBNull.Value;
                                cmd.Parameters.Add("@Dhs24", SqlDbType.Float).Value = GetNullableFloat(i, "Dhs24") ?? (object)DBNull.Value;
                                cmd.Parameters.Add("@DT", SqlDbType.Float).Value = GetNullableFloat(i, "DT") ?? (object)DBNull.Value;
                                cmd.ExecuteNonQuery();
                            }
                        }

                        MessageBox.Show("Đã lưu điểm thành công!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    }
                    CapNhatDiemTuDong();
                    cbbDiemHP_SelectedValueChanged(sender, e);
                }
                else return;
            }
            else
            {
                MessageBox.Show("Không có thay đổi nào được phát hiện.",
                    "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
        }
        private double? GetNullableFloat(int rowIndex, string fieldName)
        {
            var value = bandedGridView2.GetRowCellValue(rowIndex, fieldName);
            if (value == null || value == DBNull.Value) return null;
            if (double.TryParse(value.ToString(), out double result))
                return result;

            return null;
        }
        //Ràng buộc nhập điểm
        private void bandedGridView2_ValidatingEditor(object sender, DevExpress.XtraEditors.Controls.BaseContainerValidateEditorEventArgs e)
        {
            var view = sender as BandedGridView;
            var col = view.FocusedColumn;

            if (col != null && (col.FieldName.Contains("Dhs") || col.FieldName.Contains("DT")))
            {
                string input = e.Value?.ToString();

                if (string.IsNullOrWhiteSpace(input))
                {
                    return;
                }

                if (float.TryParse(input, out float diem))
                {
                    if (diem < 0 || diem > 10)
                    {
                        e.Valid = false;
                        e.ErrorText = "Giá trị điểm phải từ 0 đến 10 chứ cha!";
                    }
                }
                else
                {
                    e.Valid = false;
                    e.ErrorText = "Nhập một số hợp lệ đi mẹ!";
                }
            }
        }
        //Hàm cập nhật điểm
        public void CapNhatDiemTuDong()
        {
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
                }
            }
        }
        //Thê, SV mới
        private void simpleButton32_Click(object sender, EventArgs e)
        {
            themMoiSV themMoiSV = new themMoiSV();
            themMoiSV.Show();
        }

        private void simpleButton7_Click(object sender, EventArgs e)
        {
            //ChínhuaHoSo
            if (lblCTMSV.Text.StartsWith("Mã sinh viên: "))
            {
                string maSV = lblCTMSV.Text.Substring("Mã sinh viên:".Length).Trim();
                editHSo hse1 = new editHSo();
                hse1.MaSinhVien = maSV;
                hse1.Show();
            }
        }

        //chihr sửa thông tin sv
        private void simpleButton8_Click(object sender, EventArgs e)
        {
            //updateTTSV
            if (lblCTMSV.Text.StartsWith("Mã sinh viên: "))
            {
                string maSV = lblCTMSV.Text.Substring("Mã sinh viên:".Length).Trim();
                gvEditSv hse1 = new gvEditSv();
                hse1.MaSinhVien = maSV;
                hse1.Show();
            }
        }

        private void simpleButton10_Click(object sender, EventArgs e)
        {
            //xoaSV,xoaHS
            if (lblCTMSV.Text.StartsWith("Mã sinh viên: "))
            {
                string maSV = lblCTMSV.Text.Substring("Mã sinh viên:".Length).Trim();
                //MessageBox.Show("_" + maSV + "_");
                xoaSoSinhVien xssv1 = new xoaSoSinhVien();
                xssv1.MaSinhVien = maSV;
                xssv1.Show();
            }
        }

        private void simpleButton20_Click(object sender, EventArgs e)
        {
            ////Nhap điểm ừ file
            using (var importForm = new importDiem())
            {
                importForm.DataImported += (importedData) =>
                {
                    UpdateGridWithImportedData(importedData);
                };

                importForm.ShowDialog();
            }
        }

        private void UpdateGridWithImportedData(Dictionary<string, Dictionary<string, object>> importedData)
        {
            if (gridControlNhapDiem.DataSource is not DataTable mainTable)
            {
                MessageBox.Show("Grid chính chưa có dữ liệu!");
                return;
            }

            int updatedCount = 0;
            int skippedCount = 0;
            StringBuilder lockedColumnsMessage = new StringBuilder();
            bool hasChanges = false;

            gridControlNhapDiem.BeginUpdate();
            try
            {
                foreach (DataRow mainRow in mainTable.Rows)
                {
                    string msv = mainRow["MSV"]?.ToString()?.Trim();
                    if (string.IsNullOrEmpty(msv) || !importedData.ContainsKey(msv)) continue;

                    var excelData = importedData[msv];
                    bool rowChanged = false;

                    foreach (var col in excelData.Keys)
                    {
                        if (!mainTable.Columns.Contains(col)) continue;

                        if (IsColumnLocked(col))
                        {
                            if (!lockedColumnsMessage.ToString().Contains(col))
                            {
                                lockedColumnsMessage.AppendLine($"- {col}");
                                skippedCount++;
                            }
                            continue;
                        }

                        object newValue = excelData[col];
                        object oldValue = mainRow[col];

                        if (newValue == null || newValue == DBNull.Value) continue;

                        if (mainTable.Columns[col].DataType == typeof(float))
                        {
                            if (float.TryParse(newValue.ToString(), out float floatValue))
                            {
                                float oldFloat = oldValue != DBNull.Value ? Convert.ToSingle(oldValue) : float.NaN;
                                if (oldValue == DBNull.Value || Math.Abs(oldFloat - floatValue) > 0.0001f)
                                {
                                    mainRow[col] = floatValue;
                                    rowChanged = true;
                                }
                            }
                        }
                        else
                        {
                            if ((oldValue == null && newValue != null) ||
                                (oldValue != null && !oldValue.Equals(newValue)))
                            {
                                mainRow[col] = newValue;
                                rowChanged = true;
                            }
                        }
                    }

                    if (rowChanged)
                    {
                        hasChanges = true;
                        updatedCount++;
                    }
                }

                if (hasChanges)
                {
                    gridControlNhapDiem.RefreshDataSource();
                    bandedGridView2.RefreshData();
                }

                if (lockedColumnsMessage.Length > 0)
                {
                    MessageBox.Show($"Các cột sau đang bị khóa bởi Phòng Khảo Thí và không thể cập nhật:\n{lockedColumnsMessage.ToString()}",
                                  "Thông báo",
                                  MessageBoxButtons.OK,
                                  MessageBoxIcon.Information);
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Lỗi khi cập nhật dữ liệu: {ex.Message}");
            }
            finally
            {
                gridControlNhapDiem.EndUpdate();
            }

            string resultMessage = $"Đã cập nhật {updatedCount} bản ghi.";
            if (skippedCount > 0)
            {
                resultMessage += $"\nĐã bỏ qua {skippedCount} cột bị khóa.";
            }
            MessageBox.Show(resultMessage);
        }

        private bool IsColumnLocked(string columnName)
        {
            var column = bandedGridView2.Columns[columnName];
            return column != null && !column.OptionsColumn.AllowEdit;
        }

        

        //private void UpdateRowIfExists(DataRow mainRow, Dictionary<string, object> excelData, string colName)
        //{
        //    if (excelData.ContainsKey(colName))
        //    {
        //        mainRow[colName] = excelData[colName];
        //    }
        //}
    }
}
