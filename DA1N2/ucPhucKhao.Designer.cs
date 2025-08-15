namespace DA1N2
{
    partial class ucPhucKhao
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

        #region Component Designer generated code

        /// <summary> 
        /// Required method for Designer support - do not modify 
        /// the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            lblMaPhieu = new DevExpress.XtraEditors.LabelControl();
            lblSV = new DevExpress.XtraEditors.LabelControl();
            lblMon = new DevExpress.XtraEditors.LabelControl();
            simpleButton1 = new DevExpress.XtraEditors.SimpleButton();
            lblLoaiDiem = new DevExpress.XtraEditors.LabelControl();
            hyperlinkLabelControl1 = new DevExpress.XtraEditors.HyperlinkLabelControl();
            SuspendLayout();
            // 
            // lblMaPhieu
            // 
            lblMaPhieu.Location = new System.Drawing.Point(14, 13);
            lblMaPhieu.Name = "lblMaPhieu";
            lblMaPhieu.Size = new System.Drawing.Size(61, 16);
            lblMaPhieu.TabIndex = 0;
            lblMaPhieu.Text = "Mã phiếu: ";
            // 
            // lblSV
            // 
            lblSV.Location = new System.Drawing.Point(239, 13);
            lblSV.Name = "lblSV";
            lblSV.Size = new System.Drawing.Size(61, 16);
            lblSV.TabIndex = 1;
            lblSV.Text = "Sinh viên: ";
            // 
            // lblMon
            // 
            lblMon.Location = new System.Drawing.Point(14, 42);
            lblMon.Name = "lblMon";
            lblMon.Size = new System.Drawing.Size(95, 16);
            lblMon.TabIndex = 2;
            lblMon.Text = "Môn phúc khảo: ";
            // 
            // simpleButton1
            // 
            simpleButton1.Location = new System.Drawing.Point(441, 13);
            simpleButton1.Name = "simpleButton1";
            simpleButton1.Size = new System.Drawing.Size(69, 36);
            simpleButton1.TabIndex = 3;
            simpleButton1.Text = "Chi tiết";
            simpleButton1.Click += simpleButton1_Click;
            // 
            // lblLoaiDiem
            // 
            lblLoaiDiem.Location = new System.Drawing.Point(239, 42);
            lblLoaiDiem.Name = "lblLoaiDiem";
            lblLoaiDiem.Size = new System.Drawing.Size(60, 16);
            lblLoaiDiem.TabIndex = 4;
            lblLoaiDiem.Text = "Loại điểm:";
            // 
            // hyperlinkLabelControl1
            // 
            hyperlinkLabelControl1.Appearance.Font = new System.Drawing.Font("Tahoma", 9F, System.Drawing.FontStyle.Italic, System.Drawing.GraphicsUnit.Point, 0);
            hyperlinkLabelControl1.Appearance.ForeColor = System.Drawing.Color.White;
            hyperlinkLabelControl1.Appearance.LinkColor = System.Drawing.Color.White;
            hyperlinkLabelControl1.Appearance.Options.UseFont = true;
            hyperlinkLabelControl1.Appearance.Options.UseForeColor = true;
            hyperlinkLabelControl1.Appearance.Options.UseLinkColor = true;
            hyperlinkLabelControl1.Appearance.Options.UsePressedColor = true;
            hyperlinkLabelControl1.Appearance.Options.UseVisitedColor = true;
            hyperlinkLabelControl1.Appearance.PressedColor = System.Drawing.Color.White;
            hyperlinkLabelControl1.Appearance.VisitedColor = System.Drawing.Color.Black;
            hyperlinkLabelControl1.AppearanceHovered.ForeColor = System.Drawing.Color.White;
            hyperlinkLabelControl1.AppearanceHovered.Options.UseForeColor = true;
            hyperlinkLabelControl1.AppearanceHovered.Options.UsePressedColor = true;
            hyperlinkLabelControl1.AppearanceHovered.PressedColor = System.Drawing.Color.White;
            hyperlinkLabelControl1.Location = new System.Drawing.Point(349, 55);
            hyperlinkLabelControl1.Name = "hyperlinkLabelControl1";
            hyperlinkLabelControl1.Size = new System.Drawing.Size(143, 18);
            hyperlinkLabelControl1.TabIndex = 5;
            hyperlinkLabelControl1.Text = "hyperlinkLabelControl1";
            // 
            // ucPhucKhao
            // 
            AutoScaleDimensions = new System.Drawing.SizeF(8F, 20F);
            AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            Controls.Add(hyperlinkLabelControl1);
            Controls.Add(lblLoaiDiem);
            Controls.Add(simpleButton1);
            Controls.Add(lblMon);
            Controls.Add(lblSV);
            Controls.Add(lblMaPhieu);
            Name = "ucPhucKhao";
            Size = new System.Drawing.Size(535, 87);
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private DevExpress.XtraEditors.LabelControl lblMaPhieu;
        private DevExpress.XtraEditors.LabelControl lblSV;
        private DevExpress.XtraEditors.LabelControl lblMon;
        private DevExpress.XtraEditors.SimpleButton simpleButton1;
        private DevExpress.XtraEditors.LabelControl lblLoaiDiem;
        private DevExpress.XtraEditors.HyperlinkLabelControl hyperlinkLabelControl1;
    }
}
