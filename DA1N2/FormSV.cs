using DevExpress.CodeParser;
using DevExpress.XtraBars.Navigation;
using DevExpress.XtraCharts;
using DevExpress.XtraCharts.Designer.Native;
using DevExpress.XtraCharts.Native;
using DevExpress.XtraEditors;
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
    public partial class FormSV : DevExpress.XtraEditors.XtraForm
    {
        public FormSV()
        {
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
        private bool _isFirstShown = true;
        private void FormSV_Shown(object sender, EventArgs e)
        {
            if (_isFirstShown)
            {
                _isFirstShown = false;
                MessageBox.Show("Sinh viên đăng nhập thành công!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
            VeBieuDoDiem();
        }
        private void FormSV_Load(object sender, EventArgs e)
        {
            acElementTrangChu.Tag = pageTrangChu;
            acElementThongTinSV.Tag = pageTrangChu;
            acElementUpdateTT.Tag = pageUpdateThongTin;
            acElementKQHT.Tag = pageKQHT;
            acElementDiemDanh.Tag = pageTTDiemDanh;
            acElementLichHoc.Tag = pageLichHoc;
            acElementThongBaoNhacNho.Tag = pageThongBao;
            acElementUpDateDRL.Tag = pageMinhChungDRL;
            acElementOnTap.Tag = pageOnTapDanhGia;
            acElementCTKhung.Tag = pageChuongTrinhKhung;
            acElementDangKyHocPhan.Tag = pageDangKyHocPhan;
            acElementDKThiLai.Tag = pageDangKyThiLai;
            acElementTraCuuCongNo.Tag = pageTraCuuHocPhi;
            acElementPhieuThuTongHop.Tag = pagePhieuThuTongHop;
            acElementThiDuaKhenThuong.Tag = pageKhenThuong;
            //acElementGopY.Tag = navigationFram2;
            acElementThuTuc.Tag = pageThuTucHC;
            acElementBieuMau.Tag = pageBieuMau;
            acElementHopThu.Tag = pageHopThu;
            acElementCLB.Tag = pageCLB;
            //acElementCTCT.Tag = page;
            //acElementNCKH.Tag = page;
            //acElementDuAnKhac.Tag = pageTrangChu;

            int tongTinChi = 130;
            int tinChiHoanThanh = 120;
            int tinChiChuaHoanThanh = tongTinChi - tinChiHoanThanh;

            Series series = new Series("Tiến trình giảng dạy", ViewType.Doughnut);
            series.Points.Add(new SeriesPoint("Đã hoàn thành", tinChiHoanThanh));
            series.Points.Add(new SeriesPoint("Chưa hoàn thành", tinChiChuaHoanThanh));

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
                    string queryLoadDSCV = "SELECT [Tên môn], [Số tín chỉ] FROM lopHocPhan " +
               "WHERE [Mã học phần] IN (SELECT [Mã học phần] FROM diemHocPhan WHERE [Mã sinh viên] = @msv);";
                    using (SqlCommand cmd = new SqlCommand(queryLoadDSCV, conn))
                    {
                        cmd.Parameters.AddWithValue("@msv", phienLV.CodeUser);
                        using (SqlDataAdapter adapter = new SqlDataAdapter(cmd))
                        {
                            DataTable dt = new DataTable();
                            adapter.Fill(dt);
                            DataTable dtCustom = new DataTable();
                            dtCustom.Columns.Add("monHocHP", typeof(string));
                            dtCustom.Columns.Add("STC", typeof(string));
                            foreach (DataRow row in dt.Rows)
                            {
                                dtCustom.Rows.Add(
                                    row["Tên môn"],
                                    row["Số tín chỉ"]
                                );
                            }
                            gridControl1.DataSource = dtCustom;
                            gridView1.OptionsBehavior.Editable = false;
                            gridView1.OptionsView.ShowIndicator = false;
                            gridView1.OptionsSelection.EnableAppearanceFocusedCell = false;
                            gridView1.OptionsSelection.EnableAppearanceFocusedRow = false;
                            gridView1.OptionsSelection.MultiSelect = false;
                        }
                    }
                }
                catch (Exception ex)
                {
                    MessageBox.Show("Lỗi khi tải danh sách môn học: " + ex.Message);
                }


                {
                    try
                    {
                        string queryThongTinSV = "SELECT * FROM sinhVien WHERE [Mã sinh viên] = @msv";
                        using (SqlCommand cmd2 = new SqlCommand(queryThongTinSV, conn))
                        {
                            cmd2.Parameters.AddWithValue("@msv", phienLV.CodeUser);
                            using (SqlDataReader reader = cmd2.ExecuteReader())
                            {
                                if (reader.Read())
                                {
                                    labHT.Text = "Họ tên: " + reader["Họ và tên"]?.ToString();
                                    labGT.Text = "Giới tính: " + reader["Giới tính"]?.ToString();
                                    labQQ.Text = "Quê quán: " + reader["Quê quán"]?.ToString();
                                    labNS.Text = "Ngày sinh: " + reader["Ngày sinh"]?.ToString();
                                    labLOP.Text = "Tên lớp: " + reader["Tên lớp"]?.ToString();
                                    labMN.Text = "Mã ngành: " + reader["Mã ngành"]?.ToString();

                                }
                                else
                                {
                                    MessageBox.Show("Không tìm thấy thông tin sinh viên với mã: " + phienLV.CodeUser);
                                }
                            }
                        }

                    }
                    catch (Exception ex)
                    {
                        MessageBox.Show("Lỗi khi tải thông tin sinh viên: " + ex.Message);
                    }
                }

            }
        }
        private void VeBieuDoDiem()
        {
            XYDiagram diagram = chartControl2.Diagram as XYDiagram;
            if (diagram == null)
            {
                MessageBox.Show("Không thể lấy XYDiagram.");
                return;
            }

            // ✅ KHÔNG gán mới Title – chỉ gán thuộc tính của nó
            diagram.AxisX.Title.Text = "Học phần";
            diagram.AxisX.Title.Visibility = DevExpress.Utils.DefaultBoolean.True;

            diagram.AxisY.Title.Text = "Điểm";
            diagram.AxisY.Title.Visibility = DevExpress.Utils.DefaultBoolean.True;

            // Xóa series cũ nếu có
            chartControl2.Series.Clear();

            // Dữ liệu mẫu
            string[] hocPhan = { "HP1", "HP2", "HP3", "HP4", "HP5", "HP6", "HP7", "HP8", "HP9", "HP10" };
            double[] diemBan = { 7.9, 6.8, 8.9, 9.9, 8.8, 9.2, 6.9, 7.0, 7.7, 9.0 };
            double[] diemTB = { 7.1, 7.0, 7.7, 8.2, 7.5, 7.8, 7.1, 6.7, 7.5, 7.4 };

            // Tạo series cột
            Series seriesCot = new Series("Điểm\ncủa bạn", ViewType.Bar);
            for (int i = 0; i < hocPhan.Length; i++)
                seriesCot.Points.Add(new SeriesPoint(hocPhan[i], diemBan[i]));

            // Tạo series đường
            Series seriesDuong = new Series("Điểm TB\nlớp học phần", ViewType.Line);
            for (int i = 0; i < hocPhan.Length; i++)
                seriesDuong.Points.Add(new SeriesPoint(hocPhan[i], diemTB[i]));

            // Thêm series vào chart
            chartControl2.Series.AddRange(new Series[] { seriesCot, seriesDuong });
        }

        private void dieuHuongTrangClick(object sender, DevExpress.XtraBars.Navigation.SelectedElementChangedEventArgs e)
        {
            if (e.Element?.Tag is NavigationPage targetPage)
            {
                navigationFram2.SelectedPage = targetPage;
                accordionControl1.OptionsMinimizing.State = DevExpress.XtraBars.Navigation.AccordionControlState.Minimized;
                //if (targetPage == pageDSLopCoVan)
                //{
                //    if (!phienLV.DanhSachLopDanhNghia.Any())
                //    {
                //        MessageBox.Show("Bạn không có thông tin lớp cố vấn!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);
                //    }
                //    else
                //    {

                //    }
                //}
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
    }
}