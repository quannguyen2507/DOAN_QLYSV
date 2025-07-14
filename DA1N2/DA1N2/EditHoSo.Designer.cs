namespace DA1N2
{
    partial class EditHoSo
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
            components = new System.ComponentModel.Container();
            labelControl1 = new DevExpress.XtraEditors.LabelControl();
            gridControl1 = new DevExpress.XtraGrid.GridControl();
            gridView1 = new DevExpress.XtraGrid.Views.Grid.GridView();
            STT = new DevExpress.XtraGrid.Columns.GridColumn();
            gridColumn2 = new DevExpress.XtraGrid.Columns.GridColumn();
            gridColumn3 = new DevExpress.XtraGrid.Columns.GridColumn();
            gridColumn4 = new DevExpress.XtraGrid.Columns.GridColumn();
            gridColumn5 = new DevExpress.XtraGrid.Columns.GridColumn();
            gridColumn1 = new DevExpress.XtraGrid.Columns.GridColumn();
            checkButton2 = new DevExpress.XtraEditors.CheckButton();
            checkButton1 = new DevExpress.XtraEditors.CheckButton();
            checkButton3 = new DevExpress.XtraEditors.CheckButton();
            textBox4 = new System.Windows.Forms.TextBox();
            textBox3 = new System.Windows.Forms.TextBox();
            labelControl22 = new DevExpress.XtraEditors.LabelControl();
            labGT = new DevExpress.XtraEditors.LabelControl();
            labHT = new DevExpress.XtraEditors.LabelControl();
            dateTimePicker1 = new System.Windows.Forms.DateTimePicker();
            labelControl2 = new DevExpress.XtraEditors.LabelControl();
            dateTimeChartRangeControlClient1 = new DevExpress.XtraEditors.DateTimeChartRangeControlClient();
            radialMenu1 = new DevExpress.XtraBars.Ribbon.RadialMenu(components);
            radialMenu2 = new DevExpress.XtraBars.Ribbon.RadialMenu(components);
            Có = new System.Windows.Forms.RadioButton();
            radioButton1 = new System.Windows.Forms.RadioButton();
            ((System.ComponentModel.ISupportInitialize)gridControl1).BeginInit();
            ((System.ComponentModel.ISupportInitialize)gridView1).BeginInit();
            ((System.ComponentModel.ISupportInitialize)dateTimeChartRangeControlClient1).BeginInit();
            ((System.ComponentModel.ISupportInitialize)radialMenu1).BeginInit();
            ((System.ComponentModel.ISupportInitialize)radialMenu2).BeginInit();
            SuspendLayout();
            // 
            // labelControl1
            // 
            labelControl1.Appearance.Font = new System.Drawing.Font("Times New Roman", 13.8F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, 163);
            labelControl1.Appearance.ForeColor = System.Drawing.SystemColors.ActiveCaptionText;
            labelControl1.Appearance.Options.UseFont = true;
            labelControl1.Appearance.Options.UseForeColor = true;
            labelControl1.Location = new System.Drawing.Point(251, 12);
            labelControl1.Name = "labelControl1";
            labelControl1.Size = new System.Drawing.Size(333, 25);
            labelControl1.TabIndex = 113;
            labelControl1.Text = "DANH SÁCH HỒ SƠ CÁ NHÂN";
            // 
            // gridControl1
            // 
            gridControl1.Location = new System.Drawing.Point(12, 167);
            gridControl1.MainView = gridView1;
            gridControl1.Name = "gridControl1";
            gridControl1.Size = new System.Drawing.Size(776, 295);
            gridControl1.TabIndex = 114;
            gridControl1.ViewCollection.AddRange(new DevExpress.XtraGrid.Views.Base.BaseView[] { gridView1 });
            // 
            // gridView1
            // 
            gridView1.Appearance.HeaderPanel.Font = new System.Drawing.Font("Tahoma", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, 163);
            gridView1.Appearance.HeaderPanel.FontStyleDelta = System.Drawing.FontStyle.Bold;
            gridView1.Appearance.HeaderPanel.Options.UseFont = true;
            gridView1.Columns.AddRange(new DevExpress.XtraGrid.Columns.GridColumn[] { STT, gridColumn2, gridColumn3, gridColumn4, gridColumn5, gridColumn1 });
            gridView1.GridControl = gridControl1;
            gridView1.Name = "gridView1";
            gridView1.OptionsView.ShowGroupPanel = false;
            // 
            // STT
            // 
            STT.AppearanceHeader.BackColor = System.Drawing.Color.FromArgb(0, 192, 192);
            STT.AppearanceHeader.Font = new System.Drawing.Font("Tahoma", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, 163);
            STT.AppearanceHeader.Options.UseBackColor = true;
            STT.AppearanceHeader.Options.UseFont = true;
            STT.AppearanceHeader.Options.UseTextOptions = true;
            STT.AppearanceHeader.TextOptions.HAlignment = DevExpress.Utils.HorzAlignment.Center;
            STT.AppearanceHeader.TextOptions.VAlignment = DevExpress.Utils.VertAlignment.Center;
            STT.Caption = "STT";
            STT.FieldName = "monHocHP";
            STT.MinWidth = 25;
            STT.Name = "STT";
            STT.Visible = true;
            STT.VisibleIndex = 0;
            STT.Width = 53;
            // 
            // gridColumn2
            // 
            gridColumn2.AppearanceCell.Options.UseTextOptions = true;
            gridColumn2.AppearanceCell.TextOptions.HAlignment = DevExpress.Utils.HorzAlignment.Center;
            gridColumn2.AppearanceCell.TextOptions.VAlignment = DevExpress.Utils.VertAlignment.Center;
            gridColumn2.AppearanceHeader.BackColor = System.Drawing.Color.FromArgb(0, 192, 192);
            gridColumn2.AppearanceHeader.ForeColor = System.Drawing.Color.White;
            gridColumn2.AppearanceHeader.Options.UseBackColor = true;
            gridColumn2.AppearanceHeader.Options.UseForeColor = true;
            gridColumn2.AppearanceHeader.Options.UseTextOptions = true;
            gridColumn2.AppearanceHeader.TextOptions.HAlignment = DevExpress.Utils.HorzAlignment.Center;
            gridColumn2.Caption = "Mã hồ sơ";
            gridColumn2.FieldName = "STC";
            gridColumn2.MinWidth = 25;
            gridColumn2.Name = "gridColumn2";
            gridColumn2.Visible = true;
            gridColumn2.VisibleIndex = 1;
            // 
            // gridColumn3
            // 
            gridColumn3.Caption = "Tên hồ sơ";
            gridColumn3.MinWidth = 25;
            gridColumn3.Name = "gridColumn3";
            gridColumn3.Visible = true;
            gridColumn3.VisibleIndex = 2;
            gridColumn3.Width = 230;
            // 
            // gridColumn4
            // 
            gridColumn4.Caption = "Ngày cập nhật";
            gridColumn4.MinWidth = 25;
            gridColumn4.Name = "gridColumn4";
            gridColumn4.Visible = true;
            gridColumn4.VisibleIndex = 3;
            gridColumn4.Width = 194;
            // 
            // gridColumn5
            // 
            gridColumn5.Caption = "Bắt buộc";
            gridColumn5.MinWidth = 25;
            gridColumn5.Name = "gridColumn5";
            gridColumn5.Visible = true;
            gridColumn5.VisibleIndex = 4;
            gridColumn5.Width = 109;
            // 
            // gridColumn1
            // 
            gridColumn1.Caption = "Đã nộp";
            gridColumn1.MinWidth = 25;
            gridColumn1.Name = "gridColumn1";
            gridColumn1.Visible = true;
            gridColumn1.VisibleIndex = 5;
            gridColumn1.Width = 85;
            // 
            // checkButton2
            // 
            checkButton2.Appearance.Font = new System.Drawing.Font("Times New Roman", 10.2F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, 163);
            checkButton2.Appearance.Options.UseFont = true;
            checkButton2.Location = new System.Drawing.Point(578, 494);
            checkButton2.Name = "checkButton2";
            checkButton2.Size = new System.Drawing.Size(118, 42);
            checkButton2.TabIndex = 116;
            checkButton2.Text = "THOÁT";
            // 
            // checkButton1
            // 
            checkButton1.Appearance.Font = new System.Drawing.Font("Times New Roman", 10.2F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, 163);
            checkButton1.Appearance.Options.UseFont = true;
            checkButton1.Location = new System.Drawing.Point(153, 494);
            checkButton1.Name = "checkButton1";
            checkButton1.Size = new System.Drawing.Size(118, 42);
            checkButton1.TabIndex = 115;
            checkButton1.Text = "Lưu";
            // 
            // checkButton3
            // 
            checkButton3.Appearance.Font = new System.Drawing.Font("Times New Roman", 10.2F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, 163);
            checkButton3.Appearance.Options.UseFont = true;
            checkButton3.Location = new System.Drawing.Point(362, 494);
            checkButton3.Name = "checkButton3";
            checkButton3.Size = new System.Drawing.Size(118, 42);
            checkButton3.TabIndex = 117;
            checkButton3.Text = "Thêm";
            // 
            // textBox4
            // 
            textBox4.Location = new System.Drawing.Point(131, 84);
            textBox4.Name = "textBox4";
            textBox4.Size = new System.Drawing.Size(254, 27);
            textBox4.TabIndex = 122;
            // 
            // textBox3
            // 
            textBox3.Location = new System.Drawing.Point(131, 53);
            textBox3.Name = "textBox3";
            textBox3.Size = new System.Drawing.Size(254, 27);
            textBox3.TabIndex = 121;
            // 
            // labelControl22
            // 
            labelControl22.Appearance.Font = new System.Drawing.Font("Times New Roman", 10.2F, System.Drawing.FontStyle.Bold);
            labelControl22.Appearance.ForeColor = System.Drawing.SystemColors.ActiveCaptionText;
            labelControl22.Appearance.Options.UseFont = true;
            labelControl22.Appearance.Options.UseForeColor = true;
            labelControl22.Location = new System.Drawing.Point(31, 122);
            labelControl22.Name = "labelControl22";
            labelControl22.Size = new System.Drawing.Size(108, 19);
            labelControl22.TabIndex = 120;
            labelControl22.Text = "Ngày cập nhật:";
            // 
            // labGT
            // 
            labGT.Appearance.Font = new System.Drawing.Font("Times New Roman", 10.2F, System.Drawing.FontStyle.Bold);
            labGT.Appearance.ForeColor = System.Drawing.SystemColors.ActiveCaptionText;
            labGT.Appearance.Options.UseFont = true;
            labGT.Appearance.Options.UseForeColor = true;
            labGT.Location = new System.Drawing.Point(31, 91);
            labGT.Name = "labGT";
            labGT.Size = new System.Drawing.Size(75, 19);
            labGT.TabIndex = 119;
            labGT.Text = "Tên hồ sơ:";
            // 
            // labHT
            // 
            labHT.Appearance.Font = new System.Drawing.Font("Times New Roman", 10.2F, System.Drawing.FontStyle.Bold);
            labHT.Appearance.ForeColor = System.Drawing.SystemColors.ActiveCaptionText;
            labHT.Appearance.Options.UseFont = true;
            labHT.Appearance.Options.UseForeColor = true;
            labHT.Location = new System.Drawing.Point(31, 58);
            labHT.Name = "labHT";
            labHT.Size = new System.Drawing.Size(72, 19);
            labHT.TabIndex = 118;
            labHT.Text = "Mã hồ sơ:";
            // 
            // dateTimePicker1
            // 
            dateTimePicker1.Location = new System.Drawing.Point(145, 116);
            dateTimePicker1.Name = "dateTimePicker1";
            dateTimePicker1.Size = new System.Drawing.Size(240, 27);
            dateTimePicker1.TabIndex = 124;
            // 
            // labelControl2
            // 
            labelControl2.Appearance.Font = new System.Drawing.Font("Times New Roman", 10.2F, System.Drawing.FontStyle.Bold);
            labelControl2.Appearance.ForeColor = System.Drawing.SystemColors.ActiveCaptionText;
            labelControl2.Appearance.Options.UseFont = true;
            labelControl2.Appearance.Options.UseForeColor = true;
            labelControl2.Location = new System.Drawing.Point(434, 58);
            labelControl2.Name = "labelControl2";
            labelControl2.Size = new System.Drawing.Size(71, 19);
            labelControl2.TabIndex = 125;
            labelControl2.Text = "Bắt buộc:";
            // 
            // radialMenu1
            // 
            radialMenu1.Name = "radialMenu1";
            // 
            // radialMenu2
            // 
            radialMenu2.Name = "radialMenu2";
            // 
            // Có
            // 
            Có.AutoSize = true;
            Có.Font = new System.Drawing.Font("Times New Roman", 10.2F, System.Drawing.FontStyle.Bold);
            Có.Location = new System.Drawing.Point(541, 53);
            Có.Name = "Có";
            Có.Size = new System.Drawing.Size(51, 23);
            Có.TabIndex = 126;
            Có.TabStop = true;
            Có.Text = "Có";
            Có.UseVisualStyleBackColor = true;
            // 
            // radioButton1
            // 
            radioButton1.AutoSize = true;
            radioButton1.Font = new System.Drawing.Font("Times New Roman", 10.2F, System.Drawing.FontStyle.Bold);
            radioButton1.Location = new System.Drawing.Point(611, 53);
            radioButton1.Name = "radioButton1";
            radioButton1.Size = new System.Drawing.Size(78, 23);
            radioButton1.TabIndex = 127;
            radioButton1.TabStop = true;
            radioButton1.Text = "Không";
            radioButton1.UseVisualStyleBackColor = true;
            // 
            // EditHoSo
            // 
            AutoScaleDimensions = new System.Drawing.SizeF(8F, 20F);
            AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            ClientSize = new System.Drawing.Size(804, 552);
            Controls.Add(radioButton1);
            Controls.Add(Có);
            Controls.Add(labelControl2);
            Controls.Add(dateTimePicker1);
            Controls.Add(textBox4);
            Controls.Add(textBox3);
            Controls.Add(labelControl22);
            Controls.Add(labGT);
            Controls.Add(labHT);
            Controls.Add(checkButton3);
            Controls.Add(checkButton2);
            Controls.Add(checkButton1);
            Controls.Add(gridControl1);
            Controls.Add(labelControl1);
            Name = "EditHoSo";
            Text = "EditHoSo";
            ((System.ComponentModel.ISupportInitialize)gridControl1).EndInit();
            ((System.ComponentModel.ISupportInitialize)gridView1).EndInit();
            ((System.ComponentModel.ISupportInitialize)dateTimeChartRangeControlClient1).EndInit();
            ((System.ComponentModel.ISupportInitialize)radialMenu1).EndInit();
            ((System.ComponentModel.ISupportInitialize)radialMenu2).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private DevExpress.XtraEditors.LabelControl labelControl1;
        private DevExpress.XtraGrid.GridControl gridControl1;
        private DevExpress.XtraGrid.Views.Grid.GridView gridView1;
        private DevExpress.XtraGrid.Columns.GridColumn STT;
        private DevExpress.XtraGrid.Columns.GridColumn gridColumn3;
        private DevExpress.XtraGrid.Columns.GridColumn gridColumn4;
        private DevExpress.XtraGrid.Columns.GridColumn gridColumn5;
        private DevExpress.XtraGrid.Columns.GridColumn gridColumn1;
        private DevExpress.XtraEditors.CheckButton checkButton2;
        private DevExpress.XtraEditors.CheckButton checkButton1;
        private DevExpress.XtraEditors.CheckButton checkButton3;
        internal DevExpress.XtraGrid.Columns.GridColumn gridColumn2;
        private System.Windows.Forms.TextBox textBox4;
        private System.Windows.Forms.TextBox textBox3;
        private DevExpress.XtraEditors.LabelControl labelControl22;
        private DevExpress.XtraEditors.LabelControl labGT;
        private DevExpress.XtraEditors.LabelControl labHT;
        private System.Windows.Forms.DateTimePicker dateTimePicker1;
        private DevExpress.XtraEditors.LabelControl labelControl2;
        private DevExpress.XtraEditors.DateTimeChartRangeControlClient dateTimeChartRangeControlClient1;
        private DevExpress.XtraBars.Ribbon.RadialMenu radialMenu1;
        private DevExpress.XtraBars.Ribbon.RadialMenu radialMenu2;
        private System.Windows.Forms.RadioButton Có;
        private System.Windows.Forms.RadioButton radioButton1;
    }
}