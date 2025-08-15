namespace DA1N2
{
    partial class xoaSoSinhVien
    {
        /// <summary>
        /// Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        /// Clean up any resources being used.
        /// </summary>
        /// <param name="disposing">true if managed resources should be disposed; otherwise, false.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        /// <summary>
        /// Required method for Designer support - do not modify
        /// the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(xoaSoSinhVien));
            lblMSV = new DevExpress.XtraEditors.LabelControl();
            labelControl1 = new DevExpress.XtraEditors.LabelControl();
            comboBoxEdit1 = new DevExpress.XtraEditors.ComboBoxEdit();
            comboBoxEdit2 = new DevExpress.XtraEditors.ComboBoxEdit();
            labelControl2 = new DevExpress.XtraEditors.LabelControl();
            labelControl3 = new DevExpress.XtraEditors.LabelControl();
            checkEdit1 = new DevExpress.XtraEditors.CheckEdit();
            simpleButton1 = new DevExpress.XtraEditors.SimpleButton();
            simpleButton2 = new DevExpress.XtraEditors.SimpleButton();
            richTextBox1 = new System.Windows.Forms.RichTextBox();
            ((System.ComponentModel.ISupportInitialize)comboBoxEdit1.Properties).BeginInit();
            ((System.ComponentModel.ISupportInitialize)comboBoxEdit2.Properties).BeginInit();
            ((System.ComponentModel.ISupportInitialize)checkEdit1.Properties).BeginInit();
            SuspendLayout();
            // 
            // lblMSV
            // 
            lblMSV.AutoSizeMode = DevExpress.XtraEditors.LabelAutoSizeMode.None;
            lblMSV.ImageOptions.Alignment = System.Drawing.ContentAlignment.MiddleLeft;
            lblMSV.ImageOptions.SvgImage = (DevExpress.Utils.Svg.SvgImage)resources.GetObject("lblMSV.ImageOptions.SvgImage");
            lblMSV.Location = new System.Drawing.Point(12, 0);
            lblMSV.Name = "lblMSV";
            lblMSV.Size = new System.Drawing.Size(638, 40);
            lblMSV.TabIndex = 0;
            lblMSV.Text = "           Bạn đang thao tác xóa sinh viên cùng hồ sơ với \"Mã sinh viên\": ";
            // 
            // labelControl1
            // 
            labelControl1.Location = new System.Drawing.Point(51, 49);
            labelControl1.Name = "labelControl1";
            labelControl1.Size = new System.Drawing.Size(60, 16);
            labelControl1.TabIndex = 1;
            labelControl1.Text = "Chọn lý do";
            // 
            // comboBoxEdit1
            // 
            comboBoxEdit1.Location = new System.Drawing.Point(117, 46);
            comboBoxEdit1.Name = "comboBoxEdit1";
            comboBoxEdit1.Properties.Buttons.AddRange(new DevExpress.XtraEditors.Controls.EditorButton[] { new DevExpress.XtraEditors.Controls.EditorButton(DevExpress.XtraEditors.Controls.ButtonPredefines.Combo) });
            comboBoxEdit1.Properties.Items.AddRange(new object[] { "Kết quả học tập kém", "Vi phạm kỷ luật", "Buộc thôi học", "Lý do khác" });
            comboBoxEdit1.Size = new System.Drawing.Size(156, 22);
            comboBoxEdit1.TabIndex = 2;
            comboBoxEdit1.SelectedIndexChanged += comboBoxEdit1_SelectedIndexChanged;
            // 
            // comboBoxEdit2
            // 
            comboBoxEdit2.Location = new System.Drawing.Point(405, 46);
            comboBoxEdit2.Name = "comboBoxEdit2";
            comboBoxEdit2.Properties.Buttons.AddRange(new DevExpress.XtraEditors.Controls.EditorButton[] { new DevExpress.XtraEditors.Controls.EditorButton(DevExpress.XtraEditors.Controls.ButtonPredefines.Combo) });
            comboBoxEdit2.Size = new System.Drawing.Size(245, 22);
            comboBoxEdit2.TabIndex = 3;
            // 
            // labelControl2
            // 
            labelControl2.Location = new System.Drawing.Point(350, 49);
            labelControl2.Name = "labelControl2";
            labelControl2.Size = new System.Drawing.Size(49, 16);
            labelControl2.TabIndex = 4;
            labelControl2.Text = "Chi tiết: ";
            // 
            // labelControl3
            // 
            labelControl3.Location = new System.Drawing.Point(51, 71);
            labelControl3.Name = "labelControl3";
            labelControl3.Size = new System.Drawing.Size(178, 16);
            labelControl3.TabIndex = 6;
            labelControl3.Text = "Chi tiết lý do đình chỉ sinh viên:";
            // 
            // checkEdit1
            // 
            checkEdit1.Location = new System.Drawing.Point(464, 211);
            checkEdit1.Name = "checkEdit1";
            checkEdit1.Properties.Caption = "Xác nhận bạn không phải là người";
            checkEdit1.Size = new System.Drawing.Size(225, 24);
            checkEdit1.TabIndex = 7;
            // 
            // simpleButton1
            // 
            simpleButton1.Appearance.Font = new System.Drawing.Font("Tahoma", 10.2F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, 0);
            simpleButton1.Appearance.Options.UseFont = true;
            simpleButton1.ImageOptions.Image = Properties.Resources.trash_32x32;
            simpleButton1.Location = new System.Drawing.Point(440, 252);
            simpleButton1.Name = "simpleButton1";
            simpleButton1.Size = new System.Drawing.Size(168, 49);
            simpleButton1.TabIndex = 8;
            simpleButton1.Text = "Xác nhận xóa";
            simpleButton1.Click += simpleButton1_Click;
            // 
            // simpleButton2
            // 
            simpleButton2.Appearance.Font = new System.Drawing.Font("Tahoma", 10.2F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, 0);
            simpleButton2.Appearance.Options.UseFont = true;
            simpleButton2.ImageOptions.Image = Properties.Resources.reset_32x321;
            simpleButton2.Location = new System.Drawing.Point(116, 252);
            simpleButton2.Name = "simpleButton2";
            simpleButton2.Size = new System.Drawing.Size(126, 49);
            simpleButton2.TabIndex = 9;
            simpleButton2.Text = "\"Giá như\"";
            simpleButton2.Click += simpleButton2_Click;
            // 
            // richTextBox1
            // 
            richTextBox1.Location = new System.Drawing.Point(51, 93);
            richTextBox1.Name = "richTextBox1";
            richTextBox1.Size = new System.Drawing.Size(599, 112);
            richTextBox1.TabIndex = 10;
            richTextBox1.Text = "";
            // 
            // xoaSoSinhVien
            // 
            AutoScaleDimensions = new System.Drawing.SizeF(7F, 16F);
            AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            ClientSize = new System.Drawing.Size(701, 313);
            Controls.Add(richTextBox1);
            Controls.Add(simpleButton2);
            Controls.Add(simpleButton1);
            Controls.Add(checkEdit1);
            Controls.Add(labelControl3);
            Controls.Add(labelControl2);
            Controls.Add(comboBoxEdit2);
            Controls.Add(comboBoxEdit1);
            Controls.Add(labelControl1);
            Controls.Add(lblMSV);
            Name = "xoaSoSinhVien";
            Text = "Xóa sổ sinh viên";
            Shown += xoaSoSinhVien_Shown;
            ((System.ComponentModel.ISupportInitialize)comboBoxEdit1.Properties).EndInit();
            ((System.ComponentModel.ISupportInitialize)comboBoxEdit2.Properties).EndInit();
            ((System.ComponentModel.ISupportInitialize)checkEdit1.Properties).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private DevExpress.XtraEditors.LabelControl lblMSV;
        private DevExpress.XtraEditors.LabelControl labelControl1;
        private DevExpress.XtraEditors.ComboBoxEdit comboBoxEdit1;
        private DevExpress.XtraEditors.ComboBoxEdit comboBoxEdit2;
        private DevExpress.XtraEditors.LabelControl labelControl2;
        private DevExpress.XtraEditors.LabelControl labelControl3;
        private DevExpress.XtraEditors.CheckEdit checkEdit1;
        private DevExpress.XtraEditors.SimpleButton simpleButton1;
        private DevExpress.XtraEditors.SimpleButton simpleButton2;
        private System.Windows.Forms.RichTextBox richTextBox1;
    }
}