using DevExpress.XtraEditors;
using DevExpress.XtraVerticalGrid.Native;
using ExcelDataReader;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace DA1N2
{
    public partial class importDiem : DevExpress.XtraEditors.XtraForm
    {
        public DevExpress.XtraGrid.GridControl MainGridControl { get; set; }
        private DataTable _excelTable;
        private DataTable _originalExcelTable;
        public delegate void DataImportedEventHandler(Dictionary<string, Dictionary<string, object>> importedData);
        public event DataImportedEventHandler DataImported;
        public importDiem()
        {
            InitializeComponent();
        }
        //mở cửa sổ chọn file điểm
        private void simpleButton1_Click(object sender, EventArgs e)
        {
            OpenFileDialog openFileDialog = new OpenFileDialog();
            openFileDialog.Filter = "Excel Files|*.xls;*.xlsx";

            if (openFileDialog.ShowDialog() == DialogResult.OK)
            {
                string filePath = openFileDialog.FileName;
                LoadExcelToGrid(filePath);
            }
        }
        //Tải dữ liệu  lên grid tạm
        private void LoadExcelToGrid(string filePath)
        {
            System.Text.Encoding.RegisterProvider(System.Text.CodePagesEncodingProvider.Instance);
            using (var stream = File.Open(filePath, FileMode.Open, FileAccess.Read))
            {
                using (var reader = ExcelReaderFactory.CreateReader(stream))
                {
                    var result = reader.AsDataSet(new ExcelDataSetConfiguration()
                    {
                        ConfigureDataTable = (_) => new ExcelDataTableConfiguration() { UseHeaderRow = false }
                    });

                    _originalExcelTable = result.Tables[0].Copy();
                    _excelTable = _originalExcelTable.Copy();
                    gridControl1.DataSource = _excelTable;

                    if (_excelTable.Rows.Count > 0)
                        spnRowStart.Value = 1;

                }
            }

        }

        //Xử  lý thsy đổi tùy chọn nếu dòng bắt đầu khác 1
        private void spnRowStart_ValueChanged(object sender, EventArgs e)
        {
            if (_originalExcelTable == null || _originalExcelTable.Rows.Count == 0)
                return;

            int rowIndex = (int)spnRowStart.Value - 1;
            if (rowIndex < 0 || rowIndex >= _originalExcelTable.Rows.Count)
                return;

            DataRow headerRow = _originalExcelTable.Rows[rowIndex];

            DataTable dtNew = new DataTable();
            for (int i = 0; i < _originalExcelTable.Columns.Count; i++)
            {
                string colName = headerRow[i]?.ToString()?.Trim();
                if (string.IsNullOrEmpty(colName))
                    colName = $"Column{i}";

                while (dtNew.Columns.Contains(colName))
                    colName += "_1";

                dtNew.Columns.Add(colName);
            }

            for (int i = rowIndex + 1; i < _originalExcelTable.Rows.Count; i++)
            {
                DataRow oldRow = _originalExcelTable.Rows[i];
                DataRow newRow = dtNew.NewRow();
                for (int j = 0; j < dtNew.Columns.Count; j++)
                {
                    newRow[j] = oldRow[j];
                }
                dtNew.Rows.Add(newRow);
            }

            _excelTable = dtNew;
            gridControl1.DataSource = null;
            gridControl1.DataSource = _excelTable;
            gridView1.PopulateColumns();

            var headers = _excelTable.Columns.Cast<DataColumn>().Select(c => c.ColumnName).ToList();

            cbbMaSV.Properties.Items.Clear();
            comboBoxEdit1.Properties.Items.Clear();
            comboBoxEdit2.Properties.Items.Clear();
            comboBoxEdit3.Properties.Items.Clear();
            comboBoxEdit4.Properties.Items.Clear();
            comboBoxEdit5.Properties.Items.Clear();
            comboBoxEdit6.Properties.Items.Clear();
            comboBoxEdit7.Properties.Items.Clear();
            comboBoxEdit8.Properties.Items.Clear();

            foreach (var h in headers)
            {
                cbbMaSV.Properties.Items.Add(h);
                comboBoxEdit1.Properties.Items.Add(h);
                comboBoxEdit2.Properties.Items.Add(h);
                comboBoxEdit3.Properties.Items.Add(h);
                comboBoxEdit4.Properties.Items.Add(h);
                comboBoxEdit5.Properties.Items.Add(h);
                comboBoxEdit6.Properties.Items.Add(h);
                comboBoxEdit7.Properties.Items.Add(h);
                comboBoxEdit8.Properties.Items.Add(h);
            }
        }

        //Import vào bảng kqht trong form chính
        private void simpleButton2_Click(object sender, EventArgs e)
        {
            if (_excelTable == null || _excelTable.Rows.Count == 0)
            {
                MessageBox.Show("Không có dữ liệu Excel để import!");
                return;
            }

            if (string.IsNullOrEmpty(cbbMaSV.Text))
            {
                MessageBox.Show("Vui lòng chọn cột Mã sinh viên trong file Excel!");
                return;
            }

            var importedData = new Dictionary<string, Dictionary<string, object>>();

            foreach (DataRow excelRow in _excelTable.Rows)
            {
                string msv = excelRow[cbbMaSV.Text]?.ToString()?.Trim();
                if (string.IsNullOrEmpty(msv)) continue;

                var rowData = new Dictionary<string, object>();

                MapColumn(rowData, excelRow, comboBoxEdit1.Text, "Dhs11");
                MapColumn(rowData, excelRow, comboBoxEdit2.Text, "Dhs12");
                MapColumn(rowData, excelRow, comboBoxEdit3.Text, "Dhs13");
                MapColumn(rowData, excelRow, comboBoxEdit4.Text, "Dhs14");
                MapColumn(rowData, excelRow, comboBoxEdit5.Text, "Dhs21");
                MapColumn(rowData, excelRow, comboBoxEdit6.Text, "Dhs22");
                MapColumn(rowData, excelRow, comboBoxEdit7.Text, "Dhs23");
                MapColumn(rowData, excelRow, comboBoxEdit8.Text, "Dhs24");

                importedData[msv] = rowData;
            }

            if (importedData.Count == 0)
            {
                MessageBox.Show("Không tìm thấy dữ liệu phù hợp để import!");
                return;
            }

            DataImported?.Invoke(importedData);

            this.DialogResult = DialogResult.OK;
            this.Close();
        }

        //private void UpdateColumnIfSelected(DataRow mainRow, DataRow excelRow, string excelColumn, string mainColumn)
        //{
        //    if (!string.IsNullOrEmpty(excelColumn) && excelRow.Table.Columns.Contains(excelColumn))
        //    {
        //        object value = excelRow[excelColumn];
        //        if (value != null && value != DBNull.Value)
        //        {
        //            if (float.TryParse(value.ToString(), out float floatValue))
        //            {
        //                mainRow[mainColumn] = floatValue;
        //            }
        //            else
        //            {
        //                mainRow[mainColumn] = DBNull.Value;
        //            }
        //        }
        //    }
        //}

        //Ánh xạ các cột điểm để  xử lý
        private void MapColumn(Dictionary<string, object> rowData, DataRow excelRow, string excelColName, string targetColName)
        {
            if (!string.IsNullOrEmpty(excelColName) && excelRow.Table.Columns.Contains(excelColName))
            {
                object value = excelRow[excelColName];
                if (value != null && value != DBNull.Value)
                {
                    if (value.ToString().Trim() == "")
                    {
                        rowData[targetColName] = DBNull.Value;
                    }
                    else
                    {
                        if (targetColName.StartsWith("Dhs") || targetColName == "TBTK" || targetColName == "DT" || targetColName == "TBM")
                        {
                            if (float.TryParse(value.ToString(), out float floatValue))
                            {
                                rowData[targetColName] = floatValue;
                            }
                            else
                            {
                                rowData[targetColName] = DBNull.Value;
                            }
                        }
                        else
                        {
                            rowData[targetColName] = value;
                        }
                    }
                }
                else
                {
                    rowData[targetColName] = DBNull.Value;
                }
            }
        }
        //Các tùy chọn import loại điểm và tự đôngnj chọn cột phù hợp
        private void checkEdit1_CheckedChanged(object sender, EventArgs e)
        {
            if (!checkEdit1.Checked) return;

            string targetValue = "Điểm hs1-1";
            int foundIndex = -1;

            for (int i = 0; i < comboBoxEdit1.Properties.Items.Count; i++)
            {
                if (comboBoxEdit1.Properties.Items[i]?.ToString() == targetValue)
                {
                    foundIndex = i;
                    break;
                }
            }

            if (foundIndex >= 0)
            {
                comboBoxEdit1.SelectedIndex = foundIndex;
            }
            else if (comboBoxEdit1.Properties.Items.Count > 0)
            {
                comboBoxEdit1.SelectedIndex = 0;
            }
        }

        private void checkEdit2_CheckedChanged(object sender, EventArgs e)
        {
            if (!checkEdit2.Checked) return;

            string targetValue = "Điểm hs1-2";
            int foundIndex = -1;

            for (int i = 0; i < comboBoxEdit2.Properties.Items.Count; i++)
            {
                if (comboBoxEdit2.Properties.Items[i]?.ToString() == targetValue)
                {
                    foundIndex = i;
                    break;
                }
            }

            if (foundIndex >= 0)
            {
                comboBoxEdit2.SelectedIndex = foundIndex;
            }
            else if (comboBoxEdit1.Properties.Items.Count > 0)
            {
                comboBoxEdit2.SelectedIndex = 0;
            }
        }

        private void checkEdit4_CheckedChanged(object sender, EventArgs e)
        {
            if (!checkEdit4.Checked) return;

            string targetValue = "Điểm hs1-3";
            int foundIndex = -1;

            for (int i = 0; i < comboBoxEdit1.Properties.Items.Count; i++)
            {
                if (comboBoxEdit3.Properties.Items[i]?.ToString() == targetValue)
                {
                    foundIndex = i;
                    break;
                }
            }

            if (foundIndex >= 0)
            {
                comboBoxEdit3.SelectedIndex = foundIndex;
            }
            else if (comboBoxEdit3.Properties.Items.Count > 0)
            {
                comboBoxEdit3.SelectedIndex = 0;
            }
        }

        private void checkEdit3_CheckedChanged(object sender, EventArgs e)
        {
            if (!checkEdit3.Checked) return;

            string targetValue = "Điểm hs1-4";
            int foundIndex = -1;

            for (int i = 0; i < comboBoxEdit1.Properties.Items.Count; i++)
            {
                if (comboBoxEdit4.Properties.Items[i]?.ToString() == targetValue)
                {
                    foundIndex = i;
                    break;
                }
            }

            if (foundIndex >= 0)
            {
                comboBoxEdit4.SelectedIndex = foundIndex;
            }
            else if (comboBoxEdit4.Properties.Items.Count > 0)
            {
                comboBoxEdit4.SelectedIndex = 0;
            }
        }

        private void checkEdit8_CheckedChanged(object sender, EventArgs e)
        {
            if (!checkEdit8.Checked) return;

            string targetValue = "Điểm hs2-1";
            int foundIndex = -1;

            for (int i = 0; i < comboBoxEdit5.Properties.Items.Count; i++)
            {
                if (comboBoxEdit5.Properties.Items[i]?.ToString() == targetValue)
                {
                    foundIndex = i;
                    break;
                }
            }

            if (foundIndex >= 0)
            {
                comboBoxEdit5.SelectedIndex = foundIndex;
            }
            else if (comboBoxEdit5.Properties.Items.Count > 0)
            {
                comboBoxEdit5.SelectedIndex = 0;
            }
        }

        private void checkEdit7_CheckedChanged(object sender, EventArgs e)
        {
            if (!checkEdit7.Checked) return;

            string targetValue = "Điểm hs2-2";
            int foundIndex = -1;

            for (int i = 0; i < comboBoxEdit6.Properties.Items.Count; i++)
            {
                if (comboBoxEdit6.Properties.Items[i]?.ToString() == targetValue)
                {
                    foundIndex = i;
                    break;
                }
            }

            if (foundIndex >= 0)
            {
                comboBoxEdit6.SelectedIndex = foundIndex;
            }
            else if (comboBoxEdit6.Properties.Items.Count > 0)
            {
                comboBoxEdit6.SelectedIndex = 0;
            }
        }

        private void checkEdit6_CheckedChanged(object sender, EventArgs e)
        {
            if (!checkEdit6.Checked) return;

            string targetValue = "Điểm hs2-3";
            int foundIndex = -1;

            for (int i = 0; i < comboBoxEdit7.Properties.Items.Count; i++)
            {
                if (comboBoxEdit7.Properties.Items[i]?.ToString() == targetValue)
                {
                    foundIndex = i;
                    break;
                }
            }

            if (foundIndex >= 0)
            {
                comboBoxEdit7.SelectedIndex = foundIndex;
            }
            else if (comboBoxEdit7.Properties.Items.Count > 0)
            {
                comboBoxEdit7.SelectedIndex = 0;
            }
        }

        private void checkEdit5_CheckedChanged(object sender, EventArgs e)
        {
            if (!checkEdit5.Checked) return;

            string targetValue = "Điểm hs2-4";
            int foundIndex = -1;

            for (int i = 0; i < comboBoxEdit8.Properties.Items.Count; i++)
            {
                if (comboBoxEdit8.Properties.Items[i]?.ToString() == targetValue)
                {
                    foundIndex = i;
                    break;
                }
            }

            if (foundIndex >= 0)
            {
                comboBoxEdit8.SelectedIndex = foundIndex;
            }
            else if (comboBoxEdit8.Properties.Items.Count > 0)
            {
                comboBoxEdit8.SelectedIndex = 0;
            }
        }
    }
}