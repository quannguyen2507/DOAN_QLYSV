using DevExpress.CodeParser;
using DevExpress.DataAccess.Sql;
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
        private string maNganhSV;
        private int kh;
        private string lopDN;
        public FormSV()
        {
            InitializeComponent();
            accordionControl1.CustomDrawElement += AccordionControl1_CustomDrawElement;
            cboHocKy.SelectedIndexChanged += cboHocKy_SelectedIndexChanged;
            cboHocKy.Items.AddRange(new object[] { "Tất cả", "1", "2", "3", "4", "5" });
            cboHocKy.SelectedIndex = 0;
            cboHocKy.SelectedIndexChanged += (s, e) => Ketquahoctap();
            LoadDanhSachHocKy();
            LoadHoSoSinhVien();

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
            //VeBieuDoDiem();


            using (SqlConnection conn = new SqlConnection(phienLV.ConnectionString))
            {
                try
                {
                    conn.Open();
                    string queryLoadDSCV = "SELECT [Tên ngành], [Mã ngành] FROM dbo.chuyenNganh WHERE [Mã ngành] = (SELECT [Mã ngành] FROM dbo.sinhVien WHERE [Mã sinh viên] = @MSV)";
                    using (SqlCommand cmd = new SqlCommand(queryLoadDSCV, conn))
                    {
                        cmd.Parameters.AddWithValue("@MSV", phienLV.CodeUser);

                        using (SqlDataReader reader = cmd.ExecuteReader())
                        {
                            if (reader.Read())
                            {
                                labelControl81.Text += reader["Tên ngành"].ToString();
                                labelControl84.Text += reader["Mã ngành"].ToString();
                                maNganhSV = reader["Mã ngành"].ToString();
                            }
                            else
                            {
                            }
                        }
                    }
                    string queryK = "select [Khóa] from dbo.lopDanhNghia ldn  join dbo.sinhVien sv on ldn.[Tên lớp]=sv.[Tên lớp] where sv.[Mã sinh viên]=@MSV";
                    using (SqlCommand cmd = new SqlCommand(queryK, conn))
                    {
                        cmd.Parameters.AddWithValue("@MSV", phienLV.CodeUser);

                        using (SqlDataReader reader = cmd.ExecuteReader())
                        {
                            if (reader.Read())
                            {
                                int khoa = int.Parse(reader["Khóa"].ToString());
                                switch (khoa)
                                {
                                    case 15:
                                        if (DateTime.Now.Month >= 9 & DateTime.Now.Month <= 12) kh = 7;
                                        if (DateTime.Now.Month >= 1 & DateTime.Now.Month <= 8) kh = 8;
                                        break;
                                    case 16:
                                        if (DateTime.Now.Month >= 9 & DateTime.Now.Month <= 12) kh = 3;
                                        if (DateTime.Now.Month >= 1 & DateTime.Now.Month <= 8) kh = 4;
                                        break;
                                    case 17:
                                        if (DateTime.Now.Month >= 9 & DateTime.Now.Month <= 12) kh = 3;
                                        if (DateTime.Now.Month >= 1 & DateTime.Now.Month <= 8) kh = 4;
                                        break;
                                    case 18:
                                        if (DateTime.Now.Month >= 9 & DateTime.Now.Month <= 12) kh = 1;
                                        if (DateTime.Now.Month >= 1 & DateTime.Now.Month <= 8) kh = 2;
                                        break;
                                    default:
                                        break;
                                }
                                //MessageBox.Show(kh.ToString());
                                labelControl82.Text = (kh.ToString());
                            }
                            else
                            {
                                labelControl81.Text += "Không tìm thấy ngành.";
                            }
                        }
                    }
                }
                catch (Exception ex)
                {
                    MessageBox.Show("Lỗi: " + ex.Message);
                }
            }
            loadHPCDK();
            VeBieuDoTC();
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
                        string queryThongTinSV = @"SELECT sv.[Họ và tên],sv.[Giới tính],sv.[Ngày sinh], sv.[Quê quán],sv.[Trạng thái], ldn.[Tên lớp], ldn.[Khóa], cn.[Tên ngành], cn.[Thuộc khoa],cn.[Mã ngành] FROM  sinhVien sv
                            JOIN lopDanhNghia ldn ON sv.[Tên lớp] = ldn.[Tên lớp]
                            JOIN chuyenNganh cn ON ldn.[Mã chuyên ngành] = cn.[Mã ngành] where[Mã sinh viên] = @msv";
                        using (SqlCommand cmd2 = new SqlCommand(queryThongTinSV, conn))
                        {
                            cmd2.Parameters.AddWithValue("@msv", phienLV.CodeUser);
                            using (SqlDataReader reader = cmd2.ExecuteReader())
                            {
                                if (reader.Read())
                                {
                                    labMSV.Text = "Mã sinh viên(ID): " + phienLV.CodeUser;
                                    labHT.Text = "Họ tên: " + reader["Họ và tên"]?.ToString();
                                    labGT.Text = "Giới tính: " + reader["Giới tính"]?.ToString();
                                    labQQ.Text = "Quê quán: " + reader["Quê quán"]?.ToString();
                                    labNS.Text = "Ngày sinh: " + reader["Ngày sinh"]?.ToString();
                                    labLOP.Text = "Tên lớp: " + reader["Tên lớp"]?.ToString();
                                    LABk.Text = "Khóa: " + reader["Khóa"]?.ToString();
                                    lopDN = reader["Tên lớp"]?.ToString().Trim();
                                    labMN.Text = "Mã ngành: " + reader["Mã ngành"]?.ToString();
                                    lbmsv.Text = "Mã sinh viên(ID): " + phienLV.CodeUser;
                                    lbht.Text = "Họ tên: " + reader["Họ và tên"]?.ToString();
                                    lbgt.Text = "Giới tính: " + reader["Giới tính"]?.ToString();
                                    lbqq.Text = "Quê quán: " + reader["Quê quán"]?.ToString();
                                    lbns.Text = "Ngày sinh: " + reader["Ngày sinh"]?.ToString();
                                    lblop.Text = "Tên lớp: " + reader["Tên lớp"]?.ToString();
                                    lbtt.Text = "Trạng thái:" + reader["Trạng thái"]?.ToString();
                                    lbkhoa.Text = "Khoa: " + reader["Thuộc khoa"]?.ToString();
                                    lbnganh.Text = "Chuyên ngành: " + reader["Tên ngành"]?.ToString();
                                    lbk.Text = "Khóa: " + reader["Khóa"]?.ToString();
                                    int k = 0;
                                    int.TryParse(reader["Khóa"]?.ToString(), out k);


                                    switch (k)
                                    {
                                        case 15:
                                            lbnk.Text = "Niên khóa: 2021-2025";

                                            break;
                                        case 16:
                                            lbnk.Text = "Niên khóa: 2022-2026";

                                            break;
                                        case 17:
                                            lbnk.Text = "Niên khóa: 2023-2027";
                                            break;
                                        case 18:
                                            lbnk.Text = "Niên khóa: 2024-2028";
                                            break;
                                    }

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
        private void VeBieuDoTheoKy(string hocKy)
        {
            string maSinhVien = phienLV.CodeUser;

            using (SqlConnection conn = new SqlConnection(phienLV.ConnectionString))
            {
                string query;

                if (hocKy.Equals("Tất cả"))
                {
                    query = @"SELECT 
                                    lhp.[Tên môn], 
                                    dhp.[Điểm tổng kết môn],
                                    (
                                        SELECT ROUND(AVG(d2.[Điểm tổng kết môn]), 2)
                                        FROM diemHocPhan d2
                                        JOIN sinhVien sv2 ON d2.[Mã sinh viên] = sv2.[Mã sinh viên]
                                        WHERE d2.[Mã học phần] = dhp.[Mã học phần]
                                          AND sv2.[Tên lớp] = sv1.[Tên lớp]
                                          AND d2.[Điểm tổng kết môn] IS NOT NULL
                                    ) AS DiemTrungBinhLop
                                    FROM diemHocPhan dhp
                                    JOIN sinhVien sv1 ON dhp.[Mã sinh viên] = sv1.[Mã sinh viên]
                                    JOIN lopHocPhan lhp ON dhp.[Mã học phần] = lhp.[Mã học phần]
                                    WHERE dhp.[Mã sinh viên] = @MaSV
                                      AND dhp.[Điểm tổng kết môn] IS NOT NULL
                                    ORDER BY lhp.[Tên môn];
                                ";
                }
                else
                {
                    int hk = int.Parse(hocKy.Replace("Kỳ ", ""));
                    query = @"SELECT 
                                    lhp.[Tên môn], 
                                    dhp.[Điểm tổng kết môn],
                                    (
                                        SELECT ROUND(AVG(d2.[Điểm tổng kết môn]), 2)
                                        FROM diemHocPhan d2
                                        JOIN sinhVien sv2 ON d2.[Mã sinh viên] = sv2.[Mã sinh viên]
                                        WHERE d2.[Mã học phần] = dhp.[Mã học phần]
                                          AND sv2.[Tên lớp] = sv1.[Tên lớp]
                                          AND d2.[Điểm tổng kết môn] IS NOT NULL
                                    ) AS DiemTrungBinhLop
                                FROM diemHocPhan dhp
                                JOIN sinhVien sv1 ON dhp.[Mã sinh viên] = sv1.[Mã sinh viên]
                                JOIN lopHocPhan lhp ON dhp.[Mã học phần] = lhp.[Mã học phần]
                                WHERE dhp.[Mã sinh viên] = @MaSV 
                                  AND lhp.[Học kì] = @HocKy
                                  AND dhp.[Điểm tổng kết môn] IS NOT NULL
                                ORDER BY lhp.[Tên môn];";
                }

                SqlCommand cmd = new SqlCommand(query, conn);
                cmd.Parameters.AddWithValue("@MaSV", maSinhVien);
                if (!hocKy.Equals("Tất cả"))
                    cmd.Parameters.AddWithValue("@HocKy", int.Parse(hocKy.Replace("Kỳ ", "")));

                conn.Open();
                SqlDataReader reader = cmd.ExecuteReader();

                chartControl3.Series.Clear();

                Series seriesDiemSV = new Series("Điểm của bạn", ViewType.Bar);
                Series seriesTB = new Series("Điểm trung bình lớp", ViewType.Line);

                while (reader.Read())
                {
                    string tenMon = reader["Tên môn"].ToString();
                    double diemSV = Convert.ToDouble(reader["Điểm tổng kết môn"]);
                    double diemTB = Convert.ToDouble(reader["DiemTrungBinhLop"]);

                    seriesDiemSV.Points.Add(new SeriesPoint(tenMon, diemSV));
                    seriesTB.Points.Add(new SeriesPoint(tenMon, diemTB));
                }

                reader.Close();

                chartControl3.Series.Add(seriesDiemSV);
                chartControl3.Series.Add(seriesTB);

                XYDiagram diagram = chartControl3.Diagram as XYDiagram;
                if (diagram != null)
                {
                    diagram.AxisX.Label.Visible = false;
                    diagram.AxisX.Title.Text = "Học phần";
                    diagram.AxisX.Title.Visibility = DevExpress.Utils.DefaultBoolean.True;

                    diagram.AxisY.Title.Text = "Điểm";
                    diagram.AxisY.Title.Visibility = DevExpress.Utils.DefaultBoolean.True;
                    diagram.AxisY.WholeRange.SetMinMaxValues(0, 10);
                }

                seriesDiemSV.LabelsVisibility = DevExpress.Utils.DefaultBoolean.True;
                seriesDiemSV.ToolTipPointPattern = "Môn: {A}\nĐiểm: {V:F2}";
                ((BarSeriesView)seriesDiemSV.View).Color = Color.RoyalBlue;

                seriesTB.LabelsVisibility = DevExpress.Utils.DefaultBoolean.True;
                seriesTB.ToolTipPointPattern = "TB lớp: {V:F2}";
                LineSeriesView lineView = (LineSeriesView)seriesTB.View;
                lineView.Color = Color.OrangeRed;
                lineView.LineStyle.Thickness = 2;
                lineView.MarkerVisibility = DevExpress.Utils.DefaultBoolean.True;
                lineView.LineMarkerOptions.Kind = MarkerKind.Circle;
                lineView.LineMarkerOptions.Size = 10;
            }
        }
        private void VeBieuDoTC()
        {
            string maSinhVien = phienLV.CodeUser;

            using (SqlConnection conn = new SqlConnection(phienLV.ConnectionString))
            {
                string query = @"
                                    SELECT 
                                        lhp.[Tên môn], 
                                        dhp.[Điểm tổng kết môn],
                                        (
                                            SELECT ROUND(AVG(d2.[Điểm tổng kết môn]), 2)
                                            FROM diemHocPhan d2
                                            JOIN sinhVien sv2 ON d2.[Mã sinh viên] = sv2.[Mã sinh viên]
                                            WHERE d2.[Mã học phần] = dhp.[Mã học phần]
                                              AND sv2.[Tên lớp] = sv1.[Tên lớp]
                                              AND d2.[Điểm tổng kết môn] IS NOT NULL
                                        ) AS DiemTrungBinhLop
                                            FROM diemHocPhan dhp
                                            JOIN sinhVien sv1 ON dhp.[Mã sinh viên] = sv1.[Mã sinh viên]
                                            JOIN lopHocPhan lhp ON dhp.[Mã học phần] = lhp.[Mã học phần]
                                            WHERE dhp.[Mã sinh viên] = @MaSV 
                                              AND lhp.[Học kì] = @HocKy
                                              AND dhp.[Điểm tổng kết môn] IS NOT NULL
                                            ORDER BY lhp.[Tên môn]";

                SqlCommand cmd = new SqlCommand(query, conn);
                cmd.Parameters.AddWithValue("@MaSV", maSinhVien);
                cmd.Parameters.AddWithValue("@HocKy", kh); // Giả định biến kh là học kỳ đang xét

                conn.Open();
                SqlDataReader reader = cmd.ExecuteReader();

                chartControl2.Series.Clear();

                Series seriesDiemSV = new Series("Điểm của bạn", ViewType.Bar);
                Series seriesTB = new Series("Điểm trung bình lớp", ViewType.Line);

                while (reader.Read())
                {
                    string tenMon = reader["Tên môn"].ToString();

                    double diemSV = reader["Điểm tổng kết môn"] != DBNull.Value
                        ? Convert.ToDouble(reader["Điểm tổng kết môn"])
                        : 0;

                    double diemTB = reader["DiemTrungBinhLop"] != DBNull.Value
                        ? Convert.ToDouble(reader["DiemTrungBinhLop"])
                        : 0;

                    seriesDiemSV.Points.Add(new SeriesPoint(tenMon, diemSV));
                    seriesTB.Points.Add(new SeriesPoint(tenMon, diemTB));
                }

                reader.Close();

                chartControl2.Series.Add(seriesDiemSV);
                chartControl2.Series.Add(seriesTB);

                XYDiagram diagram = chartControl2.Diagram as XYDiagram;
                if (diagram != null)
                {
                    diagram.AxisX.Label.Visible = false;
                    diagram.AxisX.Title.Text = "Học phần";
                    diagram.AxisX.Title.Visibility = DevExpress.Utils.DefaultBoolean.True;

                    diagram.AxisY.Title.Text = "Điểm";
                    diagram.AxisY.Title.Visibility = DevExpress.Utils.DefaultBoolean.True;
                    diagram.AxisY.WholeRange.SetMinMaxValues(0, 10);
                }

                seriesDiemSV.LabelsVisibility = DevExpress.Utils.DefaultBoolean.True;
                seriesDiemSV.ToolTipPointPattern = "Môn: {A}\nĐiểm: {V:F2}";
                ((BarSeriesView)seriesDiemSV.View).Color = Color.RoyalBlue;

                seriesTB.LabelsVisibility = DevExpress.Utils.DefaultBoolean.True;
                seriesTB.ToolTipPointPattern = "TB lớp: {V:F2}";
                LineSeriesView lineView = (LineSeriesView)seriesTB.View;
                lineView.Color = Color.OrangeRed;
                lineView.LineStyle.Thickness = 2;
                lineView.MarkerVisibility = DevExpress.Utils.DefaultBoolean.True;
                lineView.LineMarkerOptions.Kind = MarkerKind.Circle;
                lineView.LineMarkerOptions.Size = 10;
            }
        }


        private void dieuHuongTrangClick(object sender, DevExpress.XtraBars.Navigation.SelectedElementChangedEventArgs e)
        {
            if (e.Element?.Tag is NavigationPage targetPage)
            {
                navigationFram2.SelectedPage = targetPage;
                accordionControl1.OptionsMinimizing.State = DevExpress.XtraBars.Navigation.AccordionControlState.Minimized;
            }
        }
        private void simpleButton1_Click(object sender, EventArgs e)
        {
            //KQHT
            navigationFram2.SelectedPage = pageKQHT;
            accordionControl1.SelectedElement = acElementKQHT;
            accordionControl1.OptionsMinimizing.State = DevExpress.XtraBars.Navigation.AccordionControlState.Minimized;
        }

        private void simpleButton2_Click(object sender, EventArgs e)
        {
            //lịch 
            navigationFram2.SelectedPage = pageLichHoc;
            accordionControl1.SelectedElement = acElementLichHoc;
            accordionControl1.OptionsMinimizing.State = DevExpress.XtraBars.Navigation.AccordionControlState.Minimized;
        }

        private void simpleButton5_Click(object sender, EventArgs e)
        {
            //khen thuong
            navigationFram2.SelectedPage = pageKhenThuong;
            accordionControl1.SelectedElement = acElementThiDuaKhenThuong;
            accordionControl1.OptionsMinimizing.State = DevExpress.XtraBars.Navigation.AccordionControlState.Minimized;
        }

        private void simpleButton6_Click(object sender, EventArgs e)
        {
            //thongtin
            navigationFram2.SelectedPage = pageUpdateThongTin;
            accordionControl1.SelectedElement = acElementUpdateTT;
            accordionControl1.OptionsMinimizing.State = DevExpress.XtraBars.Navigation.AccordionControlState.Minimized;
        }

        //đăng ký học phần

        private void loadHPCDK()
        {
            using (SqlConnection conn = new SqlConnection(phienLV.ConnectionString))
            {
                try
                {
                    conn.Open();

                    //  Query 1: Môn chờ đăng ký
                    string query1 = @"
                                    SELECT lhp.[Mã học phần], lhp.[Tên môn], lhp.[Số tín chỉ]
                                    FROM dbo.lopHocPhan lhp
                                    WHERE lhp.[Mã ngành] = @MNG
                                      AND lhp.[Học kì] = @HK
                                      AND lhp.[Mã học phần] NOT IN (
                                          SELECT dhp.[Mã học phần]
                                          FROM diemHocPhan dhp
                                          WHERE dhp.[Mã sinh viên] = @MSV
                                      )";

                    using (SqlCommand cmd1 = new SqlCommand(query1, conn))
                    {
                        cmd1.Parameters.AddWithValue("@MSV", phienLV.CodeUser);

                        cmd1.Parameters.AddWithValue("@HK", kh);
                        cmd1.Parameters.AddWithValue("@MNG", maNganhSV);
                        using (SqlDataAdapter adapter = new SqlDataAdapter(cmd1))
                        {
                            DataTable dt = new DataTable();
                            adapter.Fill(dt);
                            DataTable dtCustom = new DataTable();
                            dtCustom.Columns.Add("STT", typeof(int));
                            dtCustom.Columns.Add("Mahp", typeof(string));
                            dtCustom.Columns.Add("Tenhp", typeof(string));
                            dtCustom.Columns.Add("tc", typeof(int));
                            dtCustom.Columns.Add("bb", typeof(bool));

                            int stt = 1;
                            foreach (DataRow row in dt.Rows)
                            {

                                dtCustom.Rows.Add(
                                    stt++,
                                    row["Mã học phần"],
                                    row["Tên môn"],
                                    row["Số tín chỉ"],
                                    true
                                );
                            }
                            gridControl9.DataSource = dtCustom;
                        }
                    }
                    //  Query 3: Môn đăng ký trong kì

                    string query3 = @"SELECT lhp.[Mã học phần], lhp.[Tên môn], lhp.[Số tín chỉ], gv.[Tên giảng viên]
                                        FROM lopHocPhan lhp JOIN diemHocPhan dhp ON lhp.[Mã học phần] = dhp.[Mã học phần]
                                        LEFT JOIN giangVien gv ON lhp.[Mã giảng viên] = gv.[Mã giảng viên] WHERE dhp.[Mã sinh viên] = @MSV";
                    using (SqlCommand cmd2 = new SqlCommand(query3, conn))
                    {
                        cmd2.Parameters.AddWithValue("@MSV", phienLV.CodeUser);
                        using (SqlDataAdapter adapter = new SqlDataAdapter(cmd2))
                        {
                            DataTable dt = new DataTable();
                            adapter.Fill(dt);
                            DataTable dtCustom = new DataTable();
                            dtCustom.Columns.Add("STT", typeof(int));
                            dtCustom.Columns.Add("Mahp", typeof(string));
                            dtCustom.Columns.Add("Tenhp", typeof(string));
                            dtCustom.Columns.Add("lopdk", typeof(string));
                            dtCustom.Columns.Add("tc", typeof(int));
                            dtCustom.Columns.Add("gv", typeof(string));

                            int stt = 1;
                            foreach (DataRow row in dt.Rows)
                            {
                                dtCustom.Rows.Add(
                                    stt++,
                                    row["Mã học phần"],
                                    row["Tên môn"],
                                    lopDN,
                                    row["Số tín chỉ"],
                                    row["Tên giảng viên"]
                                );
                            }
                            gridControl8.DataSource = dtCustom;
                        }
                    }
                }
                catch (Exception ex)
                {
                    MessageBox.Show("Lỗi kh load đăng ký học phần: " + ex.Message);
                }
            }
        }
        private void pageDangKyHocPhan_VisibleChanged(object sender, EventArgs e)
        {
            if (!pageDangKyHocPhan.Visible) return;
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

        private void repositoryItemButtonEdit1_Click(object sender, EventArgs e)
        {
            var view = gridControl9.MainView as DevExpress.XtraGrid.Views.Grid.GridView;
            int rowIndex = view.FocusedRowHandle;

            if (rowIndex >= 0)
            {
                string maHP = view.GetRowCellValue(rowIndex, "Mahp")?.ToString();
                string tenHP = view.GetRowCellValue(rowIndex, "Tenhp")?.ToString();

                DialogResult result = MessageBox.Show($"Bạn có muốn đăng ký học phần '{tenHP}'?", "Xác nhận", MessageBoxButtons.YesNo);
                if (result == DialogResult.Yes)
                {
                    DangKyHocPhan(phienLV.CodeUser, maHP);
                    MessageBox.Show($"Đã đăng ký học phần: {tenHP}");
                }
            }
        }
        private void DangKyHocPhan(string maSV, string maHP)
        {
            using (SqlConnection conn = new SqlConnection(phienLV.ConnectionString))
            {
                try
                {
                    conn.Open();
                    string query = "INSERT INTO diemHocPhan ([Mã sinh viên], [Mã học phần]) VALUES (@msv, @mahp)";
                    using (SqlCommand cmd = new SqlCommand(query, conn))
                    {
                        cmd.Parameters.AddWithValue("@msv", maSV);
                        cmd.Parameters.AddWithValue("@mahp", maHP);
                        cmd.ExecuteNonQuery();
                    }
                }
                catch (Exception ex)
                {
                    MessageBox.Show("Lỗi khi đăng ký học phần: " + ex.Message);
                }
            }
        }

        // Nút combox chọn kì học
        private void cboHocKy_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (cboHocKy.SelectedItem != null)
            {
                Ketquahoctap();
            }
        }
        private void LoadDanhSachHocKy()
        {
            cboHocKy.Items.Clear();
            cboHocKy.Items.Add("Tất cả");

            using (SqlConnection conn = new SqlConnection(phienLV.ConnectionString))
            {
                conn.Open();
                string query = "SELECT DISTINCT [Học kì] FROM lopHocPhan ORDER BY [Học kì]";
                using (SqlCommand cmd = new SqlCommand(query, conn))
                using (SqlDataReader reader = cmd.ExecuteReader())
                {
                    while (reader.Read())
                    {
                        cboHocKy.Items.Add(reader["Học kì"].ToString());
                    }
                }
            }

            cboHocKy.SelectedIndex = 0;
            cboHocKy.SelectedIndexChanged += (s, e) => Ketquahoctap();
        }

        //Hồ sơ sinh viên
        private void LoadHoSoSinhVien()
        {
            string connectionString = phienLV.ConnectionString;
            string query = @"
                                SELECT 
                                    [Mã hồ sơ], 
                                    [Tên hồ sơ], 
                                    [Bắt buộc]
                                FROM hoSoSinhVien
                                WHERE [Mã sinh viên] = @MaSinhVien";

            using (SqlConnection conn = new SqlConnection(connectionString))
            {
                try
                {
                    conn.Open();
                    using (SqlCommand cmd = new SqlCommand(query, conn))
                    {
                        cmd.Parameters.AddWithValue("@MaSinhVien", phienLV.CodeUser);

                        using (SqlDataAdapter adapter = new SqlDataAdapter(cmd))
                        {
                            DataTable dt = new DataTable();
                            adapter.Fill(dt);

                            if (dt.Rows.Count == 0)
                            {
                                MessageBox.Show("Không có hồ sơ nào được tìm thấy.");
                                return;
                            }

                            DataTable dtCustom = new DataTable();
                            dtCustom.Columns.Add("mhs", typeof(string));
                            dtCustom.Columns.Add("ths", typeof(string));
                            dtCustom.Columns.Add("batbuoc", typeof(string));

                            foreach (DataRow row in dt.Rows)
                            {
                                bool batBuoc = row["Bắt buộc"] != DBNull.Value && (bool)row["Bắt buộc"];
                                //MessageBox.Show(batBuoc.ToString());
                                dtCustom.Rows.Add(
                                    row["Mã hồ sơ"].ToString(),
                                    row["Tên hồ sơ"].ToString(),
                                    batBuoc ? "Có" : "Không"
                                );
                            }

                            gridControl3.DataSource = dtCustom;
                            gridView2.OptionsBehavior.Editable = false;
                            gridView2.OptionsView.ShowIndicator = false;
                            gridView2.OptionsSelection.EnableAppearanceFocusedCell = false;
                            gridView2.OptionsSelection.EnableAppearanceFocusedRow = false;
                            gridView2.OptionsSelection.MultiSelect = false;
                        }
                    }
                }
                catch (Exception ex)
                {
                    MessageBox.Show("Lỗi khi tải hồ sơ: " + ex.Message);
                }
            }
        }


        // Kết quả học tập và điểm rèn luyện 
        private void Ketquahoctap()
        {
            using (SqlConnection conn = new SqlConnection(phienLV.ConnectionString))
            {
                try
                {
                    conn.Open();

                    string query = @"
                SELECT 
                    dhp.[Mã học phần], 
                    lhp.[Tên môn], 
                    lhp.[Số tín chỉ],
                    lhp.[Học kì],
                    dhp.[Điểm chuyên cần], 
                    dhp.[Điểm hs1-1], 
                    dhp.[Điểm hs1-2], 
                    dhp.[Điểm hs2-1], 
                    dhp.[Điểm hs2-2], 
                    dhp.[Điểm TB thường kì], 
                    dhp.[Điểm thi], 
                    dhp.[Điểm tổng kết môn]
                FROM 
                    diemHocPhan dhp 
                JOIN 
                    lopHocPhan lhp ON dhp.[Mã học phần] = lhp.[Mã học phần]
                WHERE 
                    dhp.[Mã sinh viên] = @msv";

                    SqlCommand cmd = new SqlCommand(query, conn);
                    cmd.Parameters.AddWithValue("@msv", phienLV.CodeUser);

                    SqlDataAdapter adapter = new SqlDataAdapter(cmd);
                    DataTable dt = new DataTable();
                    adapter.Fill(dt);

                    string hocKyChon = cboHocKy.SelectedItem?.ToString() ?? "Tất cả";

                    // DataTable cho Grid
                    DataTable dtCustom = new DataTable();
                    dtCustom.Columns.AddRange(new DataColumn[] {
                new DataColumn("mmh", typeof(string)),
                new DataColumn("tmh", typeof(string)),
                new DataColumn("stc", typeof(string)),
                new DataColumn("cc", typeof(string)),
                new DataColumn("hs11", typeof(string)),
                new DataColumn("hs12", typeof(string)),
                new DataColumn("hs21", typeof(string)),
                new DataColumn("hs22", typeof(string)),
                new DataColumn("dtb", typeof(string)),
                new DataColumn("dt", typeof(string)),
                new DataColumn("dtk", typeof(string)),
                new DataColumn("td4", typeof(string)),
                new DataColumn("dc", typeof(string)),
                new DataColumn("xl", typeof(string)),
                new DataColumn("dat", typeof(string)),
            });

                    // Biến tính điểm
                    double tongDiemHe10_TL = 0, tongDiemHe4_TL = 0;
                    double tongDiemHe10_HK = 0, tongDiemHe4_HK = 0;
                    int tongTinChi_TL = 0, tongTinChi_HK = 0;

                    foreach (DataRow row in dt.Rows)
                    {
                        string hocKy = row["Học kì"].ToString();
                        bool isMatch = (hocKyChon == "Tất cả" || hocKy == hocKyChon);

                        int stc = row["Số tín chỉ"] != DBNull.Value ? Convert.ToInt32(row["Số tín chỉ"]) : 0;
                        double dtk = row["Điểm tổng kết môn"] != DBNull.Value ? Convert.ToDouble(row["Điểm tổng kết môn"]) : 0;

                        // Quy đổi
                        string td4 = "0.0", dc = "F", xl = "Kém", dat = "Không đạt";

                        if (dtk >= 8.5) { td4 = "4.0"; dc = "A"; xl = "Giỏi"; dat = "Đạt"; }
                        else if (dtk >= 7.0) { td4 = "3.0"; dc = "B"; xl = "Khá"; dat = "Đạt"; }
                        else if (dtk >= 5.5) { td4 = "2.0"; dc = "C"; xl = "Trung bình"; dat = "Đạt"; }
                        else if (dtk >= 4.0) { td4 = "1.0"; dc = "D"; xl = "Yếu"; dat = "Đạt"; }

                        // Tính tích lũy
                        tongDiemHe10_TL += dtk * stc;
                        tongDiemHe4_TL += Convert.ToDouble(td4) * stc;
                        tongTinChi_TL += stc;

                        // Tính theo học kỳ
                        if (isMatch)
                        {
                            tongDiemHe10_HK += dtk * stc;
                            tongDiemHe4_HK += Convert.ToDouble(td4) * stc;
                            tongTinChi_HK += stc;

                            dtCustom.Rows.Add(
                                        row["Mã học phần"],
                                        row["Tên môn"],
                                        row["Số tín chỉ"],
                                        row["Điểm chuyên cần"] != DBNull.Value ? row["Điểm chuyên cần"].ToString() : "0",
                                        row["Điểm hs1-1"] != DBNull.Value ? row["Điểm hs1-1"].ToString() : "0",
                                        row["Điểm hs1-2"] != DBNull.Value ? row["Điểm hs1-2"].ToString() : "0",
                                        row["Điểm hs2-1"] != DBNull.Value ? row["Điểm hs2-1"].ToString() : "0",
                                        row["Điểm hs2-2"] != DBNull.Value ? row["Điểm hs2-2"].ToString() : "0",
                                        row["Điểm TB thường kì"] != DBNull.Value ? row["Điểm TB thường kì"].ToString() : "0",
                                        row["Điểm thi"] != DBNull.Value ? row["Điểm thi"].ToString() : "0",
                                        row["Điểm tổng kết môn"] != DBNull.Value ? row["Điểm tổng kết môn"].ToString() : "0",
                                        td4, dc, xl, dat
                                    );

                        }
                    }

                    // Hiển thị grid
                    gridControl2.DataSource = dtCustom;

                    // Tính toán kết quả
                    double dtb10_HK = tongTinChi_HK > 0 ? tongDiemHe10_HK / tongTinChi_HK : 0;
                    double dtb4_HK = tongTinChi_HK > 0 ? tongDiemHe4_HK / tongTinChi_HK : 0;
                    double dtb10_TL = tongTinChi_TL > 0 ? tongDiemHe10_TL / tongTinChi_TL : 0;
                    double dtb4_TL = tongTinChi_TL > 0 ? tongDiemHe4_TL / tongTinChi_TL : 0;

                    // Gán label
                    lbDiemTBHK.Text = $"Điểm trung bình học kỳ (hệ 10): {dtb10_HK:0.00}";
                    lbDiemTBHK4.Text = $"Điểm trung bình học kỳ (hệ 4): {dtb4_HK:0.0}";
                    lbXepLoaiHK.Text = $"Xếp loại học lực học kỳ: {XepLoaiHocLuc(dtb10_HK)}";

                    lbDiemTBTL.Text = $"Điểm trung bình tích lũy (hệ 10): {dtb10_TL:0.00}";
                    lbDiemTBTL4.Text = $"GPA tích lũy (hệ 4): {dtb4_TL:0.0}";
                    lbXepLoaiTL.Text = $"Xếp loại học lực tích lũy: {XepLoaiHocLuc(dtb10_TL)}";

                    // Bảng điểm rèn luyện
                    DataTable dtRenLuyen = new DataTable();
                    dtRenLuyen.Columns.Add("Kì học");
                    dtRenLuyen.Columns.Add("Điểm rèn luyện");
                    dtRenLuyen.Columns.Add("Mức xếp loại");

                    void AddRenLuyen(string ky, string diem, string muc) => dtRenLuyen.Rows.Add($"Kì {ky}", diem, muc);

                    if (hocKyChon == "Tất cả")
                    {
                        AddRenLuyen("1", "85", "Tốt");
                        AddRenLuyen("2", "90", "Xuất sắc");
                        AddRenLuyen("3", "75", "Khá");
                        AddRenLuyen("4", "65", "Trung bình");
                        AddRenLuyen("5", "88", "Tốt");
                    }
                    else
                    {
                        switch (hocKyChon)
                        {
                            case "1": AddRenLuyen("1", "85", "Tốt"); break;
                            case "2": AddRenLuyen("2", "90", "Xuất sắc"); break;
                            case "3": AddRenLuyen("3", "75", "Khá"); break;
                            case "4": AddRenLuyen("4", "65", "Trung bình"); break;
                            case "5": AddRenLuyen("5", "88", "Tốt"); break;
                        }
                    }

                    gridControl4.DataSource = dtRenLuyen;
                    gridControl4.MainView = gridView3;
                    gridView3.PopulateColumns();
                    gridView3.OptionsView.ColumnHeaderAutoHeight = DevExpress.Utils.DefaultBoolean.True;
                    gridView3.Appearance.HeaderPanel.TextOptions.HAlignment = DevExpress.Utils.HorzAlignment.Center;
                    gridView3.Appearance.Row.TextOptions.HAlignment = DevExpress.Utils.HorzAlignment.Center;
                    gridView3.Appearance.HeaderPanel.Font = new Font("Times New Roman", 10, FontStyle.Bold);
                    gridView3.Appearance.Row.Font = new Font("Tahoma", 8);
                    gridView3.OptionsBehavior.Editable = false;
                    gridView3.FocusRectStyle = DevExpress.XtraGrid.Views.Grid.DrawFocusRectStyle.None;
                    gridView3.OptionsSelection.EnableAppearanceFocusedCell = false;
                    gridView3.OptionsSelection.EnableAppearanceFocusedRow = false;
                }
                catch (Exception ex)
                {
                    MessageBox.Show("Lỗi khi tải dữ liệu: " + ex.Message);
                }
            }
        }

        private string XepLoaiHocLuc(double diemHe10)
        {
            if (diemHe10 >= 8.5) return "Giỏi";
            else if (diemHe10 >= 7.0) return "Khá";
            else if (diemHe10 >= 5.5) return "Trung bình";
            else if (diemHe10 >= 4.0) return "Yếu";
            else return "Kém";
        }

        private void openPhucKhaoClick(object sender, EventArgs e)
        {
            FormPK pkmoi = new FormPK();
            pkmoi.Show();
        }

        private void Combobox_LoadDanhSachHocKy()
        {
        }
        private void comboBoxHocKy_SelectedIndexChanged(object sender, EventArgs e)
        {
        }

        private void cboHocKy_SelectedIndexChanged_1(object sender, EventArgs e)
        {
            if (cboHocKy.SelectedItem != null)
            {
                string selected = cboHocKy.SelectedItem.ToString();
                VeBieuDoTheoKy(selected);
            }
        }

        private void groupControl1_Paint(object sender, PaintEventArgs e)
        {
        }
        private void gridControl3_Click(object sender, EventArgs e)
        {
        }

        private void repositoryItemButtonEdit1_Click_1(object sender, EventArgs e)
        {
            var view = gridControl9.MainView as DevExpress.XtraGrid.Views.Grid.GridView;
            int rowIndex = view.FocusedRowHandle;

            if (rowIndex >= 0)
            {
                string maHP = view.GetRowCellValue(rowIndex, "Mahp")?.ToString();
                string tenHP = view.GetRowCellValue(rowIndex, "Tenhp")?.ToString();

                DialogResult result = MessageBox.Show($"Bạn có muốn đăng ký học phần '{tenHP}'?", "Xác nhận", MessageBoxButtons.YesNo);
                if (result == DialogResult.Yes)
                {
                    DangKyHocPhan(phienLV.CodeUser, maHP);

                    MessageBox.Show($"Đã đăng ký học phần: {tenHP}");
                }
            }
        }

        private void simpleButton3_Click(object sender, EventArgs e)
        {
            loadHPCDK();
            LoadDanhSachHocKy();
            LoadHoSoSinhVien();
            VeBieuDoTC();
            Ketquahoctap();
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
                        string queryThongTinSV = @"SELECT sv.[Họ và tên],sv.[Giới tính],sv.[Ngày sinh], sv.[Quê quán],sv.[Trạng thái], ldn.[Tên lớp], ldn.[Khóa], cn.[Tên ngành], cn.[Thuộc khoa],cn.[Mã ngành] FROM  sinhVien sv
                            JOIN lopDanhNghia ldn ON sv.[Tên lớp] = ldn.[Tên lớp]
                            JOIN chuyenNganh cn ON ldn.[Mã chuyên ngành] = cn.[Mã ngành] where[Mã sinh viên] = @msv";
                        using (SqlCommand cmd2 = new SqlCommand(queryThongTinSV, conn))
                        {
                            cmd2.Parameters.AddWithValue("@msv", phienLV.CodeUser);
                            using (SqlDataReader reader = cmd2.ExecuteReader())
                            {
                                if (reader.Read())
                                {
                                    labMSV.Text = "Mã sinh viên(ID): " + phienLV.CodeUser;
                                    labHT.Text = "Họ tên: " + reader["Họ và tên"]?.ToString();
                                    labGT.Text = "Giới tính: " + reader["Giới tính"]?.ToString();
                                    labQQ.Text = "Quê quán: " + reader["Quê quán"]?.ToString();
                                    labNS.Text = "Ngày sinh: " + reader["Ngày sinh"]?.ToString();
                                    labLOP.Text = "Tên lớp: " + reader["Tên lớp"]?.ToString();
                                    LABk.Text = "Khóa: " + reader["Khóa"]?.ToString();
                                    lopDN = reader["Tên lớp"]?.ToString().Trim();
                                    labMN.Text = "Mã ngành: " + reader["Mã ngành"]?.ToString();
                                    lbmsv.Text = "Mã sinh viên(ID): " + phienLV.CodeUser;
                                    lbht.Text = "Họ tên: " + reader["Họ và tên"]?.ToString();
                                    lbgt.Text = "Giới tính: " + reader["Giới tính"]?.ToString();
                                    lbqq.Text = "Quê quán: " + reader["Quê quán"]?.ToString();
                                    lbns.Text = "Ngày sinh: " + reader["Ngày sinh"]?.ToString();
                                    lblop.Text = "Tên lớp: " + reader["Tên lớp"]?.ToString();
                                    lbtt.Text = "Trạng thái:" + reader["Trạng thái"]?.ToString();
                                    lbkhoa.Text = "Khoa: " + reader["Thuộc khoa"]?.ToString();
                                    lbnganh.Text = "Chuyên ngành: " + reader["Tên ngành"]?.ToString();
                                    lbk.Text = "Khóa: " + reader["Khóa"]?.ToString();
                                    int k = 0;
                                    int.TryParse(reader["Khóa"]?.ToString(), out k);


                                    switch (k)
                                    {
                                        case 15:
                                            lbnk.Text = "Niên khóa: 2021-2025";

                                            break;
                                        case 16:
                                            lbnk.Text = "Niên khóa: 2022-2026";

                                            break;
                                        case 17:
                                            lbnk.Text = "Niên khóa: 2023-2027";
                                            break;
                                        case 18:
                                            lbnk.Text = "Niên khóa: 2024-2028";
                                            break;
                                    }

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
    }
}