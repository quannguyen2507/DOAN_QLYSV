namespace DA1N2
{
    partial class LoginForm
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
            labelControl1 = new DevExpress.XtraEditors.LabelControl();
            labelControl2 = new DevExpress.XtraEditors.LabelControl();
            labelControl3 = new DevExpress.XtraEditors.LabelControl();
            passIn = new DevExpress.XtraEditors.TextEdit();
            userIn = new DevExpress.XtraEditors.TextEdit();
            checkEdit1 = new DevExpress.XtraEditors.CheckEdit();
            typ = new DevExpress.XtraEditors.ComboBoxEdit();
            toggleSwitch1 = new DevExpress.XtraEditors.ToggleSwitch();
            simpleButton1 = new DevExpress.XtraEditors.SimpleButton();
            hyperlinkLabelControl1 = new DevExpress.XtraEditors.HyperlinkLabelControl();
            ((System.ComponentModel.ISupportInitialize)passIn.Properties).BeginInit();
            ((System.ComponentModel.ISupportInitialize)userIn.Properties).BeginInit();
            ((System.ComponentModel.ISupportInitialize)checkEdit1.Properties).BeginInit();
            ((System.ComponentModel.ISupportInitialize)typ.Properties).BeginInit();
            ((System.ComponentModel.ISupportInitialize)toggleSwitch1.Properties).BeginInit();
            SuspendLayout();
            // 
            // labelControl1
            // 
            labelControl1.Appearance.Font = new System.Drawing.Font("Times New Roman", 10.8F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, 0);
            labelControl1.Appearance.Options.UseFont = true;
            labelControl1.Appearance.Options.UseTextOptions = true;
            labelControl1.Appearance.TextOptions.HAlignment = DevExpress.Utils.HorzAlignment.Center;
            labelControl1.Appearance.TextOptions.VAlignment = DevExpress.Utils.VertAlignment.Center;
            labelControl1.AutoSizeMode = DevExpress.XtraEditors.LabelAutoSizeMode.None;
            labelControl1.LineLocation = DevExpress.XtraEditors.LineLocation.Center;
            labelControl1.LineVisible = true;
            labelControl1.Location = new System.Drawing.Point(77, -4);
            labelControl1.Name = "labelControl1";
            labelControl1.Size = new System.Drawing.Size(394, 24);
            labelControl1.TabIndex = 0;
            labelControl1.Text = "Nhập thông tin đăng nhập để truy cập hệ thống";
            // 
            // labelControl2
            // 
            labelControl2.Appearance.Font = new System.Drawing.Font("Times New Roman", 9F, System.Drawing.FontStyle.Bold);
            labelControl2.Appearance.Options.UseFont = true;
            labelControl2.Location = new System.Drawing.Point(61, 26);
            labelControl2.Name = "labelControl2";
            labelControl2.Size = new System.Drawing.Size(96, 17);
            labelControl2.TabIndex = 1;
            labelControl2.Text = "Tên đăng nhập";
            // 
            // labelControl3
            // 
            labelControl3.Appearance.Font = new System.Drawing.Font("Times New Roman", 9F, System.Drawing.FontStyle.Bold);
            labelControl3.Appearance.Options.UseFont = true;
            labelControl3.Location = new System.Drawing.Point(61, 81);
            labelControl3.Name = "labelControl3";
            labelControl3.Size = new System.Drawing.Size(63, 17);
            labelControl3.TabIndex = 2;
            labelControl3.Text = "Mật khẩu";
            // 
            // passIn
            // 
            passIn.EditValue = "";
            passIn.Location = new System.Drawing.Point(56, 99);
            passIn.Name = "passIn";
            passIn.Size = new System.Drawing.Size(247, 22);
            passIn.TabIndex = 5;
            // 
            // userIn
            // 
            userIn.EditValue = "";
            userIn.Location = new System.Drawing.Point(56, 45);
            userIn.Name = "userIn";
            userIn.Size = new System.Drawing.Size(424, 22);
            userIn.TabIndex = 6;
            userIn.ToolTip = "Mã sinh viên/Mã giảng viên";
            userIn.ToolTipAnchor = DevExpress.Utils.ToolTipAnchor.Cursor;
            userIn.ToolTipIconType = DevExpress.Utils.ToolTipIconType.Information;
            // 
            // checkEdit1
            // 
            checkEdit1.Location = new System.Drawing.Point(312, 97);
            checkEdit1.Name = "checkEdit1";
            checkEdit1.Properties.Appearance.Font = new System.Drawing.Font("Times New Roman", 9F, System.Drawing.FontStyle.Bold);
            checkEdit1.Properties.Appearance.Options.UseFont = true;
            checkEdit1.Properties.Caption = "Hiển thị";
            checkEdit1.Size = new System.Drawing.Size(86, 24);
            checkEdit1.TabIndex = 7;
            checkEdit1.CheckedChanged += checkEdit1_CheckedChanged;
            // 
            // typ
            // 
            typ.EditValue = "Đối tượng";
            typ.Location = new System.Drawing.Point(77, 127);
            typ.Name = "typ";
            typ.Properties.Appearance.Font = new System.Drawing.Font("Times New Roman", 9F, System.Drawing.FontStyle.Bold);
            typ.Properties.Appearance.Options.UseFont = true;
            typ.Properties.Buttons.AddRange(new DevExpress.XtraEditors.Controls.EditorButton[] { new DevExpress.XtraEditors.Controls.EditorButton(DevExpress.XtraEditors.Controls.ButtonPredefines.Combo) });
            typ.Properties.Items.AddRange(new object[] { "Giảng viên", "Sinh viên" });
            typ.Properties.TextEditStyle = DevExpress.XtraEditors.Controls.TextEditStyles.DisableTextEditor;
            typ.Size = new System.Drawing.Size(98, 24);
            typ.TabIndex = 8;
            typ.SelectedValueChanged += typ_SelectedValueChanged;
            // 
            // toggleSwitch1
            // 
            toggleSwitch1.EditValue = true;
            toggleSwitch1.Location = new System.Drawing.Point(298, 127);
            toggleSwitch1.Name = "toggleSwitch1";
            toggleSwitch1.Properties.Appearance.Font = new System.Drawing.Font("Times New Roman", 9F, System.Drawing.FontStyle.Bold);
            toggleSwitch1.Properties.Appearance.Options.UseFont = true;
            toggleSwitch1.Properties.OffText = "Duy trì đăng nhập";
            toggleSwitch1.Properties.OnText = "Duy trì đăng nhập";
            toggleSwitch1.Size = new System.Drawing.Size(182, 24);
            toggleSwitch1.TabIndex = 9;
            // 
            // simpleButton1
            // 
            simpleButton1.Appearance.Font = new System.Drawing.Font("Times New Roman", 10.2F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, 0);
            simpleButton1.Appearance.Options.UseFont = true;
            simpleButton1.Location = new System.Drawing.Point(218, 163);
            simpleButton1.Name = "simpleButton1";
            simpleButton1.Size = new System.Drawing.Size(103, 35);
            simpleButton1.TabIndex = 10;
            simpleButton1.Text = "Đăng nhập";
            simpleButton1.Click += simpleButton1_Click;
            // 
            // hyperlinkLabelControl1
            // 
            hyperlinkLabelControl1.Location = new System.Drawing.Point(404, 102);
            hyperlinkLabelControl1.Name = "hyperlinkLabelControl1";
            hyperlinkLabelControl1.Size = new System.Drawing.Size(76, 16);
            hyperlinkLabelControl1.TabIndex = 11;
            hyperlinkLabelControl1.Text = "Đổi mật khẩu";
            // 
            // LoginForm
            // 
            AutoScaleDimensions = new System.Drawing.SizeF(7F, 16F);
            AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            ClientSize = new System.Drawing.Size(530, 210);
            Controls.Add(hyperlinkLabelControl1);
            Controls.Add(simpleButton1);
            Controls.Add(toggleSwitch1);
            Controls.Add(typ);
            Controls.Add(checkEdit1);
            Controls.Add(userIn);
            Controls.Add(passIn);
            Controls.Add(labelControl3);
            Controls.Add(labelControl2);
            Controls.Add(labelControl1);
            FormBorderEffect = DevExpress.XtraEditors.FormBorderEffect.None;
            FormBorderStyle = System.Windows.Forms.FormBorderStyle.Fixed3D;
            Name = "LoginForm";
            Text = "Trang đăng nhập";
            Load += LoginForm_Load;
            ((System.ComponentModel.ISupportInitialize)passIn.Properties).EndInit();
            ((System.ComponentModel.ISupportInitialize)userIn.Properties).EndInit();
            ((System.ComponentModel.ISupportInitialize)checkEdit1.Properties).EndInit();
            ((System.ComponentModel.ISupportInitialize)typ.Properties).EndInit();
            ((System.ComponentModel.ISupportInitialize)toggleSwitch1.Properties).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private DevExpress.XtraEditors.LabelControl labelControl1;
        private DevExpress.XtraEditors.LabelControl labelControl2;
        private DevExpress.XtraEditors.LabelControl labelControl3;
        private DevExpress.XtraEditors.TextEdit passIn;
        private DevExpress.XtraEditors.TextEdit userIn;
        private DevExpress.XtraEditors.CheckEdit checkEdit1;
        private DevExpress.XtraEditors.ComboBoxEdit typ;
        private DevExpress.XtraEditors.ToggleSwitch toggleSwitch1;
        private DevExpress.XtraEditors.SimpleButton simpleButton1;
        private DevExpress.XtraEditors.HyperlinkLabelControl hyperlinkLabelControl1;
    }
}