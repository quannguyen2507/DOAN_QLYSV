using DevExpress.XtraEditors;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using System.IO;

namespace DA1N2
{
    public partial class FormPK : DevExpress.XtraEditors.XtraForm
    {
        public FormPK()
        {
            InitializeComponent();
        }
        List<string> danhSachDuongDan = new List<string>();
        private void simpleButton3_Click(object sender, EventArgs e)
        {
            OpenFileDialog ofd = new OpenFileDialog();
            ofd.Title = "Chọn ảnh";
            ofd.Filter = "Ảnh (*.jpg;*.jpeg;*.png;*.bmp;*.gif)|*.jpg;*.jpeg;*.png;*.bmp;*.gif";
            ofd.Multiselect = true;

            if (ofd.ShowDialog() == DialogResult.OK)
            {
                danhSachDuongDan = ofd.FileNames.ToList();

                var tenFileChiTiet = danhSachDuongDan.Select(f => Path.GetFileName(f));
                memoEdit2.Text = string.Join("; ", tenFileChiTiet);
            }
        }

        private void radioButton1_CheckedChanged(object sender, EventArgs e)
        {
            if (radioButton1.Checked)
            {
                labelControl8.Enabled = false;
                labelControl9.Enabled = false;
                comboBoxEdit3.Enabled = false;
                spinEdit2.Enabled = false;

                labelControl5.Enabled = true;
                labelControl6.Enabled = true;
                comboBoxEdit2.Enabled = true;
                spinEdit1.Enabled = true;
            }
        }

        private void radioButton2_CheckedChanged(object sender, EventArgs e)
        {
            if (radioButton2.Checked)
            {
                labelControl5.Enabled = false;
                labelControl6.Enabled = false;
                comboBoxEdit2.Enabled = false;
                spinEdit1.Enabled = false;

                labelControl8.Enabled = true;
                labelControl9.Enabled = true;
                comboBoxEdit3.Enabled = true;
                spinEdit2.Enabled = true;
            }
        }
    }
}