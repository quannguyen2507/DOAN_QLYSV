namespace DA1N2
{
    partial class formTestKN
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
            textBox1 = new System.Windows.Forms.TextBox();
            simpleButton1 = new DevExpress.XtraEditors.SimpleButton();
            simpleButton2 = new DevExpress.XtraEditors.SimpleButton();
            SuspendLayout();
            // 
            // labelControl1
            // 
            labelControl1.Location = new System.Drawing.Point(30, 12);
            labelControl1.Name = "labelControl1";
            labelControl1.Size = new System.Drawing.Size(384, 16);
            labelControl1.TabIndex = 0;
            labelControl1.Text = "Kiểm tra kết nối thất bại !!! Nhập chuỗi kết nối mới để làm việc, OK!";
            // 
            // labelControl2
            // 
            labelControl2.Location = new System.Drawing.Point(30, 48);
            labelControl2.Name = "labelControl2";
            labelControl2.Size = new System.Drawing.Size(74, 16);
            labelControl2.TabIndex = 1;
            labelControl2.Text = "Chuỗi kết nối";
            // 
            // textBox1
            // 
            textBox1.Location = new System.Drawing.Point(110, 48);
            textBox1.Multiline = true;
            textBox1.Name = "textBox1";
            textBox1.Size = new System.Drawing.Size(428, 92);
            textBox1.TabIndex = 2;
            // 
            // simpleButton1
            // 
            simpleButton1.ImageOptions.Image = Properties.Resources.navigate_32x32;
            simpleButton1.Location = new System.Drawing.Point(266, 165);
            simpleButton1.Name = "simpleButton1";
            simpleButton1.Size = new System.Drawing.Size(118, 44);
            simpleButton1.TabIndex = 3;
            simpleButton1.Text = "Test kết nối";
            simpleButton1.Click += simpleButton1_Click;
            // 
            // simpleButton2
            // 
            simpleButton2.Enabled = false;
            simpleButton2.ImageOptions.Image = Properties.Resources.apply_32x321;
            simpleButton2.Location = new System.Drawing.Point(430, 165);
            simpleButton2.Name = "simpleButton2";
            simpleButton2.Size = new System.Drawing.Size(118, 44);
            simpleButton2.TabIndex = 4;
            simpleButton2.Text = "Xác nhận";
            simpleButton2.Click += simpleButton2_Click;
            // 
            // formTestKN
            // 
            AutoScaleDimensions = new System.Drawing.SizeF(7F, 16F);
            AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            ClientSize = new System.Drawing.Size(614, 260);
            Controls.Add(simpleButton2);
            Controls.Add(simpleButton1);
            Controls.Add(textBox1);
            Controls.Add(labelControl2);
            Controls.Add(labelControl1);
            Name = "formTestKN";
            Text = "Nhập chuỗi kết nối";
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private DevExpress.XtraEditors.LabelControl labelControl1;
        private DevExpress.XtraEditors.LabelControl labelControl2;
        private System.Windows.Forms.TextBox textBox1;
        private DevExpress.XtraEditors.SimpleButton simpleButton1;
        private DevExpress.XtraEditors.SimpleButton simpleButton2;
    }
}