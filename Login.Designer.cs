namespace PersonalProject_2026_C_
{
    partial class Login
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
            this.label1 = new System.Windows.Forms.Label();
            this.EmpNametxtbx = new System.Windows.Forms.Label();
            this.EmpPasswordtxtbx = new System.Windows.Forms.Label();
            this.empNameTxt = new System.Windows.Forms.TextBox();
            this.EmpPasswordtxt = new System.Windows.Forms.TextBox();
            this.ContinueBtn = new System.Windows.Forms.Button();
            this.SuspendLayout();
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Location = new System.Drawing.Point(359, 72);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(44, 16);
            this.label1.TabIndex = 0;
            this.label1.Text = "AGym";
            this.label1.Click += new System.EventHandler(this.label1_Click);
            // 
            // EmpNametxtbx
            // 
            this.EmpNametxtbx.AutoSize = true;
            this.EmpNametxtbx.Location = new System.Drawing.Point(200, 146);
            this.EmpNametxtbx.Name = "EmpNametxtbx";
            this.EmpNametxtbx.Size = new System.Drawing.Size(115, 16);
            this.EmpNametxtbx.TabIndex = 1;
            this.EmpNametxtbx.Text = "Employee Name :";
            this.EmpNametxtbx.Click += new System.EventHandler(this.EmpNametxtbx_Click);
            // 
            // EmpPasswordtxtbx
            // 
            this.EmpPasswordtxtbx.AutoSize = true;
            this.EmpPasswordtxtbx.Location = new System.Drawing.Point(242, 206);
            this.EmpPasswordtxtbx.Name = "EmpPasswordtxtbx";
            this.EmpPasswordtxtbx.Size = new System.Drawing.Size(73, 16);
            this.EmpPasswordtxtbx.TabIndex = 2;
            this.EmpPasswordtxtbx.Text = "Password :";
            // 
            // empNameTxt
            // 
            this.empNameTxt.Location = new System.Drawing.Point(321, 140);
            this.empNameTxt.Name = "empNameTxt";
            this.empNameTxt.Size = new System.Drawing.Size(143, 22);
            this.empNameTxt.TabIndex = 3;
            this.empNameTxt.TextChanged += new System.EventHandler(this.empNameTxt_TextChanged);
            // 
            // EmpPasswordtxt
            // 
            this.EmpPasswordtxt.Location = new System.Drawing.Point(321, 200);
            this.EmpPasswordtxt.Name = "EmpPasswordtxt";
            this.EmpPasswordtxt.Size = new System.Drawing.Size(143, 22);
            this.EmpPasswordtxt.TabIndex = 4;
            this.EmpPasswordtxt.TextChanged += new System.EventHandler(this.EmpPasswordtxt_TextChanged);
            // 
            // ContinueBtn
            // 
            this.ContinueBtn.Location = new System.Drawing.Point(342, 306);
            this.ContinueBtn.Name = "ContinueBtn";
            this.ContinueBtn.Size = new System.Drawing.Size(102, 23);
            this.ContinueBtn.TabIndex = 5;
            this.ContinueBtn.Text = "Continue";
            this.ContinueBtn.UseVisualStyleBackColor = true;
            this.ContinueBtn.Click += new System.EventHandler(this.ContinueBtn_Click);
            // 
            // Login
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 16F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(800, 450);
            this.Controls.Add(this.ContinueBtn);
            this.Controls.Add(this.EmpPasswordtxt);
            this.Controls.Add(this.empNameTxt);
            this.Controls.Add(this.EmpPasswordtxtbx);
            this.Controls.Add(this.EmpNametxtbx);
            this.Controls.Add(this.label1);
            this.Name = "Login";
            this.Text = "AGym Login";
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.Label EmpNametxtbx;
        private System.Windows.Forms.Label EmpPasswordtxtbx;
        private System.Windows.Forms.TextBox empNameTxt;
        private System.Windows.Forms.TextBox EmpPasswordtxt;
        private System.Windows.Forms.Button ContinueBtn;
    }
}