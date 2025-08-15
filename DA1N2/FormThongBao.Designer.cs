namespace DA1N2
{
    partial class FormThongBao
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
            flowLayoutPanelThongBao = new System.Windows.Forms.FlowLayoutPanel();
            flowLayoutPanel1 = new System.Windows.Forms.FlowLayoutPanel();
            labelControl1 = new DevExpress.XtraEditors.LabelControl();
            labelControl2 = new DevExpress.XtraEditors.LabelControl();
            labelControl3 = new DevExpress.XtraEditors.LabelControl();
            flowLayoutPanelThongBao.SuspendLayout();
            flowLayoutPanel1.SuspendLayout();
            SuspendLayout();
            // 
            // flowLayoutPanelThongBao
            // 
            flowLayoutPanelThongBao.AutoScroll = true;
            flowLayoutPanelThongBao.BackColor = System.Drawing.Color.FromArgb(0, 192, 192);
            flowLayoutPanelThongBao.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            flowLayoutPanelThongBao.Controls.Add(flowLayoutPanel1);
            flowLayoutPanelThongBao.Location = new System.Drawing.Point(2, 5);
            flowLayoutPanelThongBao.Name = "flowLayoutPanelThongBao";
            flowLayoutPanelThongBao.Size = new System.Drawing.Size(565, 350);
            flowLayoutPanelThongBao.TabIndex = 0;
            // 
            // flowLayoutPanel1
            // 
            flowLayoutPanel1.AutoScroll = true;
            flowLayoutPanel1.Controls.Add(labelControl1);
            flowLayoutPanel1.Controls.Add(labelControl2);
            flowLayoutPanel1.Controls.Add(labelControl3);
            flowLayoutPanel1.Dock = System.Windows.Forms.DockStyle.Fill;
            flowLayoutPanel1.FlowDirection = System.Windows.Forms.FlowDirection.TopDown;
            flowLayoutPanel1.Location = new System.Drawing.Point(3, 3);
            flowLayoutPanel1.Name = "flowLayoutPanel1";
            flowLayoutPanel1.Size = new System.Drawing.Size(551, 0);
            flowLayoutPanel1.TabIndex = 0;
            // 
            // labelControl1
            // 
            labelControl1.Location = new System.Drawing.Point(3, 3);
            labelControl1.Name = "labelControl1";
            labelControl1.Size = new System.Drawing.Size(75, 16);
            labelControl1.TabIndex = 0;
            labelControl1.Text = "labelControl1";
            // 
            // labelControl2
            // 
            labelControl2.Location = new System.Drawing.Point(84, 3);
            labelControl2.Name = "labelControl2";
            labelControl2.Size = new System.Drawing.Size(75, 16);
            labelControl2.TabIndex = 1;
            labelControl2.Text = "labelControl2";
            // 
            // labelControl3
            // 
            labelControl3.Location = new System.Drawing.Point(165, 3);
            labelControl3.Name = "labelControl3";
            labelControl3.Size = new System.Drawing.Size(75, 16);
            labelControl3.TabIndex = 2;
            labelControl3.Text = "labelControl3";
            // 
            // FormThongBao
            // 
            AutoScaleDimensions = new System.Drawing.SizeF(8F, 20F);
            AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            AutoValidate = System.Windows.Forms.AutoValidate.EnablePreventFocusChange;
            BackColor = System.Drawing.Color.LightGray;
            BackgroundImageLayout = System.Windows.Forms.ImageLayout.None;
            ClientSize = new System.Drawing.Size(570, 370);
            ControlBox = false;
            Controls.Add(flowLayoutPanelThongBao);
            FormBorderStyle = System.Windows.Forms.FormBorderStyle.None;
            Name = "FormThongBao";
            Text = "Form1";
            Load += FormThongBao_Load;
            flowLayoutPanelThongBao.ResumeLayout(false);
            flowLayoutPanel1.ResumeLayout(false);
            flowLayoutPanel1.PerformLayout();
            ResumeLayout(false);
        }

        #endregion

        private System.Windows.Forms.FlowLayoutPanel flowLayoutPanelThongBao;
        private System.Windows.Forms.FlowLayoutPanel flowLayoutPanel1;
        private DevExpress.XtraEditors.LabelControl labelControl1;
        private DevExpress.XtraEditors.LabelControl labelControl2;
        private DevExpress.XtraEditors.LabelControl labelControl3;
    }
}