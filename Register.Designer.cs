namespace PersonalProject_2026_C_
{
    partial class Register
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
            this.memberFnametxt = new System.Windows.Forms.TextBox();
            this.memberLnametxt = new System.Windows.Forms.TextBox();
            this.cellNotxt = new System.Windows.Forms.TextBox();
            this.addytxt = new System.Windows.Forms.TextBox();
            this.fname = new System.Windows.Forms.Label();
            this.label2 = new System.Windows.Forms.Label();
            this.label3 = new System.Windows.Forms.Label();
            this.label4 = new System.Windows.Forms.Label();
            this.label5 = new System.Windows.Forms.Label();
            this.FRegBtn = new System.Windows.Forms.Button();
            this.BackBtn = new System.Windows.Forms.Button();
            this.label1 = new System.Windows.Forms.Label();
            this.idNotxt = new System.Windows.Forms.TextBox();
            this.SuspendLayout();
            // 
            // memberFnametxt
            // 
            this.memberFnametxt.Location = new System.Drawing.Point(326, 142);
            this.memberFnametxt.Name = "memberFnametxt";
            this.memberFnametxt.Size = new System.Drawing.Size(184, 22);
            this.memberFnametxt.TabIndex = 0;
            // 
            // memberLnametxt
            // 
            this.memberLnametxt.Location = new System.Drawing.Point(326, 189);
            this.memberLnametxt.Name = "memberLnametxt";
            this.memberLnametxt.Size = new System.Drawing.Size(184, 22);
            this.memberLnametxt.TabIndex = 1;
            // 
            // cellNotxt
            // 
            this.cellNotxt.Location = new System.Drawing.Point(326, 230);
            this.cellNotxt.Name = "cellNotxt";
            this.cellNotxt.Size = new System.Drawing.Size(184, 22);
            this.cellNotxt.TabIndex = 2;
            // 
            // addytxt
            // 
            this.addytxt.Location = new System.Drawing.Point(326, 277);
            this.addytxt.Name = "addytxt";
            this.addytxt.Size = new System.Drawing.Size(184, 22);
            this.addytxt.TabIndex = 3;
            // 
            // fname
            // 
            this.fname.AutoSize = true;
            this.fname.Location = new System.Drawing.Point(234, 149);
            this.fname.Name = "fname";
            this.fname.Size = new System.Drawing.Size(75, 16);
            this.fname.TabIndex = 4;
            this.fname.Text = "First Name:";
            // 
            // label2
            // 
            this.label2.AutoSize = true;
            this.label2.Location = new System.Drawing.Point(234, 195);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(75, 16);
            this.label2.TabIndex = 5;
            this.label2.Text = "Last Name:";
            // 
            // label3
            // 
            this.label3.AutoSize = true;
            this.label3.Location = new System.Drawing.Point(190, 236);
            this.label3.Name = "label3";
            this.label3.Size = new System.Drawing.Size(119, 16);
            this.label3.TabIndex = 6;
            this.label3.Text = "Cellphone number:";
            // 
            // label4
            // 
            this.label4.AutoSize = true;
            this.label4.Location = new System.Drawing.Point(248, 283);
            this.label4.Name = "label4";
            this.label4.Size = new System.Drawing.Size(61, 16);
            this.label4.TabIndex = 7;
            this.label4.Text = "Address:";
            // 
            // label5
            // 
            this.label5.AutoSize = true;
            this.label5.Location = new System.Drawing.Point(345, 53);
            this.label5.Name = "label5";
            this.label5.Size = new System.Drawing.Size(135, 16);
            this.label5.TabIndex = 8;
            this.label5.Text = "Member Registration ";
            // 
            // FRegBtn
            // 
            this.FRegBtn.Location = new System.Drawing.Point(326, 366);
            this.FRegBtn.Name = "FRegBtn";
            this.FRegBtn.Size = new System.Drawing.Size(75, 36);
            this.FRegBtn.TabIndex = 9;
            this.FRegBtn.Text = "Register";
            this.FRegBtn.UseVisualStyleBackColor = true;
            this.FRegBtn.Click += new System.EventHandler(this.button1_Click);
            // 
            // BackBtn
            // 
            this.BackBtn.Location = new System.Drawing.Point(435, 366);
            this.BackBtn.Name = "BackBtn";
            this.BackBtn.Size = new System.Drawing.Size(75, 36);
            this.BackBtn.TabIndex = 10;
            this.BackBtn.Text = "Back";
            this.BackBtn.UseVisualStyleBackColor = true;
            this.BackBtn.Click += new System.EventHandler(this.BackBtn_Click);
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Location = new System.Drawing.Point(238, 108);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(71, 16);
            this.label1.TabIndex = 11;
            this.label1.Text = "ID number:";
            // 
            // idNotxt
            // 
            this.idNotxt.Location = new System.Drawing.Point(326, 102);
            this.idNotxt.Name = "idNotxt";
            this.idNotxt.Size = new System.Drawing.Size(184, 22);
            this.idNotxt.TabIndex = 12;
            // 
            // Register
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 16F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(800, 450);
            this.Controls.Add(this.idNotxt);
            this.Controls.Add(this.label1);
            this.Controls.Add(this.BackBtn);
            this.Controls.Add(this.FRegBtn);
            this.Controls.Add(this.label5);
            this.Controls.Add(this.label4);
            this.Controls.Add(this.label3);
            this.Controls.Add(this.label2);
            this.Controls.Add(this.fname);
            this.Controls.Add(this.addytxt);
            this.Controls.Add(this.cellNotxt);
            this.Controls.Add(this.memberLnametxt);
            this.Controls.Add(this.memberFnametxt);
            this.Name = "Register";
            this.Text = "Register";
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.TextBox memberFnametxt;
        private System.Windows.Forms.TextBox memberLnametxt;
        private System.Windows.Forms.TextBox cellNotxt;
        private System.Windows.Forms.TextBox addytxt;
        private System.Windows.Forms.Label fname;
        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.Label label3;
        private System.Windows.Forms.Label label4;
        private System.Windows.Forms.Label label5;
        private System.Windows.Forms.Button FRegBtn;
        private System.Windows.Forms.Button BackBtn;
        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.TextBox idNotxt;
    }
}